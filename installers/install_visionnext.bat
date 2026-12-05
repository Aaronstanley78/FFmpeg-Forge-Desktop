@echo off
:: install_visionnext.bat - installer shipped with FFmpeg Forge (folder installers\). Plain text: you can read it before running it.
:: FFmpeg Forge copies it into the install folder and runs it when you click its "Install" button.
chcp 65001 >nul
title FFmpeg Forge - VisionNext (VOSR 2.0) installation
setlocal
cd /d "%~dp0"
set "UV_URL=https://github.com/astral-sh/uv/releases/download/0.13.10/uv-x86_64-pc-windows-msvc.zip"
set "UV_SHA=297b3881fe1adfb922becc2c1613202abb41dc83ea5ff43d472aa087ca1f8683"
echo ============================================================
echo  VisionNext for FFmpeg Forge = VOSR 2.0 (CVPR 2026, Apache-2.0)
echo  Folder: %CD%
echo  Downloads: uv + Python 3.12, PyTorch CUDA 12.8, VOSR code (GitHub),
echo  VOSR 2.0 weights + Qwen-Image 2D VAE + DINOv2-L (Hugging Face CSWRY/VOSR).
echo ============================================================
echo.
if not exist uv\uv.exe (
  echo [1/6] Downloading uv...
  call :getuv || goto :fail
)
echo [2/6] Python 3.12 environment...
set UV_PYTHON_INSTALL_DIR=%CD%\python
set UV_CACHE_DIR=%CD%\cache
set UV_LINK_MODE=copy
if not exist venv\Scripts\python.exe uv\uv.exe venv --python 3.12 --seed venv || goto :fail
echo [3/6] PyTorch with CUDA 12.8 (large download)...
uv\uv.exe pip install --python venv\Scripts\python.exe torch torchvision --index-url https://download.pytorch.org/whl/cu128 || goto :fail
uv\uv.exe pip install --python venv\Scripts\python.exe "diffusers==0.35.0" "fairscale==0.4.13" einops timm safetensors pillow numpy tqdm huggingface_hub accelerate || goto :fail
echo [4/6] VOSR code (github.com/cswry/VOSR)...
if not exist app\inference_vosr_onestep.py call :getrepo "https://github.com/cswry/VOSR/archive/516f292b99cf23c76fdc33351e86dc4f97711fe8.zip" || goto :fail
echo [5/6] VisionNext / VOSR 2.0 model files from Hugging Face (several GB)...
venv\Scripts\python.exe -c "from huggingface_hub import hf_hub_download; [print('ok', hf_hub_download('CSWRY/VOSR', f, local_dir=r'app\preset\ckpts')) for f in ['VOSR2/args.json','VOSR2/checkpoints/ema_model.safetensors','Qwen-Image-vae-2d/config.json','Qwen-Image-vae-2d/diffusion_pytorch_model.safetensors','torch_cache/checkpoints/dinov2_vitl14_pretrain.pth']]" || goto :fail
echo [6/6] DINOv2 code (torch.hub)...
cd app
..\venv\Scripts\python.exe -c "import torch; torch.hub.set_dir('preset/ckpts/torch_cache'); m = torch.hub.load('facebookresearch/dinov2', 'dinov2_vitl14', trust_repo=True); print('DINOv2 ready')" || goto :fail
cd ..
venv\Scripts\python.exe -c "import torch;print('PyTorch',torch.__version__,'CUDA',torch.cuda.is_available(), torch.cuda.get_device_name(0) if torch.cuda.is_available() else '(CPU only: very slow)')"
echo.
echo VisionNext is installed. You can close this window and go back to FFmpeg Forge.
pause
exit /b 0
:fail
echo.
echo Installation failed. Check your internet connection and run install_visionnext.bat again.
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
