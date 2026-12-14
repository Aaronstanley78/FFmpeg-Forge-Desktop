@echo off
REM FFmpeg Forge - simple build with the C# compiler that ships with Windows (.NET Framework 4, C# 5).
REM For a reproducible (deterministic, byte-identical) build use build.ps1 (Windows) or build.sh (Linux / macOS).
REM No obfuscation, no packer (UPX), no post-processing of the executable.
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
"%CSC%" /noconfig @build.rsp /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.Xml.dll /out:..\FFmpegForge.exe
if errorlevel 1 (echo. & echo Build FAILED.) else (echo. & echo OK: ..\FFmpegForge.exe rebuilt.)
"%CSC%" /noconfig @downloader.rsp /r:System.dll /r:System.Windows.Forms.dll /r:..\FFmpegForge.exe /out:..\ForgeDownloader.exe
if errorlevel 1 (echo. & echo ForgeDownloader build FAILED.) else (echo OK: ..\ForgeDownloader.exe rebuilt.)
REM Helpers (MinGW-w64, see rtxhelper\ and optixhelper\README.txt):
REM   x86_64-w64-mingw32-gcc -O2 -o ..\ForgeRTX.exe rtxhelper\ForgeRTX.c -ld3d11 -ldxgi -ldxguid -luuid -static
pause
