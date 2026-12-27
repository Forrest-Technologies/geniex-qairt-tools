@echo off
call "C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvarsarm64.bat" >nul || exit /b 1
cd /d "%~dp0.."
set cpu=src\ggml\src\ggml-cpu
"C:\tools\clang+llvm-23.1.7-aarch64-pc-windows-msvc\bin\clang.exe" -O3 -DNDEBUG -std=gnu11 -ffp-model=fast -fno-finite-math-only -march=armv8.6-a+i8mm+bf16+dotprod -Isrc\ggml\src -Isrc\ggml\include -I%cpu% -I%cpu%\arch\arm round4\bench.c -o round4\bench.exe || exit /b 1
round4\bench.exe
