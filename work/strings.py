"""Look up string literals by index (from out/il2cpp/strings.txt)."""
import os, sys

BASE = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PATH = os.path.join(BASE, "out", "il2cpp", "strings.txt")


def load():
    table = {}
    with open(PATH, encoding="utf-8") as f:
        for line in f:
            if line.startswith("#"):
                continue
            parts = line.rstrip("\n").split("\t", 2)
            if len(parts) < 3:
                continue
            idx, length, text = parts
            table[int(idx)] = (length, text)
    return table


def lookup(index, table=None):
    table = table or load()
    return table.get(index, (None, None))[1]


def main():
    table = load()
    if len(sys.argv) > 1:
        for arg in sys.argv[1:]:
            i = int(arg, 0)
            length, text = table.get(i, (None, "<out of range>"))
            print(f"[{i}] len={length}  {text[:200]}")
        return
    print(f"{len(table)} literals in {PATH}")
    for i in (0, 1, 479, 480, 2527, 2528, 5000, 10000):
        length, text = table.get(i, (None, "?"))
        print(f"  [{i}] len={length}  {str(text)[:80]}")


if __name__ == "__main__":
    main()
