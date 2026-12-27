from pathlib import Path
s=Path("round4/quants.c").read_text()
a=s.index('void ggml_vec_dot_iq1_s_q8_K(')
b=s.index('\n}',a)+2
old=s[a:b]
i=old.index('    ggml_int8x16x4_t q1b;')
j=old.index('    *s = sumf;',i)
new=old[:i]+'''    float sumf = 0;
    for (int i=0; i<nb; i++) {
        const uint16x8_t high=vld1q_u16(x[i].qh);
        const int16x8_t ls=vreinterpretq_s16_u16(vorrq_u16(vandq_u16(vshrq_n_u16(high,11),vdupq_n_u16(14)),vdupq_n_u16(1)));
        const int16x8_t signs=vshrq_n_s16(vreinterpretq_s16_u16(high),15);
        const int16x8_t signed_ls=vsubq_s16(veorq_s16(ls,signs),signs);
        int16x8_t sums=vpaddq_s16(vld1q_s16(y[i].bsums),vld1q_s16(y[i].bsums+8));
        int32x4_t adj=vmull_s16(vget_low_s16(sums),vget_low_s16(signed_ls));
        adj=vmlal_high_s16(adj,sums,signed_ls);
        int32x4_t parts[2];
        for(int z=0;z<2;z++){
            int32x4_t pp[4];
            #pragma clang loop unroll(full)
            for (int g=0;g<4;g++){
                const int idx=z*4+g;
                const uint16_t h=x[i].qh[idx];
                const uint8_t *q=x[i].qs+idx*4;
                const int8_t *v=y[i].qs+idx*32;
                int8x16_t p=vcombine_s8(
                    vld1_s8((const int8_t*)&iq1s_grid[q[0]|((h&7)<<8)]),
                    vld1_s8((const int8_t*)&iq1s_grid[q[1]|((h<<5)&0x700)]));
                int8x16_t t=vcombine_s8(
                    vld1_s8((const int8_t*)&iq1s_grid[q[2]|((h<<2)&0x700)]),
                    vld1_s8((const int8_t*)&iq1s_grid[q[3]|((h>>1)&0x700)]));
                pp[g]=vdotq_s32(vdotq_s32(vdupq_n_s32(0),p,vld1q_s8(v)),t,vld1q_s8(v+16));
            }
            parts[z]=vpaddq_s32(vpaddq_s32(pp[0],pp[1]),vpaddq_s32(pp[2],pp[3]));
        }
        const int32x4_t acc=vmlal_s16(vmull_s16(vmovn_s32(parts[0]),vget_low_s16(ls)),vmovn_s32(parts[1]),vget_high_s16(ls));
        sumf+=y[i].d * GGML_CPU_FP16_TO_FP32(x[i].d) * (vaddvq_s32(acc)+IQ1S_DELTA * vaddvq_s32(adj));
    }
''' +old[j:]
Path('round4/vec.c').write_text(s[:a]+new+s[b:])
pre=s[:s.index('#include <math.h>')]
Path('round4/bench.c').write_text(pre+'''
#define UNUSED GGML_UNUSED
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
static __declspec(noinline) '''+old.replace("ggml_vec_dot_iq1_s_q8_K","old")+'''
static __declspec(noinline) '''+new.replace("ggml_vec_dot_iq1_s_q8_K","updated")+r'''
int main(){
    LARGE_INTEGER start,end,fr;
    QueryPerformanceFrequency(&fr);
    enum {n=5120, rows=4096};
    block_iq1_s *w=malloc(rows*n/256*sizeof(*w));block_q8_K y[n/256];
    for(int i=0;i<rows*n/256;i++){
        for(size_t j=0;j<sizeof(*w);j++)((uint8_t*)&w[i])[j]=rand();
        w[i].d=0x2800+(rand()%2048);
    }
    for(int i=0;i<n/256;i++){
        y[i].d=0.013f;
        for(int j=0;j<16;j++){
            int sum=0;
            for(int k=0;k<16;k++){int val=(rand()%255)-127;sum+=val;y[i].qs[16*j+k]=val;}
            y[i].bsums[j]=sum;
        }
    }
    for(int i=0;i<rows;i++){
        float a,b; old(n,&a,0,w+i*(n/256),0,y,0,1);updated(n,&b,0,w+i*(n/256),0,y,0,1);
        if(memcmp(&a,&b,sizeof(a))){printf("mismatch %d %.8g %.8g\n",i,a,b);return 1;}
    }
    printf("4096 exact matches\n");
    for(int i=0;i<8;i++){
        float out=0;
        void (*f)(int,float*,size_t,const void*,size_t,const void*,size_t,int)=i%2?updated:old;
        QueryPerformanceCounter(&start);
        for(int j=0;j<10;j++)for(int r=0;r<rows;r++){float v;f(n,&v,0,w+r*(n/256),0,y,0,1);out+=v;}
        QueryPerformanceCounter(&end);printf("%d %.3f ms %.5f\n",i%2,1000.*(end.QuadPart-start.QuadPart)/fr.QuadPart,out);
    }
}
''')

