"""Round 5 benchmark harness. One server process per call, standard six prompts.

Usage: py -3.13-arm64 round5\bench.py --label x --backend round4/bin [--env K=V ...] [--arg=--flag ...]
Decode rate convention matches earlier rounds: (predicted_n-1)/predicted_ms pooled.
"""
import os,sys,subprocess,time,json,argparse,ctypes,socket
from ctypes import wintypes
from pathlib import Path
root=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'deps'))
import requests
os.chdir(root)
PROMPTS=[
 "In two sentences, explain how a microwave oven heats food.",
 "Write only a short Python function that returns a list of squares from 1 through n, inclusive.",
 "In two sentences, explain why an astronaut floats inside an orbiting space station.",
 "Write only a short Python function to compute the arithmetic mean of a list, returning None if empty.",
 "Write a clear paragraph of about eighty words explaining how sailboats can move against the wind.",
 "Write just a Python function that accepts a list of words and returns a dictionary grouping them by first letter, ignoring empty strings. Include an example.",
 "Explain in one paragraph why the ocean is salty but rivers are not.",
 "Write a short Python class for a stack with push, pop and peek methods.",
 "List three practical tips for someone learning to cook, one sentence each.",
 "Describe how a bill becomes a law in the United States in about one hundred words.",
 # 10..21: profile prompts. Used only to build the expert usage profile, never benchmarked.
 "Explain how vaccines train the immune system, in a short paragraph.",
 "Write a JavaScript function that debounces another function, with a brief comment.",
 "Give me a simple recipe for tomato soup with quantities.",
 "What were the main causes of the First World War? Answer in four sentences.",
 "Write a SQL query that returns the top five customers by total order value, and explain it.",
 "Tell a very short story about a lighthouse keeper and a storm.",
 "Explain the difference between TCP and UDP to a beginner.",
 "Write a C function that reverses a string in place.",
 "How do I negotiate a higher salary? Give practical advice in a short list.",
 "Summarize the plot of Romeo and Juliet in three sentences.",
 "Write a bash script that counts lines in every .txt file of a directory.",
 "Explain compound interest with a small numeric example.",
 # 22..33: cold-cache prompts for the load-rate test. Each is only cold the first time it runs after a reboot.
 "Describe how a refrigerator keeps food cold, in one paragraph.",
 "Write a Python function that checks whether a string is a palindrome, ignoring case and punctuation.",
 "What should I pack for a three day hiking trip? Give a short list.",
 "Explain what an API is using a restaurant analogy.",
 "Write a Go function that returns the nth Fibonacci number iteratively.",
 "Why did the Roman Empire fall? Answer in about one hundred words.",
 "Describe how a suspension bridge carries load, in one paragraph.",
 "Write a Rust function that counts the vowels in a string slice.",
 "Give me four tips for sleeping better, one sentence each.",
 "Explain what a database index is using a library analogy.",
 "Write a TypeScript function that removes duplicate values from an array while keeping order.",
 "Why do the seasons change? Answer in about one hundred words.",
]
class PMC(ctypes.Structure):
    _fields_=[('cb',wintypes.DWORD),('PageFaultCount',wintypes.DWORD),('PeakWorkingSetSize',ctypes.c_size_t),('WorkingSetSize',ctypes.c_size_t),
              ('QuotaPeakPagedPoolUsage',ctypes.c_size_t),('QuotaPagedPoolUsage',ctypes.c_size_t),('QuotaPeakNonPagedPoolUsage',ctypes.c_size_t),
              ('QuotaNonPagedPoolUsage',ctypes.c_size_t),('PagefileUsage',ctypes.c_size_t),('PeakPagefileUsage',ctypes.c_size_t)]
class IOC(ctypes.Structure):
    _fields_=[(n,ctypes.c_uint64) for n in ('ReadOps','WriteOps','OtherOps','ReadBytes','WriteBytes','OtherBytes')]
