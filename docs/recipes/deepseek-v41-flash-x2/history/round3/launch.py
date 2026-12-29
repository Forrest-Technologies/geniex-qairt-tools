from pathlib import Path
s=Path("round3/run-before.py").read_text()
s=s.replace("args=parser.parse_args()",'''parser.add_argument('--hybrid',action='store_true',help='Split the output projection across the CPU, Hexagon V81 NPU and Adreno GPU')
parser.add_argument('--compact',action='store_true',help='Only repack shared experts and the output projection to Q4')
args=parser.parse_args()
if args.hybrid or args.compact:args.accelerate=True''')
s=s.replace("for key in ('A16_OVERLAP',","for key in ('A16_PAIR','A16_DISK','A16_AB','A16_LITE','A16_N','A16_M','A16_OVERLAP',")
s=s.replace("    if args.chat:print('Preparing Q4 weights in memory. This may take 10-30 seconds.',flush=True)","    if args.chat:print('Preparing Q4 weights. This may take 10-30 seconds.',flush=True)")
s=s.replace("exe=root/backend/",r'''if args.hybrid or args.compact:
    import shutil,ctypes,tempfile
    backend='round3/bin'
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
exe=root/backend/''')
s=s.replace("cmd=[str(exe)","if args.hybrid:name+='-hybrid'\nif args.compact:name+='-compact'\ncmd=[str(exe)")
s=s.replace('p.wait(timeout=20)','p.wait(timeout=120)').replace("raise RuntimeError(f'server exited {p.returncode}')","raise RuntimeError(f'server exited {p.returncode}. See {log.name}')")
Path("run.py").write_text(s)
Path('Chat-Hybrid.cmd').write_text(Path('Chat-Turbo.cmd').read_text().replace('--accelerate','--hybrid --compact'))
