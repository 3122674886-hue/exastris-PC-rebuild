import json, shutil, os
targets = [
    (r"D:\MuMuPlayer\vms\MuMuPlayer-15.0-0\configs\vm_config.json", lambda d: d["vm"].__setitem__("root", True)),
    (r"D:\MuMuPlayer\vms\MuMuPlayer-15.0-0\configs\customer_config.json", lambda d: d["setting"]["other_setting"].__setitem__("root_mode", 1)),
]
for p, fn in targets:
    bak = p + ".bak_root"
    if not os.path.exists(bak):
        shutil.copy2(p, bak)
    d = json.load(open(p, encoding="utf-8"))
    fn(d)
    with open(p, "w", encoding="utf-8") as f:
        json.dump(d, f, ensure_ascii=False, indent=4)
    print("patched", p)
    print("   ->", json.load(open(p, encoding="utf-8"))["vm"]["root"] if "vm_config" in p else json.load(open(p, encoding="utf-8"))["setting"]["other_setting"]["root_mode"])
