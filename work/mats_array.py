"""Turn `materials.json` (name -> albedo/colour/pbr) into the flat array the Unity
builder reads, applying the per-family fixes the shaders need:

    water   -> translucent-looking blue, no albedo (its maps are normal/foam, not colour)
    sky/fog -> hidden (the builder skips these by name)
    billboard / light / default -> tints, so they stop rendering as white slabs

Every fallback here is gated on `has_orig_*` from mat_export: a real material value
(from `_BaseColor0`, `_Roughness`, `_Metallic`, ...) must never be replaced by a TINTS
stand-in.  The table also carries `shader`, `brushOn` and one field per original texture
slot family, plus `slotsRaw` with the full 708-entry slot table (empty slots included).

    python work/mats_array.py tmp/plaza_materials.json D:\\tools\\test\\plaza\\materials_array.json
"""
import json
TEXDIR = 'D:/tools/test/tex'
import os
import sys


def family(name):
    n = name.lower()
    if 'water' in n:
        return 'water'
    if 'cloud' in n:
        return 'cloud'
    if 'sky' in n or 'fog' in n:
        return 'sky'
    if 'billboard' in n:
        return 'billboard'
    if 'object_light' in n or 'light_01' in n:
        return 'light'
    if n.endswith('defaultmaterial') or n == 'defaultmaterial':
        return 'plain'
    return ''


def scale_for(name):
    n = name.lower()
    if 'decal' in n:
        return 0.2
    if any(k in n for k in ('floor', 'road', 'ground', 'track', 'plaza')):
        return 0.2
    if 'terrain' in n or 'splat' in n:
        return 0.5
    if 'wall' in n or 'roof' in n:
        return 0.35
    return 0.3


# One explicit field per original texture-slot family.  MultiLayer / TerrainT4M get
# dedicated handling below because their `_SplatN` slots are normals for one shader and
# colours for the other.
SLOT_OF = {
    'rmgi': '_RMGITexture', 'baseNrm': '_BaseNormalTex',
    'splat1Color': '_Splat1Color', 'splat2Color': '_Splat2Color',
    'noise': '_NoiseTex', 'noise3d': '_Noise3DTex', 'flowmap': '_Flowmap',
    'controlTex': '_ControlTex', 'waterRZ': '_RZTex', 'waterCaustics': '_causticsTex',
    'waterDamask': '_damaskTex', 'waterFoam': '_foamTex', 'waterUnder': '_underColorTex',
    'skyFlowmap': '_SkyFlowmap', 'skyTex2': '_Tex2', 'dtNormal': '_DT_Normal',
    'fgtu': '_FGTU_Tex', 'waterNrm': '_NormalTex1',
}

TINTS = {
    'water': (0.22, 0.40, 0.46, 0.9, 0.1),
    'cloud': (1.00, 1.00, 1.00, 0.3, 0.0),
    'billboard': (0.10, 0.12, 0.16, 0.15, 0.0),
    'light': (0.85, 0.90, 1.00, 0.6, 0.0),
    'plain': (0.45, 0.44, 0.42, 0.25, 0.0),
}


