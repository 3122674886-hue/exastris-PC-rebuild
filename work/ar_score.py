r"""Score an AssetRipper export: how much real data actually made it out.

    python work/ar_score.py <ExportedProject dir> [--json out.json]
"""
import argparse, json, os, re, sys

HEADER = {'m_ObjectHideFlags', 'm_CorrespondingSourceObject', 'm_PrefabInstance', 'm_PrefabAsset',
          'm_GameObject', 'm_Enabled', 'm_EditorHideFlags', 'm_Script', 'm_Name',
          'm_EditorClassIdentifier'}
FIELD = re.compile(r'^  ([A-Za-z_<][^:]*):', re.M)


def score(root):
    mono = with_fields = fields = prefabs = yaml_files = garbage = 0
    per_class = {}
    for dirpath, _, names in os.walk(root):
        for n in names:
            if not n.endswith(('.prefab', '.asset', '.unity')):
                continue
            yaml_files += 1
            prefabs += n.endswith('.prefab')
            path = os.path.join(dirpath, n)
            try:
                with open(path, encoding='utf-8', errors='replace') as f:
                    txt = f.read()
            except OSError:
                continue
            for block in txt.split('--- !u!114 ')[1:]:
                mono += 1
                names_ = [m for m in FIELD.findall(block) if m not in HEADER]
                if names_:
                    with_fields += 1
                fields += len(names_)
                for v in re.findall(r': (-?\d+\.\d+(?:e[-+]\d+)?)', block):
                    fv = float(v)
                    if abs(fv) > 1e6 or (fv != 0 and abs(fv) < 1e-6):
                        garbage += 1
    return {'yaml_files': yaml_files, 'prefabs': prefabs, 'mono': mono,
            'mono_with_fields': with_fields, 'fields': fields, 'garbage_floats': garbage}


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('root')
    ap.add_argument('--json')
    args = ap.parse_args()
    r = score(args.root)
    pct = (100.0 * r['mono_with_fields'] / r['mono']) if r['mono'] else 0
    print(json.dumps(r, indent=1))
    print(f"MonoBehaviour: {r['mono_with_fields']}/{r['mono']} 有字段 ({pct:.1f}%), "
          f"共 {r['fields']} 个字段, 垃圾浮点 {r['garbage_floats']}")
    if args.json:
        json.dump(r, open(args.json, 'w'), indent=1)


if __name__ == '__main__':
    main()
