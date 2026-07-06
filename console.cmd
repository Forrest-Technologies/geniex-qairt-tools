@echo off
rem Double-click launcher for the gqt console (Windows).
setlocal
cd /d "%~dp0"
dotnet run -c Release --project src\QairtTui.App\QairtTui.App.csproj %*
