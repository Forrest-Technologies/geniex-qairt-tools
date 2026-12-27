from fetch import *
from layout import header
import struct
def q2download():
    repo2='Xylolabs/DeepSeek-V4.1-Flash-1214-Uncensored-GGUF'
    rev2='62bca59ceb7c2c7b7aaad8a64036fe53a867b076'
    name='engram/DeepSeek-V4.1-Flash-1214-engram-Q2_K.gguf_file'
    size=64513919616
    sha='0d2bf604eadcc4de52b4a740605fc7de0ad83f3db87165dbb3af94c19405e21a'
    final=Path('Engram-Q2_K.gguf')
    if final.exists():return
    dest=final.with_suffix('.partial')
    done=final.with_suffix('.done')
    step=32*1024**2
    complete=set(done.read_text().splitlines()) if dest.exists() and done.exists() else set()
    dest.touch(exist_ok=True)
    work=[i for i in range(0,size,step) if str(i) not in complete]
    t=time.time()
    def worker(start):
        if shutil.disk_usage('.').free<18*1024**3: raise RuntimeError('Low disk space')
        buf=get(name,start,min(size,start+step),repo2,rev2)
        with dest.open('r+b') as f:
            f.seek(start);f.write(buf)
        return start
    with cf.ThreadPoolExecutor(8) as pool:
        tasks=[pool.submit(worker,i) for i in work]
        try:
            for n,task in enumerate(cf.as_completed(tasks),1):
                i=task.result()
                with done.open('a') as f:print(i,file=f)
                if n%32==0 or n==len(work):print(n,len(work),round(n*step/1e6/(time.time()-t),1),'MB/s',time.ctime(),flush=True)
        finally:
            for task in tasks:task.cancel()
    with dest.open('rb') as f: digest=hashlib.file_digest(f,'sha256').hexdigest()
    print('verified source' if digest==sha else 'mismatch',digest,flush=True)
    assert digest==sha
    with dest.open('r+b') as f:
        data=bytearray(f.read(192))
        meta,ts,H=header(data)
        assert meta=={'split.no':9,'split.count':10,'split.tensors.count':1043}
        for key,value in [(b'split.no',5),(b'split.count',6)]:
            pos=data.index(key)+len(key)+4
            struct.pack_into('<H',data,pos,value)
        assert header(data)[0]=={'split.no':5,'split.count':6,'split.tensors.count':1043}
        f.seek(0);f.write(data)
    dest.rename(final)
    with final.open('rb') as f: final.with_suffix('.sha256').write_text(hashlib.file_digest(f,'sha256').hexdigest())
if __name__=='__main__':q2download()
