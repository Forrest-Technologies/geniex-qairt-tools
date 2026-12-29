import re,statistics as st,sys
from collections import defaultdict
p=sys.argv[1];by=defaultdict(list)
for l in open(p,encoding='utf8',errors='replace'):
    if l.startswith('TIME '):
        v=[int(x) for x in l.split()[1:]]
        by[v[0]].append(v[1:])
names=['other','MUL_MAT_ID','shexp','attn','output','other_mm','get_rows']
for b in sorted(by):
    rows=by[b];tot=[sum(r) for r in rows]
    print(f'batch {b:2d}: n={len(rows):4d} total mean {st.mean(tot)/1000:7.1f} ms median {st.median(tot)/1000:7.1f} | '+' '.join(f'{n}={st.median([r[i] for r in rows])/1000:.1f}' for i,n in enumerate(names)))
