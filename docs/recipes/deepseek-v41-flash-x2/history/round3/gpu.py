from pathlib import Path
s=Path('hybrid.cpp').read_text().replace('struct Job {','#include "cl4.h"\nstruct Job {\n PackedGPU *gpu=nullptr;')
s=s.replace('const float *w) {\n    if (!fc.init', '''const float *w, const unsigned char *raw=nullptr) {
    if (raw) {
       gpu=new PackedGPU;
       if(!gpu->init(rows,raw))return false;
       fc.backend=name;fc.x.resize(5120);fc.y.resize(rows);fc.w.assign(w,w+5120*rows);
       if(!gpu->run(fc.x.data(),fc.y.data()))return false;
    } else if (!fc.init''')
s=s.replace('valid=fc.run();','valid=gpu?gpu->run(fc.x.data(),fc.y.data()):fc.run();')
s=s.replace('pair_init(int n,int m,const float *w)','pair4_init(int n,int m,const float *w,const unsigned char *raw)')
s=s.replace('b->setup("QnnGpu.dll",m,w+5120*n)','b->setup("AdrenoQ4",m,w+5120*n,raw+2880*n)')
Path('hybrid4.cpp').write_text(s)
Path('dll4.cmd').write_text(Path('dll.cmd').read_text().replace('a16pair.dll hybrid.cpp','a16pair4.dll hybrid4.cpp'))
p=Path('../src/ggml/src/ggml-cpu/repack.cpp')
s=p.read_text().replace('GGML_ASSERT(init && pair_start && pair_wait);','''auto init4=(int(*)(int,int,const float *,const unsigned char *))GetProcAddress(mod,"pair4_init");
 GGML_ASSERT((init||init4) && pair_start && pair_wait);''').replace('pair_count=init(n,m,rows.data());','pair_count=init4?init4(n,m,rows.data(),(const unsigned char*)data+w->nb[1]*(w->ne[1]-n-m)):init(n,m,rows.data());')
s=s.replace(r'SPLIT %d\\n',r'SPLIT %d\n')
p.write_text(s)
