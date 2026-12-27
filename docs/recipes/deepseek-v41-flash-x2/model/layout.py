import struct,io
def header(data):
    f=io.BytesIO(data)
    def read(fmt):
        fmt='<'+fmt
        return struct.unpack(fmt,f.read(struct.calcsize(fmt)))[0]
    def string(): return f.read(read('Q')).decode()
    def val(k):
        if k==8:return string()
        if k==9:
            t,n=read('I'),read('Q')
            for _ in range(n): val(t)
            return n
        return read('BHxx'[:0]+['B','b','H','h','I','i','f','?','','','Q','q','d'][k])
    assert f.read(4)==b'GGUF' and read('I')==3
    count,m=read('Q'),read('Q')
    meta={}
    for _ in range(m):
        name=string();meta[name]=val(read('I'))
    ts={}
    for _ in range(count):
        name=string(); dims=[read('Q') for i in range(read('I'))]; pos=f.tell()
        ts[name]=(dims,read('I'),read('Q'),pos)
    return meta,ts,(f.tell()+31)//32*32
if __name__=='__main__':
    from fetch import *
    for item in files():
        n=item['rfilename']
        if not ('IQ1_S-' in n or 'Engram' in n) or not n.endswith('gguf'):continue
        p=Path(n+'.header')
        if not p.exists():p.write_bytes(open(n,'rb').read() if '00001-' in n else get(n,0,128*1024))
        m,ts,h=header(p.read_bytes())
        print(n,h,len(ts),{k:v for k,v in m.items() if 'split' in k or k=='general.architecture'},list(ts.items())[:3])
        print(set((k.split('.')[2],v[1]) for k,v in ts.items() if 'attn_output_b' in k or 'down_shexp' in k))
