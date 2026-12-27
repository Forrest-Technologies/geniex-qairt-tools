#define NOMINMAX
#include <windows.h>
#include <QnnInterface.h>
#include <QnnOpDef.h>
#include <vector>
#include <cstdio>
#include <cstdlib>
#include <cmath>
#include <thread>
#include <chrono>
#include <string>
#include <algorithm>
using H=_Float16;
using namespace std;
using Clock=std::chrono::steady_clock;
double now(){return chrono::duration<double,milli>(Clock::now().time_since_epoch()).count();}
#define OK(e) do { auto rc=(e); if(rc) {fprintf(stderr,"%s %s error %u\n",backend,#e,unsigned(rc&65535));return false;}}while(0)
struct Fc {
 const char *backend;
 QNN_INTERFACE_VER_TYPE api{};
 Qnn_BackendHandle_t b=nullptr;
 Qnn_DeviceHandle_t d=nullptr;
 Qnn_ContextHandle_t c=nullptr;
 Qnn_GraphHandle_t g=nullptr;
 Qnn_Tensor_t input=QNN_TENSOR_INIT,wt=QNN_TENSOR_INIT,output=QNN_TENSOR_INIT;
 uint32_t xdim[2],ydim[2],wdim[2];
 vector<H>x,w,y;
 bool init(const char *which,int n,int m,const float *weights=nullptr){
  backend=which;
  HMODULE mod=LoadLibraryA(which); if(!mod){fprintf(stderr,"load %s failed %lu\n",which,GetLastError());return false;}
  auto providers=(decltype(&QnnInterface_getProviders))GetProcAddress(mod,"QnnInterface_getProviders");
  const QnnInterface_t **pp=nullptr;uint32_t num=0; if(!providers)return false;
  OK(providers(&pp,&num));if(!num)return false;
  api=pp[0]->QNN_INTERFACE_VER_NAME;
  OK(api.backendCreate(nullptr,nullptr,&b));
  if(api.deviceCreate){auto r=api.deviceCreate(nullptr,nullptr,&d); if(r) fprintf(stderr,"device create %u\n",unsigned(r&65535));}
  OK(api.contextCreate(b,d,nullptr,&c));
  OK(api.graphCreate(c,"out",nullptr,&g));
  x.resize(n); w.resize(n*m);y.resize(m);
  for(int i=0;i<n;i++) x[i]=(i%13-6)*0.125f;
  for(int j=0;j<m;j++) for(int i=0;i<n;i++) w[j*n+i]=weights?weights[j*n+i]:((i+j)%17-8)*0.00390625f;
  auto tensor=[](Qnn_Tensor_t &t,const char *name,Qnn_TensorType_t type,uint32_t *dims,int a,int b,void *ptr){
   dims[0]=a;dims[1]=b;t.v1.name=name;t.v1.type=type;t.v1.dataType=QNN_DATATYPE_FLOAT_16;
   t.v1.rank=2;t.v1.dimensions=dims;t.v1.memType=QNN_TENSORMEMTYPE_RAW;
   if(ptr)t.v1.clientBuf={ptr,(uint32_t)(a*b*2)};
  };
  tensor(input,"in",QNN_TENSOR_TYPE_APP_WRITE,xdim,1,n,nullptr);
  tensor(output,"y",QNN_TENSOR_TYPE_APP_READ,ydim,1,m,nullptr);
  tensor(wt,"w",QNN_TENSOR_TYPE_STATIC,wdim,m,n,w.data());
  OK(api.tensorCreateGraphTensor(g,&input)); OK(api.tensorCreateGraphTensor(g,&wt)); OK(api.tensorCreateGraphTensor(g,&output));
  Qnn_Tensor_t ins[]={input,wt};
  Qnn_OpConfig_t op=QNN_OPCONFIG_INIT;
  op.v1.name="proj";op.v1.packageName=QNN_OP_PACKAGE_NAME_QTI_AISW;op.v1.typeName=QNN_OP_FULLY_CONNECTED;
  op.v1.numOfInputs=2;op.v1.inputTensors=ins;op.v1.numOfOutputs=1;op.v1.outputTensors=&output;
  OK(api.graphAddNode(g,op));OK(api.graphFinalize(g,nullptr,nullptr));
  input.v1.clientBuf={x.data(),uint32_t(x.size()*2)};
  output.v1.clientBuf={y.data(),uint32_t(y.size()*2)};
  return run();
 }
 bool run(){OK(api.graphExecute(g,&input,1,&output,1,nullptr,nullptr));return true;}
 bool test(){
  double t=now();for(int k=0;k<30;k++)if(!run())return false;
  double us=(now()-t)*1000/30;
  double maxe=0;for(int j=0;j<(int)y.size();j++){float v=0;for(int i=0;i<(int)x.size();i++) v+=float(x[i])*float(w[j*x.size()+i]);if(!isfinite(float(y[j])))return false;maxe=max(maxe,fabs(double(v-float(y[j]))));}
  fprintf(stderr,"%s %u x %u %.1f us maxerr %g y[0]=%g\n",backend,xdim[1],ydim[1],us,maxe,double(y[0]));return maxe<.02;
 }
};

#include "cl4.h"
struct Job {
 PackedGPU *gpu=nullptr;
 Fc fc;
 HANDLE start=CreateEventW(nullptr,FALSE,FALSE,nullptr), done=CreateEventW(nullptr,FALSE,FALSE,nullptr);
 const float *src=nullptr;
 float *dst=nullptr;
 float rel=0;
 bool valid=false;
 unsigned calls=0;
 double total=0;
 bool setup(const char *name,int rows,const float *w, const unsigned char *raw=nullptr) {
    if (raw) {
       gpu=new PackedGPU;
       if(!gpu->init(rows,raw))return false;
       fc.backend=name;fc.x.resize(5120);fc.y.resize(rows);fc.w.assign(w,w+5120*rows);
       if(!gpu->run(fc.x.data(),fc.y.data()))return false;
    } else if (!fc.init(name,5120,rows,w))return false;
    fprintf(stderr,"A16 ready %s rows=%d\n",name,rows);
    thread([this]{
      for(;;) {
       WaitForSingleObject(start,INFINITE);
       double t=now();
       for(size_t i=0;i<fc.x.size();i++)fc.x[i]=src[i];
       valid=gpu?gpu->run(fc.x.data(),fc.y.data()):fc.run();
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
extern "C" __declspec(dllexport) int pair4_init(int n,int m,const float *w,const unsigned char *raw){
 a=new Job;b=new Job;
 if(!a->setup("QnnHtp.dll",n,w)||!b->setup("AdrenoQ4",m,w+5120*n,raw+2880*n))return 0;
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
