# -*- coding: utf-8 -*-
"""bakery_dump_v2 - Bakery rect 组件解析器（v1 的漏读修复版，不改原文件）。

v1 (`work/bakery_dump.py`) 的硬伤：
  1. `if len(raw) < 4096: continue` —— carve env 的 rect 组件只有 3,084 B，整条被跳过，
     于是 carve 的 "mapped=0" 是脚本 bug，不是原包没数据；
  2. 只看 bundle 内名字带 `_LMA` 的纹理（fileID==0），而 town 的 hlod0 building 与部分
     env 把 atlas PPtr 指向**别的包**（fileID>0），于是 atlas 数组一个都认不出来；
  3. 没有结构校验，遇到多段数组（hall）会把同 bundle 里别的 PPtr 数组误当 rect。

v2 的做法：
  * 不设长度门槛；
  * PPtr 解析带 fileID：fileID>0 时经 externals → cab → bundle 映射到 `pidname.json` 的名字，
    因此跨包 atlas 也能认；
  * 扫出所有 atlas 连续段（含跨包）与所有 MeshRenderer 连续段；
  * 对每个 MeshRenderer 段（`count` 必须正好在段前 4 B），拿离它最近、名字带 `_final`
    的 atlas 段（退化为任意 atlas 段），并逐条校验：
        idxCount == rendererCount、所有 lightmapIndex ∈ [0, atlas_n)、
        每条 rect 的 4 个 float ∈ [-0.001, 1.001] 且 w>0,h>0；
  * 校验通过才认；不通过就把原因写进 `unparsed`（含各数组段位置，方便以后继续解）。

输出（与 C# `LmDoc{items}` 直接兼容，多出的字段 JsonUtility 会忽略）：
  {"bundle":..., "items":[{"go":"<GO pathID>","atlas":"<page name>","rect":[x,y,z,w]}],
   "atlasSets":[...], "mrTotal":N, "rected":M, "unparsed":[...]}

用法：
  python work/bakery_dump_v2.py --bundle <path> --out <json>
  python work/bakery_dump_v2.py --blocks --out tmp/sublevel/coverage5_v2.json
"""
import argparse, json, os, sqlite3, struct, sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path[:0] = [os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')]
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M

NAMES = os.path.join(ROOT, 'out', 'p2', 'pidname.json')
DB = os.path.join(ROOT, 'out', 'p2', 'exastris.sqlite')

BLOCKS = {
    'c03_transition': ['assets/res/maps/c03/chunks/c03_transition.prefab.ab'],
    'c03_maincity_hall': [
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_hall_1_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_hall_2_hlod_env.prefab.ab',
    ],
    'c03_ruin': [
        'assets/res/maps/c03/sublevels/env/map_c03_ruin_1_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_ruin_2_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_ruin_hlod_env.prefab.ab',
    ],
    'map_carve_standardscene': [
        'assets/res/maps/carve/sublevels/map_carve_standardscene_env.prefab.ab',
        'assets/res/maps/carve/sublevels/map_carve_standardscene_cg_env.prefab.ab',
    ],
}


def cab_map():
    con = sqlite3.connect(f'file:{DB}?mode=ro', uri=True)
    try:
        return {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}
    finally:
        con.close()


def bkey(b):
    return b[:-3] if b and b.endswith('.ab') else b


def pptr(raw, off):
    return struct.unpack_from('<i', raw, off)[0], struct.unpack_from('<q', raw, off + 4)[0]


def pptr_runs(raw, pred, minlen=1):
    """所有 (offset, count, fileID) 的 PPtr 连续段。

    段内不要求 fileID 相同：town hlod0 building 的 atlas 数组里，9 张页各自指向
    不同的 external 文件（fileID 25/26/27/...），按 fileID 切会把一条 9 张的数组
    碎成 9 个 n=1 的段，于是永远拼不出 atlas 列表。
    """
    out, off = [], 0
    end = len(raw) - 12
    while off <= end:
        fid, pid = pptr(raw, off)
        if pred(fid, pid):
            s, f0 = off, fid
            while off <= end and pred(*pptr(raw, off)):
                off += 12
            n = (off - s) // 12
            if n >= minlen:
                out.append((s, n, f0))
            continue
        off += 4
    return out


def floats_ok(rects):
    for r in rects:
        if not (-0.001 <= r[0] <= 1.001 and -0.001 <= r[1] <= 1.001):
            return False
        if not (-0.001 <= r[2] <= 1.001 and -0.001 <= r[3] <= 1.001):
            return False
        if r[2] <= 0 or r[3] <= 0:
            return False
    return True


class Resolver:
    """fileID-aware PPtr 名字解析：externals -> cab -> bundle -> pidname。"""

    def __init__(self, names, cm):
        self.names = names
        self.cm = cm
        self._ext = {}

    def ext_keys(self, sf):
        k = self._ext.get(id(sf))
        if k is not None:
            return k
        keys = []
        try:
            for fi in sf.externals:
                cab = (fi.path or '').split('/')[-1].lower()
                keys.append(bkey(self.cm.get(cab) or ''))
        except Exception:
            pass
        self._ext[id(sf)] = keys
        return keys

    def name(self, sf, local_key, fid, pid):
        if fid == 0:
            return self.names.get(f'{local_key}|{pid}', '')
        keys = self.ext_keys(sf)
        if not (0 < fid <= len(keys)):
            return ''
        return self.names.get(f'{keys[fid - 1]}|{pid}', '')


def scan_bundle(bundle, names, cm, verbose=True, resolver=None):
    env = UnityPy.load(M.bundle_path(bundle))
    key = bkey(bundle)
    rs = resolver or Resolver(names, cm)

    mrs = {}
    for o in env.objects:
        if o.class_id == 23:
            b = o.get_raw_data()
            if len(b) >= 12:
                mrs[o.path_id] = struct.unpack_from('<q', b, 4)[0]  # m_GameObject.pathID

    res = {'bundle': bundle, 'items': [], 'atlasSets': [],
           'mrTotal': len(mrs), 'rected': 0, 'unparsed': []}
    seen = set()
    for o in env.objects:
        if o.class_id != 114:
            continue
        sf = o.assets_file
        raw = o.get_raw_data()

        def is_lma(fid, pid):
            return '_LMA' in rs.name(sf, key, fid, pid)

        def is_mr(fid, pid):
            return fid == 0 and pid in mrs

        ar = pptr_runs(raw, is_lma, 1)
        rr = pptr_runs(raw, is_mr, 2)
        if not ar or not rr:
            if ar or rr:
                res['unparsed'].append({'mb': str(o.path_id), 'size': len(raw),
                                        'atlasRuns': [a[:2] for a in ar],
                                        'rendererRuns': [r[:2] for r in rr],
                                        'why': 'missing peer array'})
            continue

        atlas_sets = []
        for a, an, af in ar:
            atl = [rs.name(sf, key, af, pptr(raw, a + 12 * k)[1]) or f'pid{pptr(raw, a + 12 * k)[1]}'
                   for k in range(an)]
            kind = 'dir' if any(n.endswith(('_dir', '_dirmask')) for n in atl) else 'final'
            atlas_sets.append({'kind': kind, 'offset': a, 'n': an, 'fileID': af, 'names': atl})
        res['atlasSets'].extend(atlas_sets)

        def score(s):
            # 偏好 _final 段，其次离 renderer 段近的
            return (0 if s['kind'] == 'final' else 1, s['offset'])

        cands = sorted(atlas_sets, key=score)
        for r_off, c, _rf in rr:
            if r_off < 4 or struct.unpack_from('<i', raw, r_off - 4)[0] != c:
                continue
            post = r_off + c * 12
            if post + 4 + c * 4 + c * 16 > len(raw):
                continue
            idx = [struct.unpack_from('<i', raw, post + 4 + 4 * k)[0] for k in range(c)]
            rects = [struct.unpack_from('<4f', raw, post + 4 + c * 4 + 16 * k) for k in range(c)]
            # lightmapIndex == -1 表示该 renderer 没被 bake（Bakery 用 -1 占位，
            # 对应 rect 全 0）；这是合法数据，只跳过这一条，不否决整块。
            keep = [k for k in range(c) if idx[k] != -1]
            if not keep or not floats_ok([rects[k] for k in keep]):
                continue
            pick = None
            for s in cands:
                if s['offset'] >= r_off - 4:
                    continue
                if all(0 <= idx[k] < s['n'] for k in keep):
                    pick = s
                    break
            if pick is None:
                continue
            atl = pick['names']
            for k in keep:
                rpid = pptr(raw, r_off + 12 * k)[1]
                go = mrs[rpid]
                if go in seen:
                    continue
                seen.add(go)
                res['items'].append({'go': str(go), 'atlas': atl[idx[k]],
                                     'rect': [round(float(v), 6) for v in rects[k]],
                                     'renderer': str(rpid)})
        if not res['items'] and rr:
            res['unparsed'].append({
                'mb': str(o.path_id), 'size': len(raw),
                'atlasRuns': [a[:2] for a in ar], 'rendererRuns': [r[:2] for r in rr],
                'why': 'no renderer run satisfies count/idx/rect validation'})
    res['rected'] = len(res['items'])
    if verbose:
        tag = 'OK' if res['items'] else 'UNPARSED'
        print(f"  {tag:8s} {os.path.basename(bundle):58s} mr={res['mrTotal']:5d} "
              f"rect={res['rected']:5d} ({100.0*res['rected']/max(1,res['mrTotal']):5.1f}%)")
    return res


def dump_block(name, bundles, names, cm, resolver):
    per = [scan_bundle(b, names, cm, resolver=resolver) for b in bundles]
    items, seen = [], set()
    for r in per:
        for it in r['items']:
            k = (it['go'], it['atlas'])
            if k in seen:
                continue
            seen.add(k)
            it2 = {'go': it['go'], 'atlas': it['atlas'], 'rect': it['rect'],
                   'from': os.path.basename(r['bundle']).replace('.prefab.ab', '')}
            items.append(it2)
    return {'block': name, 'bundles': bundles, 'mrTotal': sum(r['mrTotal'] for r in per),
            'rected': len(items), 'items': items,
            'atlasSets': [s for r in per for s in r['atlasSets']],
            'files': [{k: r[k] for k in ('bundle', 'mrTotal', 'rected', 'unparsed')} for r in per]}


def town_bundles(names, cm):
    envs = [
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_1_1_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_1_2_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_1_3_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_1_global_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_2_1_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_2_2_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_2_3_hlod_env.prefab.ab',
        'assets/res/maps/c03/sublevels/env/map_c03_maincity_town_2_global_env.prefab.ab',
    ]
    town = sorted({bkey(k.rsplit('|', 1)[0]) + '.ab' for k in names
                   if '/c03/hlod/' in k and '/hlod0/' in k and 'town' in k})
    return envs + town


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--bundle')
    ap.add_argument('--out')
    ap.add_argument('--blocks', action='store_true')
    a = ap.parse_args()
    names = json.load(open(NAMES, encoding='utf-8'))
    cm = cab_map()
    rs = Resolver(names, cm)
    os.makedirs(os.path.join(ROOT, 'tmp', 'sublevel'), exist_ok=True)

    if a.blocks:
        blocks = dict(BLOCKS)
        blocks['c03_maincity_town'] = town_bundles(names, cm)
        out = {'generatedBy': 'work/bakery_dump_v2.py', 'blocks': {}}
        for name in ('c03_transition', 'c03_maincity_hall', 'c03_maincity_town',
                     'c03_ruin', 'map_carve_standardscene'):
            print(f'== {name} ({len(blocks[name])} bundles)')
            out['blocks'][name] = dump_block(name, blocks[name], names, cm, rs)
            b = out['blocks'][name]
            print(f'   total mr={b["mrTotal"]} rect={b["rected"]} '
                  f'({100.0*b["rected"]/max(1,b["mrTotal"]):.1f}%)')
        json.dump(out, open(a.out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
        print('->', a.out)
        return

    if not a.bundle or not a.out:
        ap.error('--bundle and --out required (or --blocks)')
    r = scan_bundle(a.bundle, names, cm, resolver=rs)
    r['items'] = [{'go': it['go'], 'atlas': it['atlas'], 'rect': it['rect']} for it in r['items']]
    os.makedirs(os.path.dirname(os.path.abspath(a.out)), exist_ok=True)
    json.dump(r, open(a.out, 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(f"-> {a.out} items={len(r['items'])} unparsed={len(r['unparsed'])}")


if __name__ == '__main__':
    main()
