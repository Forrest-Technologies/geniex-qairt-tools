// How much of a read-only file mapping can this machine keep resident?
// lockprobe <file> <min_ws_gib> <target_gib> <soft|hard> <lock|touch> [private_gib]
#include <windows.h>
#include <psapi.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#pragma comment(lib,"advapi32")
static void stat(const char*what){
    MEMORYSTATUSEX m;m.dwLength=sizeof m;GlobalMemoryStatusEx(&m);
    PROCESS_MEMORY_COUNTERS pc;pc.cb=sizeof pc;K32GetProcessMemoryInfo(GetCurrentProcess(),&pc,sizeof pc);
    printf("%-28s RAM avail %6.1f GiB  commit avail %6.1f GiB  ws %6.1f GiB  faults %lu\n",what,m.ullAvailPhys/1073741824.0,m.ullAvailPageFile/1073741824.0,pc.WorkingSetSize/1073741824.0,pc.PageFaultCount);
}
int main(int argc,char**argv){
    if(argc<6)return 1;
    const double minws=atof(argv[2]),target=atof(argv[3]);const int hard=!strcmp(argv[4],"hard"),lock=!strcmp(argv[5],"lock");
    HANDLE tok;
    if(OpenProcessToken(GetCurrentProcess(),TOKEN_ADJUST_PRIVILEGES|TOKEN_QUERY,&tok)){
        TOKEN_PRIVILEGES tp;tp.PrivilegeCount=1;tp.Privileges[0].Attributes=SE_PRIVILEGE_ENABLED;
        LookupPrivilegeValueA(NULL,"SeIncreaseWorkingSetPrivilege",&tp.Privileges[0].Luid);
        AdjustTokenPrivileges(tok,FALSE,&tp,0,NULL,NULL);
    }
    HANDLE f=CreateFileA(argv[1],GENERIC_READ,FILE_SHARE_READ,NULL,OPEN_EXISTING,0,NULL);
    if(f==INVALID_HANDLE_VALUE){printf("open failed %lu\n",GetLastError());return 1;}
    LARGE_INTEGER sz;GetFileSizeEx(f,&sz);
    HANDLE m=CreateFileMappingA(f,NULL,PAGE_READONLY,0,0,NULL);
    char*p=(char*)MapViewOfFile(m,FILE_MAP_READ,0,0,0);
    if(!p){printf("map failed %lu\n",GetLastError());return 1;}
    stat("start");
    if(argc>6){
        const size_t pv=(size_t)(atof(argv[6])*1073741824.0);
        char*q=(char*)VirtualAlloc(NULL,pv,MEM_COMMIT|MEM_RESERVE,PAGE_READWRITE);
        if(!q){printf("private alloc failed %lu\n",GetLastError());return 1;}
        for(size_t i=0;i<pv;i+=4096)q[i]=1;
        stat("private touched");
    }
    if(minws>0){
        const SIZE_T mn=(SIZE_T)(minws*1073741824.0);
        BOOL ok=SetProcessWorkingSetSizeEx(GetCurrentProcess(),mn,mn+((SIZE_T)64<<30),(hard?QUOTA_LIMITS_HARDWS_MIN_ENABLE:QUOTA_LIMITS_HARDWS_MIN_DISABLE)|QUOTA_LIMITS_HARDWS_MAX_DISABLE);
        printf("set min ws %.1f GiB %s: %s err %lu\n",minws,hard?"hard":"soft",ok?"ok":"FAILED",ok?0:GetLastError());
        stat("after quota");
    }
    const size_t chunk=6u<<20;size_t done=0;const size_t want=(size_t)(target*1073741824.0);
    volatile char sink=0;
    while(done+chunk<=want&&done+chunk<=(size_t)sz.QuadPart){
        if(lock){if(!VirtualLock(p+done,chunk)){printf("VirtualLock failed at %.2f GiB, err %lu\n",done/1073741824.0,GetLastError());break;}}
        else for(size_t i=0;i<chunk;i+=4096)sink+=p[done+i];
        done+=chunk;
    }
    stat(lock?"after lock":"after touch");
    // hold, then see how much of it is still mapped in without faulting
    for(int round=0;round<3;round++){
        Sleep(5000);
        PROCESS_MEMORY_COUNTERS a,b;a.cb=b.cb=sizeof a;K32GetProcessMemoryInfo(GetCurrentProcess(),&a,sizeof a);
        LARGE_INTEGER t0,t1,fq;QueryPerformanceFrequency(&fq);QueryPerformanceCounter(&t0);
        for(size_t i=0;i<done;i+=4096)sink+=p[i];
        QueryPerformanceCounter(&t1);K32GetProcessMemoryInfo(GetCurrentProcess(),&b,sizeof b);
        printf("re-read %.1f GiB after %d s: %.0f ms, %lu faults\n",done/1073741824.0,5*(round+1),1000.0*(t1.QuadPart-t0.QuadPart)/fq.QuadPart,b.PageFaultCount-a.PageFaultCount);
    }
    stat("end");
    return 0;
}
