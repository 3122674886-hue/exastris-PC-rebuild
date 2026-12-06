import os,sys,sqlite3
ROOT=r'D:\Desktop\ExAstris'
sys.path[:0]=[os.path.join(ROOT,'pylibs'),os.path.join(ROOT,'work')]
import exa_ab; exa_ab.install()
import UnityPy
b=sys.argv[1]
con=sqlite3.connect(f'file:{os.path.join(ROOT,"out","p2","exastris.sqlite")}?mode=ro',uri=True)
row=con.execute('select src,cabs from bundle where path=?',(b,)).fetchone()
print('bundle row:',row and row[0], row and row[1])
for base in ('raw/files/Download','raw/apk_ab'):
    p=os.path.join(ROOT,base,b)
    if os.path.exists(p): break
else:
    print('missing file',b); sys.exit()
e=UnityPy.load(p)
names=[k for bf in e.files.values() for k in getattr(bf,'files',{})]
print('files in bundle:',[n for n in names if n.endswith('.resS')] or names[:3])
for o in e.objects:
    if o.class_id!=43: continue
    try: d=o.read_typetree()
    except Exception as ex: print('  tree fail',ex); continue
    sd=d.get('m_StreamData') or {}
    print('  mesh',d.get('m_Name'),'size',sd.get('size'),'path',(sd.get('path') or '')[-40:])
    break
