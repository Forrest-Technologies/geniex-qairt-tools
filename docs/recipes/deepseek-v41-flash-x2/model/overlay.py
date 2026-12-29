from pathlib import Path
import numpy as np
import ctypes as c,struct,json,hashlib,sys
from layout import header
# any ARM64 ggml-base.dll works: the engine built by engine\build.cmd, or a llama.cpp release
dll=next((p for p in [Path('x2/bin/ggml-base.dll'),Path('round5/bin/ggml-base.dll'),Path('llama-b13723-bin-win-cpu-arm64/ggml-base.dll')] if p.exists()),None)
if dll is None:raise SystemExit('ggml-base.dll not found: build the engine first (engine\\build.cmd)')
g=c.CDLL(str(dll.resolve()))
unpack=g.dequantize_row_q5_K
unpack.argtypes=[c.c_void_p,c.c_void_p,c.c_int64]
unpack.restype=None
def string(s):
    b=s.encode();return struct.pack('<Q',len(b))+b
def write_adapter(ts,path):
    attrs={'general.architecture':'deepseek41','general.type':'adapter','adapter.type':'lora','general.name':'OpenUncensored 1214 A16 rank 2'}
    hdr=struct.pack('<4sIQQ',b'GGUF',3,len(ts),len(attrs)+1)
    for k,v in attrs.items():hdr+=string(k)+struct.pack('<I',8)+string(v)
    hdr+=string('adapter.lora.alpha')+struct.pack('<If',6,2.)
    data=bytearray()
    for k,v in ts.items():
        hdr+=string(k)+struct.pack('<IQQIQ',2,v.shape[1],v.shape[0],0,len(data))
        data+=v.astype('<f4').tobytes()
        assert len(data)%32==0
    Path(path).write_bytes(hdr+bytes(-len(hdr)%32)+data)
def main(probe=False):
    weights={}
    for h in Path('.').glob('*IQ1_S-*.gguf.header'):
        p=h.with_suffix('')
        if not probe:assert Path(str(p)+'.ok').exists()
        _,ts,off=header(h.read_bytes())
        for k,(dims,typ,start,_) in ts.items():weights[k]=(p,dims,typ,start+off)
    assert len(weights)==1042
    raw=Path('edit.safetensors').read_bytes()
    assert hashlib.sha256(raw).hexdigest()=='5878ee0fcd0e795c25272789bcbc1cf898f1eb9c04a4df4bfdb2e1e9146137f5'
    n=int.from_bytes(raw[:8],'little');meta=json.loads(raw[8:8+n])
    report=Path('bake.json').read_bytes()
    assert hashlib.sha256(report).hexdigest()=='92f38cc67a6d56b3149cf3304beA4cf3ca32bcb637b7764cef8f7be1f8b52812'.lower()
    tensors={}
    for edit in json.loads(report):
        assert not edit['np']
        _,layer,kind,*_=edit['tensor'].split('.')
        key='blk.'+layer+'.'+{'attn':'attn_output_b','ffn':'ffn_down_shexp'}[kind]+'.weight'
        p,(cols,rows),typ,off=weights[key]
        assert typ==13 and rows==5120
        info=meta['basis.layer'+layer]
        B=np.frombuffer(raw,'<f4',count=rows*2,offset=8+n+info['data_offsets'][0]).reshape(rows,2).astype('f8')
        with p.open('rb') as f:
            f.seek(off); packed=f.read(rows*cols*176//256)
        assert len(packed)==rows*cols*176//256
        w=np.empty((rows,cols),'f4')
        unpack(packed,w.ctypes.data,w.size)
        proj=np.einsum('ir,ij->rj',B,w,dtype='f8')
        a=proj.astype('f4');b=(-edit['s']*B).astype('f4')
        assert np.isfinite(a).all() and np.linalg.norm(a)>0
        residual=proj+(B.T@b)@a
        ratio=np.linalg.norm(residual)/np.linalg.norm(proj)
        print(key,round(ratio,5),'published',edit['proj_ratio'],flush=True)
        tensors[key+'.lora_a']=a
        tensors[key+'.lora_b']=b
        if probe:break
    assert len(tensors)==(2 if probe else 124)
    write_adapter(tensors,'probe.gguf' if probe else 'OpenUncensored-1214-r2.gguf')
if __name__=='__main__': main('probe' in sys.argv)
