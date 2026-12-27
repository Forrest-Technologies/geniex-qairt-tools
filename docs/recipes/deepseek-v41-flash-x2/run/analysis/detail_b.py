import re,statistics as st,sys
from collections import defaultdict
p=sys.argv[1];want=sys.argv[2] if len(sys.argv)>2 else 'DETAILB5'
rows=[]
for l in open(p,encoding='utf8',errors='replace'):
    if l.startswith(want+' '):rows.append({k:int(a) for k,a,b in re.findall(r'(\S+)=(\d+)/(\d+)',l)})
if not rows:raise SystemExit('none')
keys=defaultdict(list)
for r in rows:
    for k,v in r.items():keys[k].append(v)
tot=[sum(r.values()) for r in rows]
print(f'{want}: {len(rows)} graphs, total median {st.median(tot)/1000:.1f} ms')
for med,k in sorted(((st.median(v),k) for k,v in keys.items()),reverse=True)[:24]:print(f'  {k:16s} median {med:8.0f} us')
fb=defaultdict(list);sm=defaultdict(list)
for l in open(p,encoding='utf8',errors='replace'):
    if l.startswith('FAULTS '):
        v=[int(x) for x in l.split()[1:]];fb[v[0]].append(v[1:])
    if l.startswith('SMALL '):
        v=[int(x) for x in l.split()[1:]];sm[v[0]].append(v[1:])
for b in sorted(fb):
    if len(fb[b])>3:print(f'faults batch {b}: '+' '.join(f'{n}={st.median([r[i] for r in fb[b]]):.0f}' for i,n in enumerate(['other','MUL_MAT_ID','shexp','attn','output','other_mm','get_rows'])))
for n in sorted(sm):
    if len(sm[n])>3:print(f'small graph {n} nodes: n={len(sm[n])} median {st.median([r[0] for r in sm[n]])/1000:.1f} ms faults {st.median([r[1] for r in sm[n]]):.0f}')