def main():
    src, dst = sys.argv[1], sys.argv[2]
    mats = json.load(open(src, encoding='utf-8'))
    # Which materials the original rendered with alpha blending.  The game's own shader
    # name is not recoverable (bundle objects are "unnamed"), but the keyword set is, and
    # `_ALPHA_ON` is the one that changes the blend state rather than a texture fetch.
    smap_path = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                             'out', 'p5', 'shader_map.json')
    alpha = set()
    if os.path.exists(smap_path):
        for name, v in json.load(open(smap_path, encoding='utf-8')).items():
            if '_ALPHA_ON' in (v.get('keywords') or '').upper():
                alpha.add(name)
    items = []
    for k, v in sorted(mats.items()):
        fam = family(k)
        albedo = v.get('albedo') or ''
        if fam == 'water':
            albedo = ''          # its maps are normal/foam/under-colour, not a colour map
        # `has_orig_*` = the value came from the real material, not from a fallback.
        # Without this the TINTS table silently rewrote 13 materials' real values on
        # every regeneration (5 billboards' smoothness 0 -> 0.15 was the visible one).
        has_c = bool(v.get('has_orig_color'))
        has_s = bool(v.get('has_orig_smooth'))
        has_m = bool(v.get('has_orig_metallic'))
        smooth = float(v['smoothness']) if has_s else float(v.get('smoothness') or 0.35)
        item = dict(name=k, albedo=albedo, r=float(v['color'][0]), g=float(v['color'][1]),
                    b=float(v['color'][2]), metallic=float(v.get('metallic') or 0.0),
                    smooth=smooth, scale=scale_for(k))
        if fam in TINTS:
            r, g, b, s, m = TINTS[fam]
            if not has_c:
                item.update(r=r, g=g, b=b)
            if not has_s:
                item['smooth'] = s
            if not has_m:
                item['metallic'] = m
        if k in alpha:
            item['alpha'] = True
        for key in ('sx', 'sy', 'ox', 'oy'):
            if key in v:
                item[key] = float(v[key])
        # normal maps: 76 of 92 materials carry a _NormalTex slot, but nothing ever
        # forwarded it, so every surface rendered flat.  Only keep it when the PNG was
        # actually exported, otherwise the builder would bind a missing file.
        sl0 = v.get('slots') or {}
        nrm = sl0.get('_NormalTex') or sl0.get('_BumpMap') or v.get('nrm')
        if nrm:
            base = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in nrm)
            if os.path.exists(os.path.join(TEXDIR, base + '.png')):
                item['nrm'] = base + '.png'
        if v.get('nrm') and 'nrm' not in item:
            item['nrm'] = v['nrm']
        # T4M / MultiLayer keep their normal map in `_BaseNormalTex`, not `_NormalTex`;
        # patch_mats.py used to add it afterwards, which made a plain regeneration lose it.
        if 'nrm' not in item and sl0.get('_BaseNormalTex'):
            base = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in sl0['_BaseNormalTex'])
            if os.path.exists(os.path.join(TEXDIR, base + '.png')):
                item['nrm'] = base + '.png'
        if v.get('kind'):
            item['kind'] = v['kind']
        elif fam and fam not in ('sky',):
            # the builder branches on kind: water, cloud, light, plain, billboard, terrain.
            # `sky` stays unkinded because the sky material is replaced wholesale.
            item['kind'] = fam
        # four-layer terrain: the control mask plus up to four splat colour maps.  The
        # Unity builder switches these to the EXA_T4M keyword on the Bakery-lit shader so
        # the terrain keeps its baked lightmap while blending the layers.
        # Only the big island terrain materials go this way: the station's own *_T4M walls
        # name their maps differently (_Splat1 = normal, _Splat1Color = colour) and their
        # single base colour already looks right.
        sl = v.get('slots') or {}
        shname = v.get('shader') or ''
        n_low = k.lower()
        # `_T4M` is the station-walls family too (10 MultiLayer, 52 renderers).  Its
        # `_SplatN` are NORMALS and `_SplatNColor` are colours, so it must not go down
        # the four-colour terrain path; its layers are emitted as explicit fields instead.
        is_multi = shname == 'Elrond/MultiLayer'
        is_terrain = 'terrain' in n_low or (n_low.endswith('_t4m') and not is_multi)
        if is_terrain and sl.get('_Control') and any(
                sl.get('_Splat%dColor' % i) or sl.get('_Splat%d' % i) for i in range(4)):
            item['control'] = sl['_Control']
            item['splat'] = [(sl.get('_Splat%dColor' % i) or sl.get('_Splat%d' % i) or '')
                             for i in range(4)]
            item['kind'] = 'terrain'
            albedo0 = item['splat'][0]
            if albedo0 and not item['albedo']:
                item['albedo'] = albedo0 + '.png'
        # ---- every original texture slot family, and the zero-loss raw table ----
        def spng(slot):
            t = sl.get(slot)
            return (t + '.png') if t and not t.startswith('path') else ''

        if shname:
            item['shader'] = shname
        if v.get('brush'):
            item['brush'] = v['brush']
        if v.get('brushOn') is not None:
            item['brushOn'] = int(v['brushOn'])
        if is_multi:
            item['splatNrm'] = [spng('_Splat%d' % i) for i in range(4)]
            if sl.get('_Control'):
                item['control'] = sl['_Control']
        if shname == 'Elrond/Surface/TerrainT4M':
            item['nrmLayers'] = [spng('_NormalTex%d' % i) for i in range(4)]
        for field, slot in SLOT_OF.items():
            if field == 'waterNrm' and shname == 'Elrond/Surface/TerrainT4M':
                continue             # that shader keeps four layers in nrmLayers
            t = spng(slot)
            if t and field not in item:
                item[field] = t
        mk = spng('_MaskTex')
        if mk:
            item['mask'] = mk

        order = v.get('slotOrder') or list(sl.keys())
        uv = v.get('slotUV') or {}
        paths = v.get('slotPaths') or {}
        empt = set(v.get('slotEmpty') or [])
        raw = []
        for slot in order:
            nm = sl.get(slot) or ''
            if nm.startswith('path'):
                nm = ''
            u = uv.get(slot) or [1.0, 1.0, 0.0, 0.0]
            raw.append({'slot': slot, 'tex': (nm + '.png') if nm else None,
                        'asset': paths.get(slot) or None, 'empty': not nm,
                        'exported': bool(nm) and os.path.exists(os.path.join(TEXDIR, nm + '.png')),
                        'sx': round(float(u[0]), 5), 'sy': round(float(u[1]), 5),
                        'ox': round(float(u[2]), 5), 'oy': round(float(u[3]), 5)})
        for slot in empt:
            if slot not in order:
                raw.append({'slot': slot, 'tex': None, 'asset': None, 'empty': True,
                            'exported': False, 'sx': 1.0, 'sy': 1.0, 'ox': 0.0, 'oy': 0.0})
        item['slotsRaw'] = raw        # always present: [] means "no slot at all"
        item['albedo'] = item.get('albedo') or ''
        items.append(item)

    # Materials that exist only in hand-placed extra geometry (the cliff rocks added by
    # cliff_splice.py) are not in materials.json; keep them when regenerating or the rocks
    # silently lose their material (they render untextured and noMat goes 0 -> 7).
    extra = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))),
                         'tmp', 'cliff_array.json')
    if os.path.exists(extra):
        have = {it['name'] for it in items}
        try:
            blob = json.load(open(extra, encoding='utf-8'))
            for it in (blob['items'] if isinstance(blob, dict) else blob):
                if it.get('name') not in have:
                    items.append(it)
        except Exception as e:
            print('cliff_array skipped:', e)

    json.dump({'items': items}, open(dst, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    got = sum(1 for i in items if i['albedo'])
    print(f'items={len(items)} withAlbedo={got} -> {dst}')


if __name__ == '__main__':
    main()
