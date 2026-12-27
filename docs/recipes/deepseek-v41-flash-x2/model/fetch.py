import requests,sys,hashlib,shutil,time,threading,os,json,concurrent.futures as cf
from pathlib import Path
repo='ISTA-DASLab/DeepSeek-V4.1-Flash-1214-GSQ-RCO-GGUF'
rev='02631ea947c2548e52b520d72a8fe63d43804bf5'
def files():
    p=Path('manifest.json')
    if not p.exists():
        r=requests.get(f'https://huggingface.co/api/models/{repo}/revision/{rev}?blobs=true',timeout=30)
        r.raise_for_status()
        p.write_bytes(r.content)
    return json.loads(p.read_text(encoding='utf8'))['siblings']
def get(name,start,end,repo=repo,rev=rev):
    for i in range(9):
        try:
            r=requests.get(f'https://huggingface.co/{repo}/resolve/{rev}/{name}',headers={'Range':f'bytes={start}-{end-1}'},timeout=(12,50),stream=True)
            with r:
                if r.status_code!=206 or not r.headers.get('Content-Range','').startswith(f'bytes {start}-{end-1}/'): raise ValueError(r.status_code)
                b=r.content
                if len(b)!=end-start: raise ValueError(len(b))
                return b
        except Exception as e:
            print('retry',name,start,type(e).__name__,str(e)[:50],flush=True)
            time.sleep(min(60,2**i))
    raise RuntimeError(start)
def download():
    step=32*1024**2
    parts=[x for x in files() if 'IQ1_S-' in x['rfilename'] and x['rfilename'].endswith('.gguf')]
    assert len(parts)==5
    jobs=[]
    for item in parts:
        name=item['rfilename']
        p=Path(name)
        if Path(name+'.ok').exists() and p.exists(): continue
        p.touch(exist_ok=True)
        done=set(Path(name+'.done').read_text().splitlines()) if Path(name+'.done').exists() else set()
        for start in range(0,item['size'],step):
            if str(start) not in done: jobs.append((name,start,min(start+step,item['size'])))
    t=time.time()
    def worker(job):
        name,start,end=job
        if shutil.disk_usage('.').free<18*1024**3: raise RuntimeError('Low disk space')
        data=get(name,start,end)
        with open(name,'r+b') as f:
            f.seek(start);f.write(data)
        return job
    with cf.ThreadPoolExecutor(8) as pool:
        todo=[pool.submit(worker,j) for j in jobs]
        try:
            for n,f in enumerate(cf.as_completed(todo),1):
                name,s,e=f.result()
                with open(name+'.done','a') as out: print(s,file=out)
                if n%16==0 or n==len(todo): print(n,len(todo),round(n*step/1e6/(time.time()-t),1),'MB/s',time.ctime(),flush=True)
        finally:
            for f in todo:f.cancel()
    for item in parts:
        name=item['rfilename']
        with open(name,'rb') as f: digest=hashlib.file_digest(f,'sha256').hexdigest()
        print(name,digest,flush=True)
        if digest!=item['lfs']['sha256']: raise ValueError(name)
        Path(name+'.ok').write_text(digest)
if __name__=='__main__': download()
