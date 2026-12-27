import os,subprocess,sys,time,json,argparse
sys.path.insert(0,str(__import__("pathlib").Path(__file__).resolve().parents[1]/"deps"))
import requests
from pathlib import Path
root=Path(__file__).resolve().parents[1]
os.chdir(root)
parser=argparse.ArgumentParser()
parser.add_argument('--mode',type=int,default=3,choices=range(5))
parser.add_argument('--threads',type=int,default=12)
parser.add_argument('--ctx',type=int,default=2048)
parser.add_argument('--port',type=int,default=18419)
parser.add_argument('--experts',type=int,default=6,choices=[1,2,3,4,5,6])
parser.add_argument('--tokens',type=int,default=24)
parser.add_argument('--chat',action='store_true')
parser.add_argument('--test',action='store_true')
parser.add_argument('--hot',type=int,default=0)
parser.add_argument('--dspark',action='store_true')
parser.add_argument('--vulkan',action='store_true')
parser.add_argument('--device',default='Vulkan0')
parser.add_argument('--label',default='trial')
parser.add_argument('--question',default='Why is the sky blue?')
parser.add_argument('--second',default='')
parser.add_argument('--accelerate',action='store_true',help='Repack dense weights to Q4 in memory and prefetch experts asynchronously')
parser.add_argument('--margin',type=float,default=None,help='Optional minimum relative router score for a warm first expert')
parser.add_argument('--hybrid',action='store_true',help='Split the output projection across the CPU, Hexagon V81 NPU and Adreno GPU')
parser.add_argument('--compact',action='store_true',help='Only repack shared experts and the output projection to Q4')
parser.add_argument('--vector',action='store_true',help='Use the Snapdragon X2 paired attention and vectorized IQ1_S build')
args=parser.parse_args()
if args.hybrid or args.compact or args.vector:args.accelerate=True
if args.accelerate and (args.dspark or args.vulkan or args.mode!=3 or args.experts not in (2,6)):
    parser.error('Accelerated mode requires CPU mode 3 and two or six experts.')
if args.hot and (args.experts!=2 or not 3<=args.hot<=64):
    parser.error('Use --hot with two experts and a rank between 3 and 64.')
if args.margin is not None and not (args.accelerate and args.hot==8 and 0.85<=args.margin<=1):
    parser.error('Score threshold requires --accelerate --experts 2 --hot 8 and a value from 0.85 to 1.')
for key in ('A16_DUAL','A16_CHECK','A16_PAIR','A16_DISK','A16_AB','A16_LITE','A16_N','A16_M','A16_OVERLAP','A16_Q4','A16_CLOSE','A16_TRACE','A16_GROUPS','A16_NORMALIZE_ONE'):
    os.environ.pop(key,None)
if args.accelerate:
    os.environ.update(A16_OVERLAP='1',A16_Q4='1')
    if args.margin is not None:os.environ['A16_CLOSE']=str(args.margin)
    if args.chat:print('Preparing Q4 weights. This may take 10-30 seconds.',flush=True)
sys.stdout.reconfigure(encoding='utf-8',errors='replace')
shards=sorted(root.glob('*IQ1_S-*.gguf'))
table=root/'Engram-Q2_K.gguf'
lora=root/'OpenUncensored-1214-r2.gguf'
assert len(shards)==5 and all(Path(str(p)+'.ok').exists() for p in shards)
assert table.stat().st_size==64513919616 and table.with_suffix('.sha256').exists() and lora.is_file()
backend='llama-b13723-bin-win-vulkan-arm64' if args.vulkan else ('prefetch-bin' if args.mode!=4 and not args.hot and args.experts!=1 else 'round2/original')
if args.accelerate:backend='round2/turbo'
if args.hybrid or args.compact or args.vector:
    import shutil,ctypes,tempfile
    backend='round4/bin' if args.vector else 'round3/bin'
    # MEMORYSTATUSEX. ullAvailPageFile is available commitment for this process.
    buf=(ctypes.c_uint64*8)()
    buf[0]=64
    if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(buf)):raise ctypes.WinError()
    available=buf[4]/2**20
    needed=1115 if args.compact else 3456
    if available < 2200:raise SystemExit('Memory is tight. Retry after other workloads finish.')
    if available < needed+2600:
        if shutil.disk_usage(tempfile.gettempdir()).free < (needed+2048)*2**20:
            raise SystemExit('Insufficient space for temporary packed weights. Try --compact or wait for more available memory.')
        os.environ['A16_DISK']='1'
        print('Using a temporary packed-weight file. Windows removes it after shutdown.',flush=True)
    if args.vector:os.environ['A16_DUAL']='1'
    if args.compact:os.environ['A16_LITE']='1'
    if args.hybrid:
        sdk=Path(r'C:\Qualcomm\AIStack\QAIRT\2.42.0.251225')
        lib=sdk/'lib/aarch64-windows-msvc'
        skel=sdk/'lib/hexagon-v81/unsigned'
        pair=root/backend/'a16pair4.dll'
        for path in [pair,lib/'QnnHtp.dll',lib/'QnnHtpV81Stub.dll',skel/'libQnnHtpV81Skel.so']:
            if not path.is_file():raise SystemExit(f'Missing {path}. Use Chat-Turbo.cmd for CPU mode.')
        os.environ.update(A16_PAIR=str(pair),A16_N='1024',A16_M='12288',ADSP_LIBRARY_PATH=str(skel),
                          PATH=os.pathsep.join([str(lib),str(skel),os.environ['PATH']]))
        print('Experimental output split on Hexagon V81, Adreno X2-90 and CPU.',flush=True)
