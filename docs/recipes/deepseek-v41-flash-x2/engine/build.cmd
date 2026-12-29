@echo off
rem Builds the patched engine into x2\bin. Run from the model folder (the one that holds src\).
rem   src\  = llama.cpp at the commit in revision.txt with a16-round5.patch applied
rem Adjust the three tool paths below to your machine.
setlocal
set VCVARS=C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvarsarm64.bat
set LLVM=C:\tools\clang+llvm-23.1.7-aarch64-pc-windows-msvc\bin
set NINJA=C:\tools\ninja\ninja.exe
call "%VCVARS%" || exit /b 1
set PATH=%LLVM%;%PATH%
if not exist src\CMakeLists.txt (echo Run this from the folder that contains src\ & exit /b 1)
if not exist x2\build.ninja (
  cmake -S src -B x2 -G Ninja -DCMAKE_TOOLCHAIN_FILE=cmake/arm64-windows-llvm.cmake -DCMAKE_BUILD_TYPE=Release -DCMAKE_MAKE_PROGRAM=%NINJA% -DGGML_NATIVE=OFF -DGGML_CPU_ARM_ARCH=armv8.6-a+i8mm+bf16+dotprod -DGGML_OPENMP=OFF -DLLAMA_BUILD_TESTS=OFF -DBUILD_SHARED_LIBS=ON -DLLAMA_BUILD_UI=OFF || exit /b 1
)
cmake --build x2 --target llama-server llama-perplexity -j 6 || exit /b 1
rem the launchers run round5\bin, a copy, so a rebuild never changes a running setup
if not exist round5\bin mkdir round5\bin
robocopy x2\bin round5\bin /MIR /NFL /NDL /NJH /NJS >nul
if errorlevel 8 exit /b 1
echo Built x2\bin and copied it to round5\bin
exit /b 0
