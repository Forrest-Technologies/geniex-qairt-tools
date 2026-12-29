"""Offline cache policy simulation on round5/route.bin (exact top-2 routing trajectory).
For each policy: fraction of true top-2 selections that are resident when needed, and loads per token."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'deps'))
import numpy as np
rec=np.dtype([('layer','<i4'),('row','<i4'),('nr','<i4'),('z','<i4'),('s','<f4',384)])
d=np.fromfile(Path(__file__).with_name('route.bin'),rec)
d=d[d['nr']==1]
T=len(d)//40
S=d['s'][:T*40].reshape(T,40,384)
order=np.argsort(-S,axis=2)
prof=np.fromfile(Path(__file__).with_name('experts.profile'),'<i4').reshape(40,384) if Path(__file__).with_name('experts.profile').exists() else None
def run(name,cap,k,mode='lru',decay=0.9,warm=True):
    """k: how many top candidates per layer are requested for loading after each token (k=2: only the used ones)."""
    last=np.full((40,384),-10**9,np.int64);res=np.zeros((40,384),bool);n=0
    ema=np.zeros((40,384),np.float32)
    if warm and prof is not None:
        idx=np.argsort(-prof.ravel())[:cap];res.ravel()[idx]=True;last.ravel()[idx]=-1;n=cap
    hit=tot=loads=0;topk_hit=0
    for t in range(T):
        o=order[t]
        r2=res[np.arange(40)[:,None],o[:,:2]]
        hit+=r2.sum();tot+=80
        # after the token: request top-k of each layer (those used first)
        if mode=='lru':
            want=o[:,:k]
            for l in range(40):
                for e in want[l]:
                    if not res[l,e]:res[l,e]=True;n+=1;loads+=1
                    last[l,e]=t
            if n>cap:
                flat=np.where(res.ravel(),last.ravel(),10**9)
                ev=np.argpartition(flat,n-cap)[:n-cap];res.ravel()[ev]=False;n=cap
        else:
            ema=decay*ema+S[t]/S[t].max(axis=1,keepdims=True)
            ema[np.arange(40)[:,None],o[:,:2]]+=1.0
            thr=np.partition(ema.ravel(),-cap)[-cap]
            new=ema>=thr
            loads+=int((new&~res).sum());res=new
    print(f'  {name:34s} cap {cap} ({cap*6.3/1024:4.1f} GiB): top2 resident {hit/tot:.3f}  misses/token {(tot-hit)/T:5.1f}  loads/token {loads/T:5.1f}')
print(T,'tokens')
for cap in (2500,3000):
    run('LRU used (k=2)',cap,2)
    run('LRU top-3 seen',cap,3)
    run('LRU top-4 seen',cap,4)
    run('LRU top-6 seen',cap,6)
    run('LRU top-8 seen',cap,8)
    run('EMA scores decay .9',cap,0,'ema',0.9)
    run('EMA scores decay .97',cap,0,'ema',0.97)
