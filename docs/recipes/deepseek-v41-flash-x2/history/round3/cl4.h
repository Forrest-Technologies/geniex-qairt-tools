using P=void*; using U=unsigned;using L=unsigned long long;
struct PackedGPU {
 HMODULE cl=LoadLibraryA("OpenCL.dll");
 #define FN(ret,name,...) using t##name=ret(*)(__VA_ARGS__); t##name name=cl?(t##name)GetProcAddress(cl,#name):nullptr;
 FN(int,clGetPlatformIDs,U,P*,U*)
 FN(int,clGetDeviceIDs,P,L,U,P*,U*)
 FN(int,clGetDeviceInfo,P,U,size_t,P,size_t*)
 FN(P,clCreateContext,P,U,P*,P,P,int*)
 FN(P,clCreateCommandQueue,P,P,L,int*)
 FN(P,clCreateProgramWithSource,P,U,const char**,const size_t*,int*)
 FN(int,clBuildProgram,P,U,P*,const char*,P,P)
 FN(int,clGetProgramBuildInfo,P,P,U,size_t,P,size_t*)
 FN(P,clCreateKernel,P,const char*,int*)
 FN(P,clCreateBuffer,P,L,size_t,P,int*)
 FN(int,clSetKernelArg,P,U,size_t,const void*)
 FN(int,clEnqueueWriteBuffer,P,P,U,size_t,size_t,const void*,U,P,P)
 FN(int,clEnqueueReadBuffer,P,P,U,size_t,size_t,void*,U,P,P)
 FN(int,clEnqueueNDRangeKernel,P,P,U,const size_t*,const size_t*,const size_t*,U,P,P)
 #undef FN
 P platform{},dev{},ctx{},queue{},program{},kernel{},weights{},input{},output{};
 const char *backend="OpenCL Q4_0";
 int m=0;size_t local=64;
 bool init(int rows,const unsigned char *raw){
  m=rows;if(!clGetPlatformIDs || !clGetDeviceIDs || !raw)return false;
  P list[16];U num=0;OK(clGetPlatformIDs(16,list,&num));
  for(U i=0;i<min(num,16u);i++){P d=nullptr;if(clGetDeviceIDs(list[i],4,1,&d,nullptr))continue;
   char name[256]={};if(clGetDeviceInfo(d,0x102B,sizeof(name),name,nullptr))continue;
   if(strstr(name,"Adreno")){dev=d;platform=list[i];fprintf(stderr,"A16 GPU %s\n",name);break;}}
  if(!dev)return false;
  int e=0;ctx=clCreateContext(nullptr,1,&dev,nullptr,nullptr,&e);OK(e);
  queue=clCreateCommandQueue(ctx,dev,0,&e);OK(e);
  const char *src=R"CLC(
#pragma OPENCL EXTENSION cl_khr_fp16 : enable
__kernel void q4(__global const uchar *weights,__global const half *x,__global half *out){
    int row=get_group_id(0), tid=get_local_id(0);
    float sum=0.0f;
    for (int b=tid; b<160; b+=64){
        __global const uchar *p=weights+2880*row+18*b;
        half scale=*(__global const half*)p;
        uchar16 packed=vload16(0,p+2);
        half16 lo=convert_half16(packed & (uchar16)(15))-(half16)(8.0h);
        half16 hi=convert_half16(packed >> (uchar16)(4))-(half16)(8.0h);
        half16 tmp=lo*vload16(0,x+32*b)+hi*vload16(0,x+32*b+16);
        half8 r=tmp.lo+tmp.hi; half4 v=r.lo+r.hi;
        sum+=(float)(v.x+v.y+v.z+v.w)*(float)scale;
    }
    __local float acc[64];acc[tid]=sum;
    for (int s=32; s>0; s/=2){barrier(CLK_LOCAL_MEM_FENCE); if(tid<s)acc[tid]+=acc[tid+s];}
    if(!tid)out[row]=convert_half(acc[0]);
}
)CLC";
  program=clCreateProgramWithSource(ctx,1,&src,nullptr,&e);OK(e);
  if(clBuildProgram(program,1,&dev,"-cl-fast-relaxed-math",nullptr,nullptr)){
    char err[4000]={};clGetProgramBuildInfo(program,dev,0x1183,sizeof(err),err,nullptr);fprintf(stderr,"CL error %s\n",err);return false;}
  kernel=clCreateKernel(program,"q4",&e);OK(e);
  weights=clCreateBuffer(ctx,4|32,2880*m,(void*)raw,&e);OK(e);
  input=clCreateBuffer(ctx,4,10240,nullptr,&e);OK(e);
  output=clCreateBuffer(ctx,2,m*2,nullptr,&e);OK(e);
  OK(clSetKernelArg(kernel,0,sizeof(P),&weights));OK(clSetKernelArg(kernel,1,sizeof(P),&input));OK(clSetKernelArg(kernel,2,sizeof(P),&output));
  return true;
 }
 bool run(const H *x,H *y){
  size_t global=m*local;
  OK(clEnqueueWriteBuffer(queue,input,0,0,10240,x,0,nullptr,nullptr));
  OK(clEnqueueNDRangeKernel(queue,kernel,1,nullptr,&global,&local,0,nullptr,nullptr));
  OK(clEnqueueReadBuffer(queue,output,1,0,m*2,y,0,nullptr,nullptr));return true;
 }
};
