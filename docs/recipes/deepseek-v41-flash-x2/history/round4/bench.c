#define GGML_COMMON_IMPL_C
#include "ggml-common.h"
#include "ggml-quants.h"
#include "ggml-impl.h"
#include "ggml-cpu.h"
#include "simd-mappings.h"

#include "../../quants.h"
#include "../../ggml-cpu-impl.h"


#define UNUSED GGML_UNUSED
#include <windows.h>
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
static __declspec(noinline) void old(int n, float * GGML_RESTRICT s, size_t bs, const void * GGML_RESTRICT vx, size_t bx, const void * GGML_RESTRICT vy, size_t by, int nrc) {
    assert(n % QK_K == 0);
    assert(nrc == 1);
    UNUSED(nrc);
    UNUSED(bx);
    UNUSED(by);
    UNUSED(bs);

    const block_iq1_s * GGML_RESTRICT x = vx;
    const block_q8_K  * GGML_RESTRICT y = vy;

    const int nb = n / QK_K;

#if defined __ARM_NEON

    ggml_int8x16x4_t q1b;
    ggml_int8x16x4_t q8b;

    float sumf = 0;
    for (int i = 0; i < nb; ++i) {

        const int8_t   * q8 = y[i].qs;
        const uint8_t  * qs = x[i].qs;
        const uint16_t * qh = x[i].qh;

        int sumi1 = 0, sumi2 = 0, sumi3 = 0;

        for (int ib = 0; ib < QK_K/32; ib += 2) {

            q1b.val[0] = vcombine_s8(vld1_s8((const int8_t *)(iq1s_grid + (qs[0] | ((qh[ib+0] << 8) & 0x700)))),
                                     vld1_s8((const int8_t *)(iq1s_grid + (qs[1] | ((qh[ib+0] << 5) & 0x700)))));
            q1b.val[1] = vcombine_s8(vld1_s8((const int8_t *)(iq1s_grid + (qs[2] | ((qh[ib+0] << 2) & 0x700)))),
                                     vld1_s8((const int8_t *)(iq1s_grid + (qs[3] | ((qh[ib+0] >> 1) & 0x700)))));
            q1b.val[2] = vcombine_s8(vld1_s8((const int8_t *)(iq1s_grid + (qs[4] | ((qh[ib+1] << 8) & 0x700)))),
                                     vld1_s8((const int8_t *)(iq1s_grid + (qs[5] | ((qh[ib+1] << 5) & 0x700)))));
            q1b.val[3] = vcombine_s8(vld1_s8((const int8_t *)(iq1s_grid + (qs[6] | ((qh[ib+1] << 2) & 0x700)))),
                                     vld1_s8((const int8_t *)(iq1s_grid + (qs[7] | ((qh[ib+1] >> 1) & 0x700)))));
            qs += 8;

            q8b = ggml_vld1q_s8_x4(q8); q8 += 64;

            const int32x4_t p1 = ggml_vdotq_s32(ggml_vdotq_s32(vdupq_n_s32(0), q1b.val[0], q8b.val[0]), q1b.val[1], q8b.val[1]);
            const int32x4_t p2 = ggml_vdotq_s32(ggml_vdotq_s32(vdupq_n_s32(0), q1b.val[2], q8b.val[2]), q1b.val[3], q8b.val[3]);

            const int ls1 = 2*((qh[ib+0] >> 12) & 7) + 1;
            const int ls2 = 2*((qh[ib+1] >> 12) & 7) + 1;
            sumi1 += vaddvq_s32(p1) * ls1;
            sumi2 += vaddvq_s32(p2) * ls2;
            sumi3 += (y[i].bsums[2*ib+0] + y[i].bsums[2*ib+1]) * ls1 * (qh[ib+0] & 0x8000 ? -1 : 1)
                   + (y[i].bsums[2*ib+2] + y[i].bsums[2*ib+3]) * ls2 * (qh[ib+1] & 0x8000 ? -1 : 1);

        }

        sumf += y[i].d * GGML_CPU_FP16_TO_FP32(x[i].d) * (sumi1 + sumi2 + IQ1S_DELTA * sumi3);
    }

    *s = sumf;

#else
    UNUSED(x);
    UNUSED(y);
    UNUSED(nb);
    old_generic(n, s, bs, vx, bx, vy, by, nrc);
#endif
}
static __declspec(noinline) void updated(int n, float * GGML_RESTRICT s, size_t bs, const void * GGML_RESTRICT vx, size_t bx, const void * GGML_RESTRICT vy, size_t by, int nrc) {
    assert(n % QK_K == 0);
    assert(nrc == 1);
    UNUSED(nrc);
    UNUSED(bx);
    UNUSED(by);
    UNUSED(bs);

    const block_iq1_s * GGML_RESTRICT x = vx;
    const block_q8_K  * GGML_RESTRICT y = vy;

    const int nb = n / QK_K;

#if defined __ARM_NEON

    float sumf = 0;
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
    *s = sumf;

#else
    UNUSED(x);
    UNUSED(y);
    UNUSED(nb);
    updated_generic(n, s, bs, vx, bx, vy, by, nrc);
#endif
}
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
