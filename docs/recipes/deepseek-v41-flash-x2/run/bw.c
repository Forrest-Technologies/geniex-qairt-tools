// Memory bandwidth and Q4 kernel ceiling probe for the A16.
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <stdint.h>
#include <string.h>
#include <arm_neon.h>
typedef struct { const uint8_t *p; size_t n; int reps; int cpu; uint64_t sum; int mode; HANDLE go; } job;
static DWORD WINAPI run(LPVOID a){
    job *j=a;
    if(j->cpu>=0) SetThreadAffinityMask(GetCurrentThread(),1ull<<j->cpu);
    WaitForSingleObject(j->go,INFINITE);
    uint64_t total=0;
    for(int r=0;r<j->reps;r++){
        const uint8_t *p=j->p; size_t n=j->n;
        if(j->mode==0){ // pure read: 64 bytes per iteration
            uint64x2_t s0=vdupq_n_u64(0),s1=s0,s2=s0,s3=s0;
            for(size_t i=0;i+64<=n;i+=64){
                s0=vpadalq_u32(s0,vpaddlq_u16(vpaddlq_u8(vld1q_u8(p+i))));
                s1=vpadalq_u32(s1,vpaddlq_u16(vpaddlq_u8(vld1q_u8(p+i+16))));
                s2=vpadalq_u32(s2,vpaddlq_u16(vpaddlq_u8(vld1q_u8(p+i+32))));
                s3=vpadalq_u32(s3,vpaddlq_u16(vpaddlq_u8(vld1q_u8(p+i+48))));
            }
            total+=vaddvq_u64(vaddq_u64(vaddq_u64(s0,s1),vaddq_u64(s2,s3)));
        } else { // Q4 nibble dot against a fixed int8 activation vector of 5120 entries (L1 resident)
            static _Thread_local int8_t x[5120];
            if(!x[1]) for(int i=0;i<5120;i++) x[i]=(int8_t)(i*37%251-125);
            const uint8x16_t m=vdupq_n_u8(15); const int8x16_t off=vdupq_n_s8(8);
            int32x4_t a0=vdupq_n_s32(0),a1=a0,a2=a0,a3=a0;
            size_t col=0;
            for(size_t i=0;i+32<=n;i+=32){
                uint8x16_t b0=vld1q_u8(p+i), b1=vld1q_u8(p+i+16);
                int8x16_t l0=vsubq_s8(vreinterpretq_s8_u8(vandq_u8(b0,m)),off), h0=vsubq_s8(vreinterpretq_s8_u8(vshrq_n_u8(b0,4)),off);
                int8x16_t l1=vsubq_s8(vreinterpretq_s8_u8(vandq_u8(b1,m)),off), h1=vsubq_s8(vreinterpretq_s8_u8(vshrq_n_u8(b1,4)),off);
                a0=vdotq_s32(a0,l0,vld1q_s8(x+col));    a1=vdotq_s32(a1,h0,vld1q_s8(x+col+16));
                a2=vdotq_s32(a2,l1,vld1q_s8(x+col+32)); a3=vdotq_s32(a3,h1,vld1q_s8(x+col+48));
                col+=64; if(col>=5120) col=0;
            }
            total+=(uint32_t)vaddvq_s32(vaddq_s32(vaddq_s32(a0,a1),vaddq_s32(a2,a3)));
        }
    }
    j->sum=total; return 0;
}
int main(int argc,char**argv){
    size_t gb4=(size_t)(argc>1?atoi(argv[1]):1024)<<20; // total MiB
    uint8_t *buf=VirtualAlloc(NULL,gb4,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);
    if(!buf){printf("alloc failed %lu\n",GetLastError());return 1;}
    for(size_t i=0;i<gb4;i+=8){ *(uint64_t*)(buf+i)=i*0x9E3779B97F4A7C15ull; }
    LARGE_INTEGER f,a,b; QueryPerformanceFrequency(&f);
    int sets[][2]={{1,17},{6,12},{12,6},{18,0},{6,0}}; // {threads, first cpu}
    for(int mode=0;mode<2;mode++) for(int s=0;s<5;s++){
        int nt=sets[s][0]; job js[18]; HANDLE th[18]; HANDLE go=CreateEvent(NULL,TRUE,FALSE,NULL);
        size_t per=(gb4/nt)&~(size_t)4095; int reps=mode?4:6;
        for(int t=0;t<nt;t++){ js[t]=(job){buf+per*t,per,reps,sets[s][1]+t,0,mode,go}; th[t]=CreateThread(NULL,0,run,&js[t],0,NULL); }
        Sleep(50); QueryPerformanceCounter(&a); SetEvent(go);
        WaitForMultipleObjects(nt,th,TRUE,INFINITE); QueryPerformanceCounter(&b);
        double sec=(double)(b.QuadPart-a.QuadPart)/f.QuadPart, bytes=(double)per*nt*reps;
        printf("%s threads=%2d cpu0=%2d  %.1f GB/s%s\n",mode?"q4dot":"read ",nt,sets[s][1],bytes/sec/1e9,mode?"":"");
        if(mode) printf("      -> %.0f GMAC/s total, %.1f per thread\n",bytes*2/sec/1e9,bytes*2/sec/1e9/nt);
        for(int t=0;t<nt;t++) CloseHandle(th[t]); CloseHandle(go);
    }
    return 0;
}
