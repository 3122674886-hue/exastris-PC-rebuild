import urllib.request, urllib.parse, json

UA = {"User-Agent": "Mozilla/5.0"}

def j(u):
    req = urllib.request.Request(u, headers=UA)
    with urllib.request.urlopen(req, timeout=25) as r:
        return json.loads(r.read().decode())

for q in ["vgmstream", "wwise", "wem audio", "vgm"]:
    try:
        d = j(f"https://registry.npmjs.org/-/v1/search?text={urllib.parse.quote(q)}&size=8")
        print(f"\n[{q}] total={d.get('total')}")
        for o in d["objects"]:
            p = o["package"]
            print(f"   {p['name']:34s} {p.get('version','?'):10s} {str(p.get('description'))[:70]}")
    except Exception as e:
        print(q, "FAIL", type(e).__name__, str(e)[:80])
