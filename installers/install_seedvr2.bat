@echo off
:: install_seedvr2.bat - installer shipped with FFmpeg Forge (folder installers\). Plain text: you can read it before running it.
:: FFmpeg Forge copies it into the install folder and runs it when you click its "Install" button.
chcp 65001 >nul
title FFmpeg Forge - SeedVR2 installation
setlocal
cd /d "%~dp0"
set "UV_URL=https://github.com/astral-sh/uv/releases/download/0.13.10/uv-x86_64-pc-windows-msvc.zip"
set "UV_SHA=297b3881fe1adfb922becc2c1613202abb41dc83ea5ff43d472aa087ca1f8683"
echo ============================================================
echo  SeedVR2 for FFmpeg Forge
echo  Folder: %CD%
echo  Downloads: SeedVR2 CLI (GitHub), uv + Python 3.12, PyTorch CUDA 12.8 (about 4 GB).
echo  The models (2 to 16 GB each) download on the first conversion.
echo ============================================================
echo.
if not exist uv\uv.exe (
  echo [1/5] Downloading uv...
  call :getuv || goto :fail
)
echo [2/5] Downloading SeedVR2 (numz/ComfyUI-SeedVR2_VideoUpscaler)...
call :getrepo "https://github.com/numz/ComfyUI-SeedVR2_VideoUpscaler/archive/f7362118d67db1045f4374428a0f5c814c7d0b7a.zip" || goto :fail
echo [3/5] Python 3.12 environment...
set UV_PYTHON_INSTALL_DIR=%CD%\python
set UV_CACHE_DIR=%CD%\cache
set UV_LINK_MODE=copy
uv\uv.exe venv --python 3.12 --seed venv || goto :fail
echo [4/5] PyTorch with CUDA 12.8 (large download)...
uv\uv.exe pip install --python venv\Scripts\python.exe torch torchvision --index-url https://download.pytorch.org/whl/cu128 || goto :fail
echo [5/5] SeedVR2 requirements...
uv\uv.exe pip install --python venv\Scripts\python.exe -r app\requirements.txt || goto :fail
if not exist models mkdir models
venv\Scripts\python.exe -c "import torch;print('PyTorch',torch.__version__,'CUDA',torch.cuda.is_available(), torch.cuda.get_device_name(0) if torch.cuda.is_available() else '')"
echo.
echo SeedVR2 is installed. You can close this window and go back to FFmpeg Forge.
echo SEEDVR2_INSTALL_OK> installed.txt
pause
exit /b 0
:fail
echo.
echo Installation failed. Check your internet connection and run install_seedvr2.bat again.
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
