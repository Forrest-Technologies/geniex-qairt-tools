from pathlib import Path
p=Path('run.py')
s=p.read_text().replace('import os,subprocess,sys,time,json,argparse,requests','''import os,subprocess,sys,time,json,argparse
sys.path.insert(0,str(__import__("pathlib").Path(__file__).resolve().parent/"deps"))
import requests''')
s=s.replace("parser.add_argument('--test'", "parser.add_argument('--chat',action='store_true')\nparser.add_argument('--test'").replace("if not args.test:","if not args.test and not args.chat:").replace("label=args.label","label='local-chat' if args.chat else args.label").replace("    for idx,question", """    if args.chat:
        from chat import chat
        chat(session,p,url,name,args)
        raise SystemExit(0)
    for idx,question""")
s=s.replace("    while time.perf_counter()-start<180:","    while time.perf_counter()-start<180:")
s=s.replace("p=subprocess.Popen", """import socket
with socket.socket() as sock:
    sock.settimeout(.5)
    if sock.connect_ex(('127.0.0.1',port))==0: raise SystemExit(f'Port {port} is in use. Close the previous chat or select --port.')
p=subprocess.Popen""")
p.write_text(s)
for label,opts in [('Fast','--experts 2 --hot 8'),('Standard','--experts 6'),('Two-Expert','--experts 2')]:
 Path('Chat-'+label+'.cmd').write_text('@echo off\nsetlocal\ncd /d "%~dp0"\npy -3.13-arm64 run.py --chat --tokens 512 --mode 3 '+opts+'\nif errorlevel 1 pause\n')