k32=ctypes.windll.kernel32
k32.OpenProcess.restype=wintypes.HANDLE
def counters(h):
    m=PMC();m.cb=ctypes.sizeof(PMC);k32.K32GetProcessMemoryInfo(wintypes.HANDLE(h),ctypes.byref(m),m.cb)
    io=IOC();k32.GetProcessIoCounters(wintypes.HANDLE(h),ctypes.byref(io))
    return dict(faults=m.PageFaultCount,ws_mb=m.WorkingSetSize>>20,commit_mb=m.PagefileUsage>>20,read_mb=io.ReadBytes>>20)
def avail_mb():
    buf=(ctypes.c_uint64*8)();buf[0]=64;k32.GlobalMemoryStatusEx(ctypes.byref(buf));return buf[2]>>20
ap=argparse.ArgumentParser()
ap.add_argument('--label',required=True)
ap.add_argument('--backend',default='round4/bin')
ap.add_argument('--env',action='append',default=[])
ap.add_argument('--arg',action='append',default=[])
ap.add_argument('--tokens',type=int,default=160)
ap.add_argument('--threads',type=int,default=12)
ap.add_argument('--mask',default='')
ap.add_argument('--experts',type=int,default=2)
ap.add_argument('--hot',type=int,default=8)
ap.add_argument('--margin',type=float,default=0.90)
ap.add_argument('--prompts',default='0,1,2,3,4,5')
ap.add_argument('--port',type=int,default=18419)
ap.add_argument('--repeat',type=int,default=1,help='run the prompt list this many times in the same process')
ap.add_argument('--prio',type=int,default=1)
ap.add_argument('--poll',type=int,default=0)
ap.add_argument('--trace',action='store_true')
ap.add_argument('--raw',action='store_true',help='no A16 env defaults')
ap.add_argument('--ub',type=int,default=16)
ap.add_argument('--no-pin-batch',action='store_true')
ap.add_argument('--draft',type=int,default=0,help='speculative decoding with the DSpark drafter, this many draft tokens per step')
ap.add_argument('--spec-type',default='draft-dspark')
a=ap.parse_args()
for key in list(os.environ):
    if key.startswith('A16_'):os.environ.pop(key)
if not a.raw:
    os.environ.update(A16_OVERLAP='1',A16_Q4='1',A16_DUAL='1',A16_SKIP_WARM_READ='1',A16_EXPERT_READ='3')
    if a.margin:os.environ['A16_CLOSE']=str(a.margin)
    if a.hot:os.environ['A16_HOT_RANK']=str(a.hot)
if a.trace:os.environ['A16_TRACE']='1'
for kv in a.env:
    k,v=kv.split('=',1);os.environ[k]=v
shards=sorted(root.glob('*IQ1_S-*.gguf'))
name='ds41-r5'
url=f'http://127.0.0.1:{a.port}'
cmd=[str(root/a.backend/'llama-server.exe'),'-m',str(shards[0]),'--ple',str(root/'Engram-Q2_K.gguf'),'--lora',str(root/'OpenUncensored-1214-r2.gguf'),
     '--alias',name,'--host','127.0.0.1','--port',str(a.port),'--offline','--no-agent','--load-mode','mmap','--lazy-mode','on','--repack','--no-warmup','--fit','off',
     '-t',str(a.threads),'-tb',str(a.threads),'-np','1','-b','64','-ub',str(a.ub),'-c','2048','--cache-ram','0','--threads-http','3','--jinja','--reasoning','off',
     '--poll',str(a.poll),'--verbosity','4','-ngl','0','--prio',str(a.prio)]
mask=a.mask or hex(((1<<a.threads)-1)<<(18-a.threads))
cmd+=['-C',mask,'--cpu-strict','1']
# Round 5: batch graphs (prompt, speculative verify) use their own thread pool. Unpinned, some of its
# threads land on the six slower cores and every barrier waits for them.
if not a.no_pin_batch:cmd+=['-Cb',mask,'--cpu-strict-batch','1','--prio-batch',str(a.prio),'--poll-batch',str(a.poll)]
if a.draft:
    cmd+=['--spec-type',a.spec_type,'-md',str(sorted(root.glob('*DSpark*.gguf'))[0]),'--spec-draft-n-max',str(a.draft),'--spec-draft-ngl','0',
          '-td',str(a.threads),'-Cd',mask,'--cpu-strict-draft','1','-Cbd',mask,'--cpu-strict-batch-draft','1']
