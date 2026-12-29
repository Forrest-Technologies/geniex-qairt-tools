from pathlib import Path
p=Path('pair.cpp')
s=p.read_text().split('int main(')[0]+r'''
struct Job {
 Fc fc;
 HANDLE start=CreateEventW(nullptr,FALSE,FALSE,nullptr), done=CreateEventW(nullptr,FALSE,FALSE,nullptr);
 const float *src=nullptr;
 float *dst=nullptr;
 float rel=0;
 bool valid=false;
 unsigned calls=0;
 double total=0;
 bool setup(const char *name,int rows,const float *w) {
    if (!fc.init(name,5120,rows,w))return false;
    fprintf(stderr,"A16 ready %s rows=%d\n",name,rows);
    thread([this]{
      for(;;) {
       WaitForSingleObject(start,INFINITE);
       double t=now();
       for(size_t i=0;i<fc.x.size();i++)fc.x[i]=src[i];
       valid=fc.run();
       if(valid)for(size_t j=0;j<fc.y.size();j++){dst[j]=float(fc.y[j]); if(!isfinite(dst[j]))valid=false;}
       total+=now()-t;
       if (calls++==0){
        double err=0,ref=0;
        for(size_t j=0;j<fc.y.size();j+=17){
          float sum=0;for(size_t i=0;i<fc.x.size();i++)sum+=float(fc.w[j*fc.x.size()+i])*src[i];
          err+=pow(double(dst[j]-sum),2);ref+=pow(double(sum),2);
        }
        rel=float(sqrt(err/(ref+1e-15))); valid=valid && rel<0.04f;
        fprintf(stderr,"A16 %s relative L2 %g on sampled output rows\n",fc.backend,rel);
       }
       if(calls%16==0)fprintf(stderr,"A16 %s calls=%u mean=%.3f ms\n",fc.backend,calls,total/calls);
       SetEvent(done);
      }
    }).detach();
    return true;
 }
};
static Job *a,*b;
extern "C" __declspec(dllexport) int pair_init(int n,int m,const float *w){
 a=new Job;b=new Job;
 if(!a->setup("QnnHtp.dll",n,w)||!b->setup("QnnGpu.dll",m,w+5120*n))return 0;
 return n+m;
}
extern "C" __declspec(dllexport) void pair_start(const float *src,float *dst){
 a->src=b->src=src;a->dst=dst;b->dst=dst+a->fc.y.size();
 SetEvent(a->start);SetEvent(b->start);
}
extern "C" __declspec(dllexport) int pair_wait(){
 HANDLE h[2]={a->done,b->done};
 return WaitForMultipleObjects(2,h,TRUE,30000)==WAIT_OBJECT_0 && a->valid && b->valid;
}
'''
Path('hybrid.cpp').write_text(s)
Path('dll.cmd').write_text(Path('build.cmd').read_text().replace('-o pair.exe pair.cpp','-shared -o a16pair.dll hybrid.cpp'))
