import sys, os
ROOT = r'D:\Desktop\ExAstris'
sys.path.insert(0, os.path.join(ROOT, 'work'))
from mdata import Meta
from tt_tree import TreeBuilder

m = Meta(); tb = TreeBuilder(m)
for probe, ns in (('ActivationTrack', 'UnityEngine.Timeline'),
                  ('AddRoundAPActionNode', 'XNode.SkillLogicNode'),
                  ('AndNode', 'XNode.CommonNode')):
    td = tb.resolve(probe, ns)
    print(f'\n== {probe} td={td} {m.name(td)}')
    chain = m.ancestors(td)
    print('  chain:', [f'{i}:{m.name(i)}' for i in chain])
    for t in reversed(chain):
        fs = m.fields(t)
        if fs:
            print(f'   [{m.name(t)}] {len(fs)}: ' + ', '.join(f'{n}:{m.type_name(ti)}' for n, ti, _ in fs))
