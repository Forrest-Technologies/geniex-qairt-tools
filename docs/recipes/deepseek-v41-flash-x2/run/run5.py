"""Round 5 launcher: resident expert store. Details and measurements are in round5/README.md.

  py -3.13-arm64 round5\\run5.py --chat                 interactive chat, 3 experts per token (default)
  py -3.13-arm64 round5\\run5.py --chat --experts 2     fastest, lower quality
  py -3.13-arm64 round5\\run5.py --chat --experts 4     best quality of the three, slowest
  py -3.13-arm64 round5\\run5.py --serve                OpenAI-compatible server only, Ctrl+C stops it
  py -3.13-arm64 round5\\run5.py --test                 one question, prints timings

The earlier launchers (run.py, Chat-*.cmd) are untouched and still use their own runtimes.
"""
import os,sys,subprocess,time,json,argparse,ctypes,socket
from pathlib import Path
here=Path(__file__).resolve().parent
root=here.parent
sys.path.insert(0,str(root/'deps'));sys.path.insert(0,str(root));sys.path.insert(0,str(here))
import requests
os.chdir(root)
ap=argparse.ArgumentParser(description=__doc__,formatter_class=argparse.RawDescriptionHelpFormatter)
ap.add_argument('--chat',action='store_true')
ap.add_argument('--serve',action='store_true')
ap.add_argument('--test',action='store_true')
ap.add_argument('--experts',type=int,default=3,choices=[2,3,4],help='routed experts per token (the model natively uses 6)')
ap.add_argument('--store',type=int,default=24000,help='RAM for resident experts in MiB; the engine lowers it to what is free')
ap.add_argument('--reserve',type=int,default=5000,help='RAM in MiB the engine leaves free for everything else')
ap.add_argument('--static',action='store_true',help='never replace resident experts while running (a little faster, lower quality)')
ap.add_argument('--profile',default=str(here/'experts.profile'),help='expert usage profile that decides which experts are loaded at start')
ap.add_argument('--tokens',type=int,default=512)
ap.add_argument('--ctx',type=int,default=8192,help='context window in tokens; the state costs about 8 KB per token')
ap.add_argument('--port',type=int,default=18419)
ap.add_argument('--question',default='Why is the sky blue?')
args=ap.parse_args()
if args.chat+args.serve+args.test!=1:ap.error('Choose one of --chat, --serve or --test.')
if args.store<2048:ap.error('--store needs at least 2048 MiB.')
sys.stdout.reconfigure(encoding='utf-8',errors='replace')

shards=sorted(root.glob('*IQ1_S-*.gguf'))
table=root/'Engram-Q2_K.gguf'
lora=root/'OpenUncensored-1214-r2.gguf'
exe=here/'bin'/'llama-server.exe'
for need in [exe,table,lora,Path(args.profile)]:
    if not need.is_file():raise SystemExit(f'Missing {need}')
if len(shards)!=5:raise SystemExit('Expected the five IQ1_S model shards next to this folder.')

# MEMORYSTATUSEX: [2] is available physical memory.
buf=(ctypes.c_uint64*8)();buf[0]=64
if not ctypes.windll.kernel32.GlobalMemoryStatusEx(ctypes.byref(buf)):raise ctypes.WinError()
avail=buf[2]>>20
dense=4700  # private memory of the Q4 dense weights
expect=min(args.store,avail-dense-args.reserve)
if expect<4000:
    raise SystemExit(f'Only {avail} MiB of RAM is free. Round 5 needs about {dense+args.reserve+4000} MiB; close other programs or use Chat-Vector.cmd.')
print(f'{avail} MiB RAM free, expert store about {expect} MiB of the requested {args.store} MiB.',flush=True)
if expect<16000:print('The expert store is small. Speed stays the same, answers get worse; free more RAM for full quality.',flush=True)

for key in list(os.environ):
    if key.startswith('A16_'):os.environ.pop(key)
