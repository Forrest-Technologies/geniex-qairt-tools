from pathlib import Path
s=Path('round2/repack2.cpp').read_text()
i=s.index('#include <cmath>')
s=s[:i]+r'''
#ifndef NOMINMAX
#define NOMINMAX
#endif
#include <windows.h>
#include <vector>
static const ggml_tensor *pair_weight=nullptr;
static int pair_count=0;
static void (*pair_start)(const float *,float *);
static int (*pair_wait)();
static void a16_setup(ggml_tensor *w,const void *data) {
 const char *dll=getenv("A16_PAIR");
 if(!dll || w->type!=GGML_TYPE_Q4_0 || strcmp(w->name,"output.weight") || w->ne[0]!=5120 || w->ne[1]!=129280)return;
 int n=getenv("A16_N")?atoi(getenv("A16_N")):4096;
 int m=getenv("A16_M")?atoi(getenv("A16_M")):2048;
 GGML_ASSERT(n>=128 && m>=128 && n<=8192 && m<=8192 && n%128==0 && m%128==0);
 HMODULE mod=LoadLibraryA(dll); GGML_ASSERT(mod);
 auto init=(int(*)(int,int,const float *))GetProcAddress(mod,"pair_init");
 pair_start=(void(*)(const float *,float *))GetProcAddress(mod,"pair_start");
 pair_wait=(int(*)())GetProcAddress(mod,"pair_wait");
 GGML_ASSERT(init && pair_start && pair_wait);
 std::vector<float> rows((n+m)*5120);
 ggml_get_type_traits(w->type)->to_float((const char *)data+w->nb[1]*(w->ne[1]-n-m),rows.data(),rows.size());
 pair_count=init(n,m,rows.data());
 GGML_ASSERT(pair_count==n+m);
 pair_weight=w;
}
static ggml_backend_buffer_t a16_filebuffer(size_t size) {
 char path[MAX_PATH]={}; char dir[MAX_PATH]={};
 if (!GetTempPathA(MAX_PATH,dir) || !GetTempFileNameA(dir,"d41",0,path))return nullptr;
 HANDLE h=CreateFileA(path,GENERIC_READ|GENERIC_WRITE,0,nullptr,OPEN_EXISTING,FILE_FLAG_DELETE_ON_CLOSE,nullptr);
 if(h==INVALID_HANDLE_VALUE)return nullptr;
 HANDLE map=CreateFileMappingW(h,nullptr,PAGE_READWRITE,DWORD(size>>32),DWORD(size),nullptr);
 CloseHandle(h);
 if(!map)return nullptr;
 void *ptr=MapViewOfFile(map,FILE_MAP_ALL_ACCESS,0,0,size);
 CloseHandle(map);if(!ptr)return nullptr;
 fprintf(stderr,"A16 temporary file mapping %zu MiB, %s\n",size>>20,path);
 auto b=ggml_backend_cpu_buffer_from_ptr(ptr,size);
 b->iface.free_buffer=[](ggml_backend_buffer_t x){UnmapViewOfFile(x->context);};
 return b;
}
'''+s[i:]
s=s.replace('ggml_backend_buffer_t buffer = ggml_backend_buft_alloc_buffer(ggml_backend_cpu_buffer_type(), size);','ggml_backend_buffer_t buffer = getenv("A16_DISK") && size>=(1<<26) ? a16_filebuffer(size) : ggml_backend_buft_alloc_buffer(ggml_backend_cpu_buffer_type(), size);')
s=s.replace('    auto OK            = tensor_traits->repack(tensor, data, size);','    a16_setup(tensor,data);\n    auto OK            = tensor_traits->repack(tensor, data, size);')
s=s.replace('const int64_t nr0 = ggml_nrows(op->src[0]);','''const bool split=src0==pair_weight && ne11==1 && ne12==1 && ne13==1;
        if(split && ith==0)pair_start((const float*)src1->data,(float*)dst->data+ne01-pair_count);
        const int64_t nr0 = ggml_nrows(op->src[0])-(split?pair_count:0);''')
i=s.index('const bool split=src0==pair_weight')
j=s.index('\n    }\n',s.index('forward_mul_mat_one_chunk(params, dst,',i))
s=s[:j]+'''\n        if(split && ith==0) GGML_ASSERT(pair_wait());'''+s[j:]
assert 'a16_setup(tensor' in s and 'a16_filebuffer(size)' in s
Path("src/ggml/src/ggml-cpu/repack.cpp").write_text(s)
