"""Build lookup indexes for P3 manual code recovery.

Outputs (all under out/il2cpp/recover/):
  methods.jsonl   one record per method with RVA: assembly, ns, class, name, rva, token, sig, line
  pseudo_idx.tsv  rva <tab> pseudo_file <tab> start_line <tab> end_line <tab> header
  disasm_idx.tsv  rva <tab> asm_file <tab> start_line <tab> end_line <tab> header

Usage:
  python work/recover_index.py
  python work/recover_index.py --query Save        # grep method index
  python work/recover_index.py --rva 0x1DA5E60     # dump pseudo + disasm for one method
"""
import argparse
import json
import os
import re
import sys

def norm_rva(x):
    return hex(int(x, 16))


ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
IL2CPP = os.path.join(ROOT, "out", "il2cpp")
OUT = os.path.join(IL2CPP, "recover")

IMG_RE = re.compile(r"^// =+ (\S+\.dll)\s+\((\d+) types\) =+")
NS_RE = re.compile(r"^namespace (\S+)")
CLASS_RE = re.compile(r"^  (?:public |internal |private |protected |sealed |static |abstract )*(?:class|struct|interface|enum) (\S+)")
METH_RE = re.compile(r"^    // (0x0600[0-9A-Fa-f]+)\s+slot (\d+)\s+(?:RVA (0x[0-9A-Fa-f]+)|(no body))\s*$")
SIG_RE = re.compile(r"^    (.*?)(\{ get; set; \})?;?\s*$")

PSEUDO_HDR = re.compile(r"^// (\S+\.dll)\s+RVA (0x[0-9A-Fa-f]+)")
PSEUDO_FAIL = re.compile(r"^/\* (\S+\.dll)\s+\|\s+(.+?)\s+\|\s+RVA (0x[0-9A-Fa-f]+)\s+\|\s*(.*)$")
PSEUDO_NAME = re.compile(r"^// (.+?)::(.+)$")
ASM_HDR = re.compile(r"^// (0x0600[0-9A-Fa-f]+)\s+(.+?)::(.+?)\s+\(RVA (0x[0-9A-Fa-f]+)\)")


def build_methods():
    recs = []
    assembly = None
    ns = ""
    cls = None
    cls_depth = 0
    pending = None
    with open(os.path.join(IL2CPP, "dump.cs"), encoding="utf-8", errors="replace") as f:
        for lineno, line in enumerate(f, 1):
            m = IMG_RE.match(line)
            if m:
                assembly = m.group(1)
                ns = ""
                cls = None
                continue
            m = NS_RE.match(line)
            if m:
                ns = m.group(1)
                continue
            m = CLASS_RE.match(line)
            if m:
                cls = line.strip()
                # strip modifiers
                cls = re.sub(r"^(public|internal|private|protected|sealed|static|abstract|\s)+", "", cls)
                cls = cls.replace("class ", "").replace("struct ", "").replace("interface ", "").replace("enum ", "")
                cls = cls.split(":")[0].split("<")[0].strip()
                pending = None
                continue
            m = METH_RE.match(line)
            if m and cls and assembly:
                pending = {
                    "assembly": assembly,
                    "ns": ns,
                    "class": cls,
                    "token": m.group(1),
                    "slot": int(m.group(2)),
                    "rva": m.group(3) or "",
                    "line": lineno,
                }
                continue
            if pending is not None:
                s = line.strip()
                if s and not s.startswith("//"):
                    pending["sig"] = s
                    name = s
                    # method name: token before '(' , or property name
                    nm = re.match(r"^(?:[\w\.\<\>\[\],\? ]+\s)?([\w\.<>`]+)\s*\(", s)
                    if nm:
                        name = nm.group(1)
                    else:
                        name = s.split()[-1] if s.split() else s
                    pending["name"] = name
                    recs.append(pending)
                    pending = None
    os.makedirs(OUT, exist_ok=True)
    path = os.path.join(OUT, "methods.jsonl")
    with open(path, "w", encoding="utf-8") as f:
        for r in recs:
            f.write(json.dumps(r, ensure_ascii=False) + "\n")
    print("methods:", len(recs), "->", path)
    return recs


def build_pseudo_idx():
    path = os.path.join(OUT, "pseudo_idx.tsv")
    rows = 0
    fails = 0
    with open(path, "w", encoding="utf-8") as w:
        for fn in sorted(os.listdir(os.path.join(IL2CPP, "pseudo"))):
            if not fn.endswith(".c"):
                continue
            fp = os.path.join(IL2CPP, "pseudo", fn)
            cur = None
            cur_bad = cur_warn = False
            with open(fp, encoding="utf-8", errors="replace") as f:
                for lineno, line in enumerate(f, 1):
                    if cur is None:
                        mf = PSEUDO_FAIL.match(line)
                        if mf:
                            # single-line entry, no body; record with 0 length
                            w.write("%s\t%s\t%d\t%d\t%s\tFAIL:%s\n" % (
                                mf.group(3).lower(), fn, lineno, lineno,
                                mf.group(2), mf.group(4)))
                            rows += 1
                            fails += 1
                            continue
                        if line.startswith("// ") and " RVA " in line:
                            cur = [line.strip(), lineno]
                            cur_bad = cur_warn = False
                            continue
                        continue
                    if cur[1] == lineno - 1 and line.startswith("// "):
                        cur.append(line.strip())
                        continue
                    low = line.lower()
                    if "halt_baddata" in low or "bad instruction - truncating" in low:
                        cur_bad = True
                    elif "warning:" in low:
                        cur_warn = True
                    if line.startswith("}"):
                        q = "BAD" if cur_bad else ("WARN" if cur_warn else "OK")
                        w.write("%s\t%s\t%d\t%d\t%s\t%s\n" % (
                            (cur[0].split("RVA ")[-1]).strip().lower(), fn, cur[1], lineno,
                            " | ".join(cur[2:]) if len(cur) > 2 else "", q))
                        rows += 1
                        cur = None
                        cur_bad = cur_warn = False
    print("pseudo idx rows:", rows, "(failed:", fails, ") ->", path)