os.environ.update(A16_OVERLAP='1',A16_Q4='1',A16_DUAL='1',A16_SKIP_WARM_READ='1',A16_EXPERT_READ='0',
                  A16_HOT_RANK='32',A16_XSTORE=str(args.store),A16_XRESERVE=str(args.reserve),A16_XLOOK_D='0',
                  A16_XPROFILE=args.profile)
if args.static:os.environ['A16_XWANT']='0'

threads=12
mask=hex(((1<<threads)-1)<<(18-threads))  # the twelve prime cores
url=f'http://127.0.0.1:{args.port}'
name=f'ds41-1214-openuncensored-iq1s-round5-k{args.experts}'
cmd=[str(exe),'-m',str(shards[0]),'--ple',str(table),'--lora',str(lora),'--alias',name,
     '--host','127.0.0.1','--port',str(args.port),'--cors-origins',url,'--offline','--no-agent',
     '--load-mode','mmap','--lazy-mode','on','--repack','--no-warmup','--fit','off',
     '-t',str(threads),'-tb',str(threads),'-np','1','-b','1024','-ub','256','-c',str(args.ctx),  # prompt reading is about twice as fast at -ub 256 as at 16
     '--cache-ram','0','--threads-http','3','--jinja','--reasoning','off','--poll','0',
     '--verbosity','4','-ngl','0','--prio','1',
     '-C',mask,'--cpu-strict','1',
     # the batch pool handles prompts; unpinned, some of its threads land on the six slower cores
     '-Cb',mask,'--cpu-strict-batch','1','--prio-batch','1','--poll-batch','0',
     '--override-kv',f'deepseek41.expert_used_count=int:{args.experts}']
with socket.socket() as sock:
    sock.settimeout(.5)
    if sock.connect_ex(('127.0.0.1',args.port))==0:raise SystemExit(f'Port {args.port} is in use. Close the previous chat or select --port.')
if args.serve:
    print(f'Starting {name} at {url}/v1. Loading takes about 20 seconds. Use Ctrl+C to stop.',flush=True)
    raise SystemExit(subprocess.call(cmd))

outdir=root/'results';outdir.mkdir(exist_ok=True)
label='round5-chat' if args.chat else 'round5-test'
print('Packing dense weights and loading resident experts. This takes about 20 seconds.',flush=True)
session=requests.Session();session.trust_env=False
start=time.perf_counter()
log=(outdir/(label+'.log')).open('wb')
p=subprocess.Popen(cmd,stdout=log,stderr=subprocess.STDOUT,creationflags=subprocess.CREATE_NO_WINDOW)
try:
    while time.perf_counter()-start<300:
        if p.poll() is not None:raise SystemExit(f'The server exited with code {p.returncode}. See {log.name}')
        try:
            if session.get(url+'/health',timeout=2).ok:break
        except requests.RequestException:pass
        time.sleep(.4)
    else:raise SystemExit(f'Loading timed out. See {log.name}')
    print(f'{label} ready in {time.perf_counter()-start:.1f} s',flush=True)
    if args.chat:
        from chat import chat
        chat(session,p,url,name,args)
    else:
        # The first request also loads the resident experts, so it is not timed.
        for idx,question in enumerate(['Say hello in five words.',args.question]):
            body=dict(model=name,messages=[dict(role='user',content=question)],temperature=0,seed=42,
                      max_tokens=args.tokens if idx else 16,cache_prompt=False,stream=False)
            t0=time.perf_counter()
            data=session.post(url+'/v1/chat/completions',json=body,timeout=(10,900)).json()
            if 'timings' not in data:raise SystemExit(f'Request failed: {json.dumps(data)[:600]}')
            if idx:
                t=data['timings']
                print(data['choices'][0]['message']['content'])
                print(f"[{t['predicted_n']} tokens, {t['predicted_per_second']:.2f} tok/s, prompt {t['prompt_n']} tokens in {t['prompt_ms']:.0f} ms, wall {time.perf_counter()-t0:.1f} s]")
finally:
    if p.poll() is None:p.terminate()
    try:p.wait(timeout=120)
    except subprocess.TimeoutExpired:p.kill()
    log.close()
