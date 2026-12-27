"""Download the published OpenUncensored edit (basis and bake report) that overlay.py turns into a rank-2 adapter.

Both files are pinned to one revision and checked against the hashes overlay.py expects.
"""
import hashlib
from pathlib import Path
import requests
repo='OpenUncensored/DeepSeek-V4.1-Flash-1214-Uncensored'
rev='2d1d634fd464e987ab41fbe4ce073468192d064b'
want={'edit.safetensors':('edit.safetensors','5878ee0fcd0e795c25272789bcbc1cf898f1eb9c04a4df4bfdb2e1e9146137f5'),
      'bake_report.json':('bake.json','92f38cc67a6d56b3149cf3304bea4cf3ca32bcb637b7764cef8f7be1f8b52812')}
for remote,(local,sha) in want.items():
    p=Path(local)
    if not p.exists():
        r=requests.get(f'https://huggingface.co/{repo}/resolve/{rev}/{remote}',timeout=(12,120))
        r.raise_for_status()
        p.write_bytes(r.content)
    digest=hashlib.sha256(p.read_bytes()).hexdigest()
    print(local,digest,'ok' if digest==sha else 'MISMATCH')
    if digest!=sha:raise SystemExit(1)
