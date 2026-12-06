"""Scan candidate methods: pseudo status, body size, disasm size.

Usage:
  python work/recover_scan.py --class SaveDataCollection
  python work/recover_scan.py --match 'Damage|Attr|Skill'
  python work/recover_scan.py --rva 0x0287690C        # full body (pseudo+disasm)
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
REC = os.path.join(IL2CPP, "recover")


def load_idx(name):
    d = {}
    with open(os.path.join(REC, name), encoding="utf-8") as f:
        for line in f:
            p = line.rstrip("\n").split("\t")
            if len(p) >= 4:
                d[norm_rva(p[0])] = p
    return d


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--class", dest="cls")
    ap.add_argument("--match")
    ap.add_argument("--rva")
    ap.add_argument("--asm", default="Assembly-CSharp")
    ap.add_argument("--body", type=int, default=0, help="print N lines of body")
    ap.add_argument("--q", help="filter pseudo quality: OK|WARN|BAD|FAIL")
    a = ap.parse_args()

    pid = load_idx("pseudo_idx.tsv")
    did = load_idx("disasm_idx.tsv")

    if a.rva:
        rva = norm_rva(a.rva.lower() if a.rva.lower().startswith("0x") else "0x" + a.rva)
        p, d = pid.get(rva), did.get(rva)
        pq = (p[5] if len(p) > 5 else "OK") if p else ""
        print("PSEUDO:", (p[1] + " L" + p[2] + "-" + p[3] + " " + (p[4] if len(p) > 4 else "") + " q=" + pq) if p else "MISSING")
        print("DISASM:", (d[1] + " L" + d[2] + "-" + d[3] + " " + d[4]) if d else "MISSING")
        if a.body and p and len(p) <= 6:
            fp = os.path.join(IL2CPP, "pseudo", p[1])
            s, e = int(p[2]), int(p[3])
            with open(fp, encoding="utf-8", errors="replace") as f:
                for i, line in enumerate(f, 1):
                    if s <= i <= min(e, s + a.body):
                        sys.stdout.write(line)
        if a.body and d:
            fp = os.path.join(IL2CPP, "disasm", d[1])
            s, e = int(d[2]), int(d[3])
            with open(fp, encoding="utf-8", errors="replace") as f:
                for i, line in enumerate(f, 1):
                    if s <= i <= min(e, s + a.body):
                        sys.stdout.write(line)
        return

    rows = []
    with open(os.path.join(REC, "methods.jsonl"), encoding="utf-8") as f:
        for line in f:
            r = json.loads(line)
            if r["assembly"].replace(".dll", "") != a.asm:
                continue
            if a.cls and r["class"] != a.cls:
                continue
            if a.match and not re.search(a.match, r["class"] + "." + r.get("name", ""), re.I):
                continue
            if a.q:
                pp = pid.get(norm_rva(r["rva"])) if r.get("rva") else None
                if not pp:
                    continue
                q = (pp[5] if len(pp) > 5 else "OK").split(":")[0]
                if q != a.q:
                    continue
            rows.append(r)
    for r in rows:
        rva = norm_rva(r["rva"]) if r["rva"] else ""
        p = pid.get(rva)
        d = did.get(rva)
        if not p:
            pstat = "-"
        else:
            q = (p[5] if len(p) > 5 else "OK").split(":")[0]
            pstat = q if q in ("FAIL", "BAD", "WARN") else "ok(%d)" % (int(p[3]) - int(p[2]))
        dstat = "-" if not d else "%d" % (int(d[3]) - int(d[2]))
        print("%s\t%-42s\t%-8s\t%-6s\t%s" % (rva, r["class"] + "." + r.get("name", "?"), pstat, dstat, r["sig"][:90]))
    print("total:", len(rows))


if __name__ == "__main__":
    main()
