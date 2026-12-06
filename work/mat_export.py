r"""Export the materials a scene node references, plus the PNG textures they sample.

`scene_dump2.py` gives every node its material *names*; this script turns those names
into something Unity can rebuild: albedo PNG + tint/metallic/smoothness per material.
Textures in this build are ASTC (format 50 = ASTC_6x6) and live in their own bundles,
so each texture PPtr is resolved bundle -> pathID -> Texture2D -> `UnityPy.image`.

    python work/mat_export.py --nodes tmp/rail_nodes2.json --out tmp/materials.json --tex tmp/tex
"""
import argparse, gc, json, os, sqlite3, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)

import exa_ab; exa_ab.install()
import UnityPy
import tex_export2 as TX
import mesh_probe as M

DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')
NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')

# slot names seen in this game, best albedo first
ALBEDO = ('_BaseColorTex', '_MainTex', '_Albedo', '_DiffuseTex', '_toonmetalbrush',
          '_CloudWarpTex')
SKIP_TEX = ('_NormalTex', '_MaskTex', '_VANoise', '_VertexMask', '_ControlTex',
            '_toppNormalTex', '_DetailMask', '_RZTex', '_Flowmap', '_foamTex',
            '_causticsTex', '_damaskTex', '_underColorTex', '_NormalTex1')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--nodes', default=os.path.join(ROOT, 'tmp', 'rail_nodes2.json'))
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'materials.json'))
    ap.add_argument('--tex', default=os.path.join(ROOT, 'tmp', 'tex'))
    ap.add_argument('--db', default=DB)
    ap.add_argument('--names', default=NAMES)
    a = ap.parse_args()

    names = json.load(open(a.names, encoding='utf-8'))
    rev = {}
    for k, v in names.items():
        if v:
            rev.setdefault(v.lower(), []).append(k)
    con = sqlite3.connect(f'file:{a.db}?mode=ro', uri=True)
    cab_bundle = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}

    nodes = json.load(open(a.nodes, encoding='utf-8'))
    wanted = sorted({m for n in nodes['nodes'] for m in n['mats']})
    os.makedirs(a.tex, exist_ok=True)

    env_cache, fid_cache = {}, {}

    def env_of(bundle):
        if bundle not in env_cache:
            p = M.bundle_path(bundle)
            if not p:
                env_cache[bundle] = None
            else:
                env_cache[bundle] = UnityPy.load(p)
                fid_cache[bundle] = {}
                for bf in env_cache[bundle].files.values():
                    for cab, sf in getattr(bf, 'files', {}).items():
                        ex = []
                        try:
                            for fi in sf.externals:
                                ex.append((fi.path or '').split('/')[-1].lower())
                        except Exception:
                            pass
                        fid_cache[bundle][cab.lower()] = [cab_bundle.get(c) for c in ex]
        return env_cache[bundle]

    def resolve(bundle, pp, want_class):
        """PPtr inside `bundle` -> (bundle, path_id, name) or None."""
        fid = pp.get('m_FileID', 0) or 0
        pid = pp.get('m_PathID')
        if not pid:
            return None
        if fid == 0:
            b = bundle
        else:
            for cab, lst in fid_cache.get(bundle, {}).items():
                if 0 < fid <= len(lst):
                    b = lst[fid - 1]
                    break
            else:
                return None
        if not b:
            return None
        key = b[:-3] if b.endswith('.ab') else b
        return b, pid, (names.get(f'{key}|{pid}') or '')

    path_cache = {}

    def asset_path(b, pid):
        # resolved bundle + path_id -> bundle-relative asset path (sqlite index).  This
        # lets a regenerated table carry the original texture path instead of a PPtr.
        k = (b, pid)
        if k not in path_cache:
            r = con.execute('select path from file where bundle=? and path_id=?',
                            (b, pid)).fetchone()
            path_cache[k] = r[0] if r else ''
        return path_cache[k]

    ASSETS = os.path.join(ROOT, 'out', 'assets')
    shader_cache = {}

    def shader_name(pp):
        # m_Shader PPtr -> real shader name.  `m_Name` on the Material is the *material*
        # name; the shader name (with its Elrond/ prefix) only exists in the shader's
        # m_ParsedForm.m_Name, and pidname.json resolves bundle shaders to the literal
        # string 'unnamed'.  Read the object dump through the sqlite path: these shaders
        # ship without a TypeTree, so UnityPy's read_typetree() can raise EOFError.
        r = resolve(bundle, pp, 48)
        if not r:
            return ''
        b, pid, _ = r
        k = (b, pid)
        if k in shader_cache:
            return shader_cache[k]
        shader_cache[k] = ''
        path = asset_path(b, pid)
        if path:
            try:
                sd = json.load(open(os.path.join(ASSETS, path.replace('/', os.sep)),
                                    encoding='utf-8', errors='replace'))
                shader_cache[k] = ((sd.get('m_ParsedForm') or {}).get('m_Name') or '')
            except Exception as e:
                print(f'  ! shader json {path}: {type(e).__name__} {e}')
        return shader_cache[k]

    exported = {}
    tx_cache = {}

    def export_texture(tname, bundle, pid):
        if tname in exported:
            return exported[tname]
        env = env_of(bundle)
        if env is None:
            exported[tname] = None
            return None
        for o in env.objects:
            if o.class_id == 28 and o.path_id == pid:
                try:
                    img = o.read().image
                except Exception as e:
                    # UnityPy mis-maps streamed textures in this build; the manual
                    # header parser in tex_export2 handles them.
                    got = TX.export(tname, a.tex, names, tx_cache)
                    if got:
                        exported[tname] = got
                        return got
                    print(f'  ! {tname}: {type(e).__name__} {e}')
                    exported[tname] = None
                    return None
                safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in tname)
                path = os.path.join(a.tex, safe + '.png')
                img.save(path)
                exported[tname] = safe + '.png'
                return exported[tname]
        exported[tname] = None
        return None

    out = {}
    for i, mname in enumerate(wanted, 1):
        cands = rev.get(mname.lower()) or []
        # `color`/`smoothness` keep their legacy defaults so older consumers do not crash,
        # but `has_orig_*` says whether the value is a real material value or a fallback:
        # mats_array must never let a TINTS override replace a real value.
        rec = {'albedo': None, 'color': [0.72, 0.71, 0.69], 'metallic': 0.0,
               'smoothness': 0.35, 'has_orig_color': False, 'has_orig_smooth': False,
               'has_orig_metallic': False, 'brushOn': None, 'shader': '',
               'slots': {}, 'slotOrder': [], 'slotUV': {}, 'slotPaths': {},
               'slotEmpty': []}
        for key in cands:
            b, pid_s = key.rsplit('|', 1)
            bundle = b + '.ab'
            env = env_of(bundle)
            if env is None:
                continue
            mat = None
            for o in env.objects:
                if o.class_id == 21 and str(o.path_id) == pid_s:
                    mat = o
                    break
            if mat is None:
                continue
            d = mat.read_typetree()
            props = d.get('m_SavedProperties') or {}
            tex = {}
            uvst = {}
            for slot, v in (props.get('m_TexEnvs') or []):
                t = v.get('m_Texture') or {}
                sc = v.get('m_Scale') or {'x': 1.0, 'y': 1.0}
                of = v.get('m_Offset') or {'x': 0.0, 'y': 0.0}
                rec['slotOrder'].append(slot)
                rec['slotUV'][slot] = [float(sc.get('x', 1.0)), float(sc.get('y', 1.0)),
                                       float(of.get('x', 0.0)), float(of.get('y', 0.0))]
                if not (t.get('m_PathID') or 0):
                    # a slot that exists but has no texture: record it so the table can
                    # express "declared but empty" instead of silently dropping the slot
                    rec['slotEmpty'].append(slot)
                    continue
                r = resolve(bundle, t, 28)
                if r:
                    tex[slot] = r
                    rec['slotPaths'][slot] = asset_path(r[0], r[1])
                    uvst[slot] = tuple(rec['slotUV'][slot])
            colors = dict((k, v) for k, v in (props.get('m_Colors') or []))
            floats = dict((k, v) for k, v in (props.get('m_Floats') or []))
            ints = dict((k, v) for k, v in (props.get('m_Ints') or []))
            rec['slots'] = {k: (v[2] or f'path{v[1]}') for k, v in tex.items()}
            pick = None
            for slot in ALBEDO:
                if slot in tex:
                    pick = tex[slot]
                    break
            if pick is None:
                for slot in ('_Splat0', '_Splat1', '_Control'):
                    if slot in tex:
                        pick = tex[slot]
                        break
            if pick is None:
                for slot, v in tex.items():
                    if slot not in SKIP_TEX:
                        pick = v
                        break
            if pick is not None:
                rec['albedo'] = export_texture(pick[2] or f'path{pick[1]}', pick[0], pick[1])
                for slot, v in tex.items():
                    if v is pick and slot in uvst:
                        rec['uvst'] = list(uvst[slot])
            # `_BaseColor0` is what 69 of the 76 grey rows actually carry; `_BaseCol`,
            # `_baseCol` (SkyCube) and `_Albedo0` (T4M) cover 7 more.  Without them the
            # loop fell through to the grey default for every one of those materials.
            col = None
            for cname in ('_BaseColor0', '_BaseColor', '_Color', '_MainColor', '_TintColor',
                          '_BaseCol', '_baseCol', '_Albedo0'):
                if cname in colors:
                    col = colors[cname]
                    break
            if col:
                if isinstance(col, dict):
                    col = [col.get('r', 1.0), col.get('g', 1.0), col.get('b', 1.0)]
                rec['color'] = [round(float(x), 4) for x in col[:3]]
                rec['has_orig_color'] = True
            for fname, field in (('_Metallic', 'metallic'), ('_Glossiness', 'smoothness'),
                                 ('_Smoothness', 'smoothness')):
                if fname in floats:
                    rec[field] = round(float(floats[fname]), 4)
                    rec['has_orig_' + field] = True
            # 88 materials carry `_Roughness`, zero carry `_Glossiness`: the slot is
            # roughness, so the stored smoothness is 1 - value.  Applied after the loop so
            # it wins when both names exist.
            if '_Roughness' in floats:
                rec['smoothness'] = round(1.0 - float(floats['_Roughness']), 4)
                rec['has_orig_smooth'] = True
            # `_toonmetalbrush` is the game's only brush/specular map (no _SRM/_M/_SP slot
            # exists).  v1 got it from tmp/cmp/patch_mats.py, i.e. a later writer, so a
            # plain regeneration lost it; emit it here.
            bt = tex.get('_toonmetalbrush') or (0, '', '')
            if bt[2]:
                rec['brush'] = export_texture(bt[2], bt[0], bt[1])
            # `_BRUSH` is the per-material on/off switch for the _toonmetalbrush layer;
            # v1 bound the texture but never checked the switch (10 bound, 4 disabled).
            br = ints.get('_BRUSH') if '_BRUSH' in ints else floats.get('_BRUSH')
            if br is not None:
                rec['brushOn'] = 0 if float(br) == 0.0 else 1
            low = mname.lower()
            if 'water' in low:
                rec['kind'] = 'water'
                for slot in ('_NormalTex1', '_NormalTex', '_NormalTex0'):
                    if slot in tex:
                        rec['nrm'] = export_texture(tex[slot][2] or 'nrm', tex[slot][0], tex[slot][1])
                        break
            elif 'sky' in low:
                rec['kind'] = 'sky'
            elif 'fog' in low:
                rec['kind'] = 'fog'
            # NB: `d['m_Name']` is the *material* name.  The shader name (with its Elrond/
            # prefix) lives in the shader's m_ParsedForm.m_Name.
            rec['shader'] = shader_name(d.get('m_Shader') or {})
            if rec['brushOn'] is None and 'brush' in rec['slots']:
                rec['brushOn'] = 1
            break
        out[mname] = rec
        print(f'[{i}/{len(wanted)}] {mname}: albedo={rec["albedo"]} slots={list(rec["slots"])}')

    json.dump(out, open(a.out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    got = sum(1 for v in out.values() if v['albedo'])
    print(f'materials={len(out)} withAlbedo={got} textures={len(exported)} -> {a.out}')


if __name__ == '__main__':
    main()