def build_sym():
    """RVA -> Class.Method, for annotating ghidra's func_0x... call targets."""
    path = os.path.join(OUT, "rva2sym.tsv")
    n = 0
    with open(path, "w", encoding="utf-8") as w:
        with open(os.path.join(OUT, "methods.jsonl"), encoding="utf-8") as f:
            for line in f:
                r = json.loads(line)
                if not r.get("rva"):
                    continue
                w.write("%s\t%s.%s\t%s\n" % (norm_rva(r["rva"]), r["class"], r.get("name", "?"), r["assembly"]))
                n += 1
    print("rva2sym:", n, "->", path)


def build_disasm_idx():
    path = os.path.join(OUT, "disasm_idx.tsv")
    rows = 0
    with open(path, "w", encoding="utf-8") as w:
        for fn in sorted(os.listdir(os.path.join(IL2CPP, "disasm"))):
            if not fn.endswith(".asm"):
                continue
            fp = os.path.join(IL2CPP, "disasm", fn)
            cur = None
            with open(fp, encoding="utf-8", errors="replace") as f:
                for lineno, line in enumerate(f, 1):
                    if line.startswith("// 0x0600"):
                        m = ASM_HDR.match(line)
                        if m:
                            if cur:
                                w.write("%s\t%s\t%d\t%d\t%s\n" % (cur[1].lower(), fn, cur[0], lineno - 1, cur[2]))
                                rows += 1
                            cur = [lineno, m.group(4), m.group(2) + "::" + m.group(3)]
            if cur:
                w.write("%s\t%s\t%d\t%d\t%s\n" % (cur[1].lower(), fn, cur[0], lineno, cur[2]))
                rows += 1
    print("disasm idx rows:", rows, "->", path)


def load_idx(path):
    d = {}
    if not os.path.exists(path):
        return d
    with open(path, encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            if len(p) >= 4:
                d[norm_rva(p[0])] = p
    return d


def show(rva, span=400):
    rva = norm_rva(rva.lower() if rva.lower().startswith("0x") else "0x" + rva)
    pid = load_idx(os.path.join(OUT, "pseudo_idx.tsv"))
    did = load_idx(os.path.join(OUT, "disasm_idx.tsv"))
    p = pid.get(rva)
    d = did.get(rva)
    if p and len(p) > 5 and p[5].startswith("FAIL"):
        print("=== PSEUDO", rva, "DECOMP FAILED:", p[5][5:], "===")
        p = None
    else:
        print("=== PSEUDO", rva, p[1] if p else "MISSING", "===")
    if p:
        fp = os.path.join(IL2CPP, "pseudo", p[1])
        s, e = int(p[2]), int(p[3])
        with open(fp, encoding="utf-8", errors="replace") as f:
            for i, line in enumerate(f, 1):
                if i < s:
                    continue
                if i > min(e, s + span):
                    break
                print(line, end="")
    print("=== DISASM", rva, d[1] if d else "MISSING", "===")
    if d:
        fp = os.path.join(IL2CPP, "disasm", d[1])
        s, e = int(d[2]), int(d[3])
        with open(fp, encoding="utf-8", errors="replace") as f:
            for i, line in enumerate(f, 1):
                if i < s:
                    continue
                if i > min(e, s + span):
                    break
                print(line, end="")


def query(pat, limit=40):
    path = os.path.join(OUT, "methods.jsonl")
    rx = re.compile(pat, re.I)
    n = 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            r = json.loads(line)
            hay = r["class"] + "." + r.get("name", "")
            if rx.search(hay):
                print("%s\t%s\t%s.%s\t%s" % (r["rva"], r["assembly"].replace(".dll", ""), r["class"], r.get("name"), r["sig"][:110]))
                n += 1
                if n >= limit:
                    break


if __name__ == "__main__":
    ap = argparse.ArgumentParser()
    ap.add_argument("--query")
    ap.add_argument("--rva")
    ap.add_argument("--span", type=int, default=400)
    ap.add_argument("--rebuild", action="store_true")
    a = ap.parse_args()
    if a.query:
        query(a.query)
        sys.exit(0)
    if a.rva:
        show(a.rva, a.span)
        sys.exit(0)
    build_methods()
    build_sym()
    build_pseudo_idx()
    build_disasm_idx()
