import io
p = r"D:\Desktop\ExAstris\work\sodecode.py"
s = io.open(p, encoding="utf-8").read()
if "def fields_of_all" not in s:
    s = s.replace('''    def fields_of(self, tidx):''', '''    def fields_of_all(self, tidx):
        chain = list(reversed(self.m.ancestors(tidx)))
        out = []
        for t in chain:
            nm = self.m.name(t)
            if nm in ("UnityEngine.ScriptableObject", "UnityEngine.MonoBehaviour",
                      "UnityEngine.Behaviour", "UnityEngine.Component",
                      "UnityEngine.Object", "System.Object"):
                continue
            out.extend(self.m.fields(t))
        return out

    def fields_of(self, tidx):''')
io.open(p, "w", encoding="utf-8").write(s)
print("ok")
