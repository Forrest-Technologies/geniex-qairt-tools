import json
def chat(session,p,url,name,args):
    print(f"Local chat is ready at {url}/v1. /new clears history. /exit stops the server.")
    if args.experts!=6:print("Experimental routing can reduce quality. Use the Standard launcher to restore six experts.")
    messages=[]
    while True:
        try: q=input("\nYou > ").strip()
        except (EOFError,KeyboardInterrupt):return
        if not q:continue
        if q.lower() in ("/quit","/exit"):return
        if q.lower()=="/new":
            messages=[];continue
        if p.poll() is not None: raise RuntimeError("The local server exited")
        prompt=messages+[dict(role='user',content=q)]
        body=dict(model=name,messages=prompt,temperature=0,seed=42,max_tokens=args.tokens,
                  cache_prompt=True,stream=True,stream_options={'include_usage':True})
        print("DeepSeek > ",end="",flush=True)
        text="";timings={}
        try:
            with session.post(url+'/v1/chat/completions',json=body,stream=True,timeout=(10,900)) as resp:
                if not resp.ok:
                    print(resp.text[:700]);print("Try /new to clear the context.");continue
                for line in resp.iter_lines(chunk_size=1):
                    if not line.startswith(b'data: '):continue
                    if line[6:]==b'[DONE]':break
                    data=json.loads(line[6:])
                    if data.get('timings'):timings=data['timings']
                    for choice in data.get('choices',[]):
                        content=choice.get('delta',{}).get('content') or ''
                        text+=content;print(content,end='',flush=True)
            if text:messages=prompt+[dict(role='assistant',content=text)]
            print()
            if timings.get('predicted_per_second'):
                print(f"[{timings['predicted_n']} tokens, {timings['predicted_per_second']:.2f} tok/s]")
        except KeyboardInterrupt:return