if a.experts!=6:cmd+=['--override-kv',f'deepseek41.expert_used_count=int:{a.experts}']
cmd+=a.arg
with socket.socket() as s:
    s.settimeout(.5)
    if s.connect_ex(('127.0.0.1',a.port))==0:raise SystemExit('port in use')
out=root/'results';log=(out/f'{a.label}.log').open('wb')
t0=time.perf_counter();mem0=avail_mb()
p=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,creationflags=subprocess.CREATE_NO_WINDOW)
h=k32.OpenProcess(0x1000|0x0400,False,p.pid)
ses=requests.Session();ses.trust_env=False
rows=[]
try:
    while True:
        if p.poll() is not None:raise SystemExit(f'server exited {p.returncode}, see results/{a.label}.log')
        if time.perf_counter()-t0>300:raise SystemExit('load timeout')
        try:
            if ses.get(url+'/health',timeout=2).ok:break
        except requests.RequestException:pass
        time.sleep(.3)
    load=time.perf_counter()-t0
    print(f'{a.label} ready {load:.1f}s avail {mem0}->{avail_mb()} MB',counters(h),flush=True)
    idx=[int(x) for x in a.prompts.split(',')]
    for rep in range(a.repeat):
        for i in idx:
            c0=counters(h);ts=time.perf_counter()
            body=dict(model=name,messages=[dict(role='user',content=PROMPTS[i])],temperature=0,seed=42,max_tokens=a.tokens,cache_prompt=False,stream=False)
            r=ses.post(url+'/v1/chat/completions',json=body,timeout=(10,900));wall=time.perf_counter()-ts
            d=r.json();c1=counters(h)
            if 'timings' not in d:print('ERR',d);continue
            t=d['timings'];txt=d['choices'][0]['message']['content']
            row=dict(label=a.label,rep=rep,i=i,n=t['predicted_n'],ms=t['predicted_ms'],tps=t['predicted_per_second'],prompt_n=t['prompt_n'],prompt_ms=t['prompt_ms'],
                     wall=wall,finish=d['choices'][0]['finish_reason'],faults=c1['faults']-c0['faults'],read_mb=c1['read_mb']-c0['read_mb'],ws_mb=c1['ws_mb'],text=txt,
                     draft_n=t.get('draft_n'),draft_acc=t.get('draft_n_accepted'))
            rows.append(row)
            print(f"  r{rep} p{i} n={row['n']:3d} {row['tps']:6.2f} tok/s prompt {t['prompt_n']}tok/{t['prompt_ms']:.0f}ms faults/tok={row['faults']/max(1,row['n']+t['prompt_n']):.0f} read={row['read_mb']}MB ws={row['ws_mb']}MB {row['finish']} draft={row['draft_n']}/{row['draft_acc']}",flush=True)
finally:
    if p.poll() is None:p.terminate()
    try:p.wait(timeout=60)
    except Exception:p.kill()
    log.close()
(out/f'{a.label}.json').write_text(json.dumps(dict(cmd=cmd,env={k:v for k,v in os.environ.items() if k.startswith('A16_')},load_s=load,rows=rows),indent=1,ensure_ascii=False),encoding='utf8')
if rows:
    pooled=1000*sum(r['n']-1 for r in rows)/sum(r['ms'] for r in rows)
    for rep in range(a.repeat):
        rr=[r for r in rows if r['rep']==rep]
        if rr:print(f"  rep{rep} pooled {1000*sum(r['n']-1 for r in rr)/sum(r['ms'] for r in rr):.2f} tok/s")
    print(f"{a.label} POOLED {pooled:.2f} tok/s  peak {max(r['tps'] for r in rows):.2f}  tokens {sum(r['n'] for r in rows)}  wall {sum(r['wall'] for r in rows):.1f}s")
