@echo off
call "C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvarsarm64.bat" >nul || exit /b 1
cd /d "%~dp0"
set SDK=C:\Qualcomm\AIStack\QAIRT\2.42.0.251225
"C:\tools\clang+llvm-23.1.7-aarch64-pc-windows-msvc\bin\clang++.exe" -O3 -std=c++17 -march=armv8.6-a+fp16 -I"%SDK%\include\QNN" -shared -o a16pair4.dll hybrid4.cpp || exit /b 1
