r"""Export game meshes to OBJ, reading vertex data from the .resS streaming sidecar.

Layout (walked byte-by-byte, out/p2/tt/README.md):
  m_Name, m_SubMeshes(+AABB), m_Shapes, bone/flags/index-format block,
  m_IndexBuffer, m_VertexData{ m_VertexCount, m_Channels[14], <zeros>, m_StreamData }
Vertex bytes live in CAB-*.resS at m_StreamData.offset.
"""
import argparse, os, struct, sys
ROOT = r'D:\Desktop\ExAstris'
for p in (os.path.join(ROOT,'pylibs'), os.path.join(ROOT,'work')):
    if p not in sys.path: sys.path.insert(0,p)
import exa_ab; exa_ab.install()
import UnityPy

FMT = {0:('f',4),1:('e',2),2:('B',1),3:('b',1),4:('H',2),5:('h',2),
       6:('B',1),7:('b',1),8:('H',2),9:('h',2),10:('I',4),11:('i',4)}

def rd_str(b,p):
    n = struct.unpack_from('<i',b,p)[0]
    if n<0 or p+4+n>len(b): raise ValueError('bad str')
    return b[p+4:p+4+n].decode('utf-8','replace'), p+4+((n+3)//4*4)

def parse(b):
    p=0; name,p=rd_str(b,p)
    nsub=struct.unpack_from('<i',b,p)[0]; p+=4
    for _ in range(nsub):
        icnt=struct.unpack_from('<I',b,p+4)[0]; vc=struct.unpack_from('<I',b,p+20)[0]
        p+=48
    p+=8                       # m_Shapes
    p+=36                      # bone hashes / flags / index format
    isz=struct.unpack_from('<i',b,p)[0]; p+=4
    idx=b[p:p+isz]; p+=isz
    vcnt=struct.unpack_from('<i',b,p)[0]; p+=4
    nch=struct.unpack_from('<i',b,p)[0]; p+=4
    chans=[struct.unpack_from('<4B',b,p+4*i) for i in range(nch)]; p+=4*nch
    i=b.find(b'archive:/')
    if i<0: raise ValueError('no stream data')
    off=struct.unpack_from('<I',b,i-12)[0]
    ssz=struct.unpack_from('<I',b,i-8)[0]
    n=struct.unpack_from('<i',b,i-4)[0]
    path=b[i:i+n].decode('utf-8','replace')
    return dict(name=name, idx=idx, vcnt=vcnt, chans=chans, off=off, size=ssz, path=path, subs=nsub)

import sqlite3
_CAB = None
_CACHE = {}


def cab_map():
    global _CAB
    if _CAB is None:
        con = sqlite3.connect('file:out/p2/exastris.sqlite?mode=ro', uri=True)
        _CAB = {c.lower(): b for c, b in con.execute('select cab, bundle from cab')}
    return _CAB


def bundle_res(path):
    cab = path.split('/')[-1].replace('.resS', '').lower()
    b = cab_map().get(cab)
    if not b:
        return None
    for base in ('raw/files/Download', 'raw/apk_ab'):
        p = os.path.join(base, b)
        if os.path.exists(p):
            if p in _CACHE:
                return _CACHE[p]
            try:
                e = UnityPy.load(p)
                _r = res_bytes(e, p)[1]
            except Exception:
                _r = None
            _CACHE[p] = _r
            if len(_CACHE) > 40:
                _CACHE.clear()
            return _r
    return None


def res_bytes(env, fname):
    for bf in env.files.values():
        for k,v in getattr(bf,'files',{}).items():
            if k.endswith('.resS'):
                try: return k, bytes(v)
                except Exception:
                    try: return k, v.read()
                    except Exception: pass
    return None, None

def main():
    ap=argparse.ArgumentParser(); ap.add_argument('bundle'); ap.add_argument('--out',required=True)
    ap.add_argument('--limit',type=int,default=0); a=ap.parse_args()
    os.makedirs(a.out,exist_ok=True)
    env=UnityPy.load(a.bundle)
    rname, rdata = res_bytes(env, a.bundle)
    done=0
    for o in env.objects:
        if o.class_id!=43: continue
        m=parse(o.get_raw_data())
        if not rdata:
            rdata = bundle_res(m['path'])
        if not rdata:
            continue
        vd=rdata[m['off']:m['off']+m['size']]
        # stream strides
        streams={}
        for s,off,fmt,dim in m['chans']:
            code,size=FMT.get(fmt,('f',4)); end=off+dim*size
            b0,st=streams.get(s,(0,0)); streams[s]=(b0,max(st,end))
        starts={}; cur=0
        for s in sorted(streams): starts[s]=cur; cur+=streams[s][1]*m['vcnt']
        chans=m['chans']; stream,off0,fmt,dim=chans[0]
        code,size=FMT.get(fmt,('f',4)); base=starts[stream]; stride=streams[stream][1]
        idx=struct.unpack_from('<%dH'%(len(m['idx'])//2), m['idx'])
        fn=os.path.join(a.out,(m['name'] or str(o.path_id))+'.obj')
        with open(fn,'w',encoding='utf-8') as f:
            f.write('# %s\n'%m['name'])
            for i in range(m['vcnt']):
                o0=base+i*stride+off0
                x,y,z=struct.unpack_from('<3'+code, vd, o0)
                f.write('v %.4f %.4f %.4f\n'%(x,y,z))
            for i in range(0,len(idx)-2,3):
                f.write('f %d %d %d\n'%(idx[i]+1,idx[i+1]+1,idx[i+2]+1))
        print(f"{m['name']}: v={m['vcnt']} tris={len(idx)//3} off={m['off']} path={m['path'][:40]}")
        done+=1
        if a.limit and done>=a.limit: break
    print('meshes',done)

if __name__=='__main__': main()
