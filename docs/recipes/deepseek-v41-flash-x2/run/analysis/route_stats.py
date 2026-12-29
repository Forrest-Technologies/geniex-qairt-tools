"""Analyse round5/route.bin (records: int32 layer,row,nrows,0 + 384 float32 router scores)."""
import sys
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]/'deps'))
import numpy as np
from pathlib import Path
p=Path(__file__).with_name('route.bin')
rec=np.dtype([('layer','<i4'),('row','<i4'),('nr','<i4'),('z','<i4'),('s','<f4',384)])
d=np.fromfile(p,rec)
print('records',len(d),'layers',np.unique(d['layer']).size)
single=d[d['nr']==1]
print('single-token records',len(single),'tokens',len(single)//40)
L=40
order=np.argsort(-single['s'],axis=1)[:,:16]
top=np.take_along_axis(single['s'],order,1)
lay=single['layer']
# global usage concentration with exact top2
use=np.zeros((L,384),np.int64)
for l in range(L):
    o=order[lay==l][:,:2].ravel();use[l]=np.bincount(o,minlength=384)
tot=use.sum()
flat=np.sort(use.ravel())[::-1];cum=np.cumsum(flat)/tot
for frac in (.05,.10,.15,.20,.25,.30,.40,.50):
    n=int(frac*L*384);print(f'  top {frac:4.0%} experts ({n}) cover {cum[n-1]:.3f} of top2 selections')
print('distinct experts ever used',int((use>0).sum()),'of',L*384)
print('score ratio top2/top1 median %.3f, top3/top2 median %.3f, top8/top2 median %.3f'%(np.median(top[:,1]/top[:,0]),np.median(top[:,2]/top[:,1]),np.median(top[:,7]/top[:,1])))
# split: first half of tokens decides the resident set, second half tested (generalisation)
T=len(single)//40
tok=np.repeat(np.arange(T),40)[:len(single)] if np.all(lay[:40]==np.arange(40)) else None
if tok is None:
    tok=np.cumsum(lay==0)-1
half=T//2
train=tok<half;test=~train
utrain=np.zeros((L,384),np.int64)
for l in range(L):
    o=order[(lay==l)&train][:,:2].ravel();utrain[l]=np.bincount(o,minlength=384)
for frac in (.10,.20,.30,.40):
    n=int(frac*L*384);thr=np.sort(utrain.ravel())[::-1][n-1]
    res=utrain>=max(thr,1)
    o=order[test];ll=lay[test];s=top[test]
    r=res[ll[:,None],o]                      # resident flags for top16
    hit=r[:,:2].mean()
    # never-stall routing: best two resident among top16
    k=np.argsort(~r,axis=1,kind='stable')[:,:2]
    sub=np.take_along_axis(s,k,1);ok=np.take_along_axis(r,k,1)
    mass_true=s[:,:2].sum(1);mass_sub=np.where(ok,sub,0).sum(1)
    print(f'  static {frac:.0%} ({int(res.sum())} experts, {res.sum()*6.3/1024:.1f} GiB) from first half: exact-hit {hit:.3f}  never-stall score mass kept {np.mean(mass_sub/mass_true):.3f}  no-resident-in-top16 {1-ok.mean():.4f}')
# LRU simulation, exact routing
from collections import OrderedDict
for cap in (1500,2500,4000,5500):
    c=OrderedDict();h=m=0
    for i in range(len(single)):
        for e in order[i,:2]:
            k=(int(lay[i]),int(e))
            if k in c:c.move_to_end(k);h+=1
            else:
                m+=1;c[k]=1
                if len(c)>cap:c.popitem(last=False)
    print(f'  LRU cap {cap} ({cap*6.3/1024:.1f} GiB): hit {h/(h+m):.3f}  misses/token {m/T:.1f}')
