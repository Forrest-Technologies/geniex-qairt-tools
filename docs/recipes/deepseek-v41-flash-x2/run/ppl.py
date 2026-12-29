"""Round 5 fidelity harness: perplexity of round5/ppl.txt under a given expert routing setup.

Usage: py -3.13-arm64 round5\\ppl.py --label x [--experts 2] [--hot 32] [--margin 0] [--env K=V ...]
Same engine flags as bench.py. Lower is better; compare against the exact top-2 reference run.
"""
import os,sys,subprocess,time,re,argparse,json
from pathlib import Path
root=Path(__file__).resolve().parents[1]
os.chdir(root)
ap=argparse.ArgumentParser()
ap.add_argument('--label',required=True)
ap.add_argument('--backend',default='x2/bin')
ap.add_argument('--env',action='append',default=[])
ap.add_argument('--arg',action='append',default=[])
ap.add_argument('--threads',type=int,default=12)
ap.add_argument('--experts',type=int,default=2)
ap.add_argument('--hot',type=int,default=0)
ap.add_argument('--margin',type=float,default=0)
ap.add_argument('--ctx',type=int,default=256)
ap.add_argument('--ub',type=int,default=1)
ap.add_argument('--file',default='round5/ppl.txt')
ap.add_argument('--no-lora',action='store_true')
a=ap.parse_args()
for key in list(os.environ):
    if key.startswith('A16_'):os.environ.pop(key)
os.environ.update(A16_OVERLAP='1',A16_Q4='1',A16_DUAL='1',A16_SKIP_WARM_READ='1',A16_EXPERT_READ='3')
if a.margin:os.environ['A16_CLOSE']=str(a.margin)
if a.hot:os.environ['A16_HOT_RANK']=str(a.hot)
for kv in a.env:
    k,v=kv.split('=',1);os.environ[k]=v
shards=sorted(root.glob('*IQ1_S-*.gguf'))
cmd=[str(root/a.backend/'llama-perplexity.exe'),'-m',str(shards[0]),'--ple',str(root/'Engram-Q2_K.gguf'),'--load-mode','mmap','--lazy-mode','on','--repack','--no-warmup','--fit','off',
     '-t',str(a.threads),'-tb',str(a.threads),'-b',str(a.ctx),'-ub',str(a.ub),'-c',str(a.ctx),'--poll','0','-ngl','0','--prio','1',
     '-C',hex(((1<<a.threads)-1)<<(18-a.threads)),'--cpu-strict','1','-f',str(root/a.file)]
if not a.no_lora:cmd+=['--lora',str(root/'OpenUncensored-1214-r2.gguf')]
if a.experts!=6:cmd+=['--override-kv',f'deepseek41.expert_used_count=int:{a.experts}']
cmd+=a.arg
t0=time.perf_counter()
r=subprocess.run(cmd,capture_output=True,text=True,encoding='utf8',errors='replace',creationflags=subprocess.CREATE_NO_WINDOW)
out=r.stdout+'\n'+r.stderr
(root/'results'/f'{a.label}.ppl.log').write_text(out,encoding='utf8')
m=re.search(r'Final estimate: PPL = ([\d.]+) \+/- ([\d.]+)',out)
x=[l for l in out.splitlines() if l.startswith('A16X tick') or 'warm start' in l or 'lock refused' in l]
print(f"{a.label}: exit {r.returncode} {time.perf_counter()-t0:.0f}s PPL {m.group(1)+' +/- '+m.group(2) if m else 'n/a'}")
for l in x[:2]+x[-1:]:print('  ',l)
if not m:print(out[-1500:])
