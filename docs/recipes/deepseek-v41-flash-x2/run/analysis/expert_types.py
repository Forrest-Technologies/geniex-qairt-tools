import sys,glob,collections,re,math
sys.path.insert(0,'.')
from layout import header
T={0:'f32',1:'f16',2:'q4_0',8:'q8_0',10:'q2_K',13:'q5_K',16:'iq2_xxs',17:'iq2_xs',19:'iq1_s',29:'iq1_m',30:'bf16',41:'q1_0'}
BPW={'iq2_xxs':2.0625,'iq2_xs':2.3125,'iq1_s':1.5625,'iq1_m':1.75,'q1_0':1.125}
L=collections.defaultdict(dict); order=[]
for p in sorted(glob.glob('*IQ1_S-*.gguf')):
    m,ts,h=header(open(p,'rb').read(8<<20))
    offs=sorted(ts.items(),key=lambda kv:kv[1][2])
    for i,(k,v) in enumerate(offs):
        mm=re.match(r'blk\.(\d+)\.ffn_(gate|up|down)_exps',k)
        if mm:
            nxt=offs[i+1][1][2] if i+1<len(offs) else None
            L[int(mm.group(1))][mm.group(2)]=(T.get(v[1],v[1]),p[-19:-14],v[2],(nxt-v[2]) if nxt else None)
tot=0
for l in sorted(L):
    d=L[l]; sz=sum((x[3] or 0) for x in d.values())/384
    tot+=sz
    print(l,' '.join(f"{k}:{d[k][0]}@{d[k][1]}({(d[k][3] or 0)/384/1e6:.2f}MB)" for k in ('gate','up','down')),f'triple={sz/1e6:.2f}MB')
print('avg triple MB',tot/40/1e6,'per token 2 experts MB',2*tot/1e6)
