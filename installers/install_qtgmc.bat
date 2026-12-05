@echo off
:: install_qtgmc.bat - installer shipped with FFmpeg Forge (folder installers\). Plain text: you can read it before running it.
:: FFmpeg Forge copies it into the install folder and runs it when you click its "Install" button.
chcp 65001 >nul
title FFmpeg Forge - QTGMC installation
setlocal
cd /d "%~dp0"
set "UV_URL=https://github.com/astral-sh/uv/releases/download/0.13.10/uv-x86_64-pc-windows-msvc.zip"
set "UV_SHA=297b3881fe1adfb922becc2c1613202abb41dc83ea5ff43d472aa087ca1f8683"
echo ============================================================
echo  QTGMC deinterlacing for FFmpeg Forge
echo  VapourSynth R81 + vsjetpack QTempGaussMC and its plugins
echo  Folder: %CD%
echo  Downloads: uv + Python 3.12 and about 150 MB of packages.
echo ============================================================
echo.
if not exist uv\uv.exe (
  echo [1/4] Downloading uv...
  call :getuv || goto :fail
)
echo [2/4] Python 3.12 environment...
set UV_PYTHON_INSTALL_DIR=%CD%\python
set UV_CACHE_DIR=%CD%\cache
set UV_LINK_MODE=copy
if not exist venv\Scripts\python.exe uv\uv.exe venv --python 3.12 --seed venv || goto :fail
echo [3/4] VapourSynth, vsjetpack (QTGMC) and plugins...
uv\uv.exe pip install --python venv\Scripts\python.exe vapoursynth==81 vsjetpack==2.2.6 jetpytools==3.2.0 vapoursynth-mvutensils==9 vapoursynth-znedi3==3.3 vapoursynth-zsmooth==0.20.0 vapoursynth-resize2==0.5.1 vapoursynth-akarin==1.5.0 vapoursynth-vszip==24.0.0 vapoursynth-bestsource==23 || goto :fail
echo [4/4] Checking QTGMC...
venv\Scripts\python.exe forge_qtgmc.py -src x -probe > qtgmc_ok.txt || goto :fail
type qtgmc_ok.txt
echo.
echo QTGMC is installed. You can close this window and go back to FFmpeg Forge.
pause
exit /b 0
:fail
if exist qtgmc_ok.txt del qtgmc_ok.txt
echo.
echo Installation failed. Check your internet connection and run install_qtgmc.bat again.
pause
exit /b 1

:: ---------------------------------------------------------------------------------------------
:: Helpers. Downloads use curl.exe and archives tar.exe, both built into Windows 10 (1803+) / 11.
:: Release files are checked against their SHA-256; source archives are pinned to a commit.
:: ---------------------------------------------------------------------------------------------
:download
where curl.exe >nul 2>nul || (echo     curl.exe was not found: Windows 10 version 1803 or newer is needed.& exit /b 1)
curl.exe -L --fail --retry 3 --proto =https --tlsv1.2 -o "%~2.part" "%~1" || (if exist "%~2.part" del "%~2.part"& exit /b 1)
move /y "%~2.part" "%~2" >nul || exit /b 1
exit /b 0

:verify
set "FF_HASH="
for /f "skip=1 delims=" %%H in ('certutil -hashfile "%~1" SHA256') do if not defined FF_HASH set "FF_HASH=%%H"
set "FF_HASH=%FF_HASH: =%"
if /i "%FF_HASH%"=="%~2" (echo     SHA-256 verified: %~1& exit /b 0)
echo     SHA-256 mismatch for %~1: the file was deleted and not used.
del "%~1"
exit /b 1

:getuv
if not exist uv mkdir uv
call :download "%UV_URL%" uv.zip || exit /b 1
call :verify uv.zip %UV_SHA% || exit /b 1
tar -xf uv.zip -C uv || exit /b 1
del uv.zip
if not exist uv\uv.exe exit /b 1
exit /b 0

:getrepo
call :download "%~1" repo.zip || exit /b 1
if exist repo_tmp rmdir /s /q repo_tmp
mkdir repo_tmp
tar -xf repo.zip -C repo_tmp || exit /b 1
del repo.zip
if exist app rmdir /s /q app
for /d %%D in (repo_tmp\*) do move "%%D" app >nul
rmdir /s /q repo_tmp
if not exist app exit /b 1
exit /b 0
