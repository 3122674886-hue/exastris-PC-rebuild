r"""Export exactly the meshes the railway scene needs, as binary vertex buffers.

`mesh_bin.py` only walks a bundle list; the scene's 243 mesh names are spread over 49
bundles (the OBJ directory carries thousands of unrelated meshes), so invert the
`bundle|pathID -> name` index instead and pull just those objects.

    python work/mesh_bin_scene.py --nodes D:/tools/test/rail_nodes.json --out tmp/meshes
"""
import argparse, json, os, struct, sys

ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT, 'pylibs'), os.path.join(ROOT, 'work')):
    if p not in sys.path:
        sys.path.insert(0, p)
import exa_ab; exa_ab.install()
import UnityPy
import mesh_probe as M
import mesh_export4 as E
import mesh_bin as B


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('--nodes', default=r'D:\tools\test\rail_nodes.json')
    ap.add_argument('--names', default=os.path.join(ROOT, 'out', 'p2', 'pidname.json'))
    ap.add_argument('--out', default=os.path.join(ROOT, 'tmp', 'meshes'))
    a = ap.parse_args()

    nodes = json.load(open(a.nodes, encoding='utf-8'))
    need = {n['mesh'] for n in nodes['nodes'] if n.get('mesh')}
    names = json.load(open(a.names, encoding='utf-8'))

    by_bundle = {}
    for k, v in names.items():
        if v in need:
            bundle, pid = k.rsplit('|', 1)
            by_bundle.setdefault(bundle, []).append(int(pid))
    print(f'meshes={len(need)} bundles={len(by_bundle)}')
    os.makedirs(a.out, exist_ok=True)

    done, failed = set(), []
    for i, (bundle, pids) in enumerate(sorted(by_bundle.items()), 1):
        path = M.bundle_path(bundle + '.ab')
        if not path:
            failed.append(bundle)
            continue
        env = UnityPy.load(path)
        res = E.res_bytes(env)
        want = set(pids)
        for o in env.objects:
            if o.class_id != 43 or o.path_id not in want:
                continue
            try:
                m = E.parse_mesh(o.get_raw_data())
                vd = E.vertex_bytes(m, None)
                got = B.build(vd, m['chans'], m['vcount']) if vd else None
            except Exception as e:
                print(f'FAIL {m.get("m_Name") if "m" in dir() else o.path_id}: {type(e).__name__} {e}')
                continue
            if not got:
                failed.append(f'{bundle}:{o.path_id}')
                continue
            P, N, T, T1 = got
            idx = bytes(m.get('m_IndexBuffer') or b'')
            fmt = m.get('m_IndexFormat') or 0
            icount = len(idx) // (2 if fmt == 0 else 4)
            indices = (struct.unpack_from('<%dH' % icount, idx, 0) if fmt == 0
                       else struct.unpack_from('<%dI' % icount, idx, 0))
            name = m.get('m_Name') or str(o.path_id)
            bpe = 2 if fmt == 0 else 4
            subs = []
            for sm in (m.get('m_SubMeshes') or []):
                st = int(int(sm.get('firstByte') or 0) / bpe)
                cnt = int(sm.get('indexCount') or 0)
                if cnt > 0 and st + cnt <= icount:
                    subs.append((st, cnt))
            if subs and sum(c for _, c in subs) != icount:
                subs = []
            flags = (1 if N else 0) | (2 if T else 0) | (4 if T1 else 0)
            safe = ''.join(c if c.isalnum() or c in '-_.' else '_' for c in name)
            with open(os.path.join(a.out, safe + '.bin'), 'wb') as f:
                f.write(struct.pack('<IIIi', B.MAGIC, m['vcount'], icount, flags))
                f.write(struct.pack('<%df' % (len(P) * 3), *[c for v in P for c in v]))
                if N:
                    f.write(struct.pack('<%df' % (len(N) * 3), *[c for v in N for c in v]))
                if T:
                    f.write(struct.pack('<%df' % (len(T) * 2), *[c for v in T for c in v]))
                if T1:
                    f.write(struct.pack('<%df' % (len(T1) * 2), *[c for v in T1 for c in v]))
                f.write(struct.pack('<%dI' % icount, *indices))
                if subs:
                    f.write(struct.pack('<I', len(subs)))
                    for st, cnt in subs:
                        f.write(struct.pack('<II', st, cnt))
            done.add(name)
        print(f'[{i}/{len(by_bundle)}] {bundle[:60]}: done={len(done)}/{len(need)}')
        del env
    have = {os.path.splitext(f)[0] for f in os.listdir(a.out)}
    print(f'exported={len(done)} have={len(have)} missing={len(need - have)} failed={len(failed)}')
    if need - have:
        print('missing sample:', sorted(need - have)[:6])
    if failed:
        print('failed sample:', failed[:6])


if __name__ == '__main__':
    main()
