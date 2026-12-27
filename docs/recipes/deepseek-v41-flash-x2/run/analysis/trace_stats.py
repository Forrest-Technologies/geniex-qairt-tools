"""Summarise A16_TRACE DETAIL lines of a server log: per-stage mean and median microseconds per decoded token.
Usage: trace_stats.py results/x.log [last_n]"""
import sys,re,statistics as st
from collections import defaultdict
p=sys.argv[1];last=int(sys.argv[2]) if len(sys.argv)>2 else 300
rows=[]
for line in open(p,encoding='utf8',errors='replace'):
    if line.startswith('DETAIL'):
        rows.append({k:(int(a),int(b)) for k,a,b in re.findall(r'(\S+)=(\d+)/(\d+)',line)})
rows=rows[-last:]
if not rows:raise SystemExit('no DETAIL lines')
keys=defaultdict(list)
for r in rows:
    for k,(us,n) in r.items():keys[k].append(us)
tot=[sum(v[0] for v in r.values()) for r in rows]
print(f'{p}: {len(rows)} tokens, total mean {st.mean(tot)/1000:.1f} ms median {st.median(tot)/1000:.1f} ms p10 {sorted(tot)[len(tot)//10]/1000:.1f} ms')
out=sorted(((st.mean(v)*len(v)/len(rows),st.median(v),k,rows[-1][k][1]) for k,v in keys.items()),reverse=True)
for mean,med,k,n in out[:22]:print(f'  {k:16s} mean {mean:8.0f} us  median {med:8.0f} us  nodes {n}')