exe=root/backend/'llama-server.exe'
port=args.port
url=f'http://127.0.0.1:{port}'
name='ds41-1214-openuncensored-iq1s'+('-turbo' if args.accelerate and args.experts==2 else '-q4dense' if args.accelerate else '')
if args.vector:name+='-vector'
if args.hybrid:name+='-hybrid'
if args.compact:name+='-compact'
cmd=[str(exe),'-m',str(shards[0]),'--ple',str(table),'--lora',str(lora),'--alias',name,
     '--host','127.0.0.1','--port',str(port),'--cors-origins',url,'--offline','--no-agent',
     '--load-mode','mmap','--lazy-mode','on',('--repack' if args.accelerate else '--no-repack'),'--no-warmup','--fit','off',
     '-t',str(args.threads),'-tb',str(10 if args.mode==4 else args.threads),'-np','1','-b','64','-ub','16','-c',str(args.ctx),
     '--cache-ram','0','--threads-http','3','--jinja','--reasoning','off','--poll','0',
     '--verbosity','4','-ngl','99' if args.vulkan else '0']
if os.getenv("BOOST"):cmd+=["--prio","1"]
if args.dspark:cmd+=['--spec-type','draft-dspark','-md',str(next(root.glob('*-DSpark-MRE-IQ2_XXS.gguf'))),'--spec-draft-n-max','4','--spec-draft-ngl','0']
if args.vulkan:cmd+=['--cpu-moe','--device',args.device]
if args.threads<=12:cmd+=['-C',hex(((1<<args.threads)-1)<<(18-args.threads)),'--cpu-strict','1']
if args.experts!=6:cmd+=['--override-kv',f'deepseek41.expert_used_count=int:{args.experts}']
os.environ.update(A16_SKIP_WARM_READ='1',A16_EXPERT_READ=str(args.mode))
if args.experts==1:os.environ['A16_NORMALIZE_ONE']='1'
if args.hot:
    assert args.experts==2 and 3<=args.hot<=64
    os.environ['A16_HOT_RANK']=str(args.hot)
else:os.environ.pop('A16_HOT_RANK',None)
if not args.test and not args.chat:
    print(f'Starting {name} at {url}/v1. Use Ctrl+C to stop.',flush=True)
    raise SystemExit(subprocess.call(cmd))
outdir=root/'results';outdir.mkdir(exist_ok=True)
label='local-chat' if args.chat else args.label
session=requests.Session();session.trust_env=False
start=time.perf_counter()
import socket
with socket.socket() as sock:
    sock.settimeout(.5)
    if sock.connect_ex(('127.0.0.1',port))==0: raise SystemExit(f'Port {port} is in use. Close the previous chat or select --port.')
log=(outdir/(label+'.log')).open('wb')
p=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,creationflags=subprocess.CREATE_NO_WINDOW)
try:
    while time.perf_counter()-start<180:
        if p.poll() is not None:raise RuntimeError(f'server exited {p.returncode}. See {log.name}')
        try:
            if session.get(url+'/health',timeout=2).ok:break
        except requests.RequestException:pass
        time.sleep(.4)
    else:raise TimeoutError('load timed out')
    load=time.perf_counter()-start
    print(label,'ready',round(load,2),flush=True)
    if args.chat:
        from chat import chat
        chat(session,p,url,name,args)
        raise SystemExit(0)
    for idx,question in enumerate([json.loads((outdir/f"{f}-{j}.json").read_text(encoding="utf8"))["prompt"] for f in os.getenv("SETS","turboAB1,turboAB0,long12").split(",") for j in (0,1)]):
        if not question:continue
        start=time.perf_counter()
        body=dict(model=name,messages=[dict(role='user',content=question)],temperature=0,seed=42,
                  max_tokens=args.tokens,cache_prompt=False,stream=False)
        response=session.post(url+'/v1/chat/completions',json=body,timeout=(10,600))
        elapsed=time.perf_counter()-start
        data=response.json()
        record=dict(label=label,load_s=load,wall_s=elapsed,prompt=question,options=vars(args),response=data)
        (outdir/f'{label}-{idx}.json').write_text(json.dumps(record,indent=2,ensure_ascii=False),encoding='utf8')
        print(label,idx,round(elapsed,2),data.get('timings'),data.get('choices',data.get('error')),flush=True)
        response.raise_for_status()
finally:
    if p.poll() is None:p.terminate()
    p.wait(timeout=120);log.close()
