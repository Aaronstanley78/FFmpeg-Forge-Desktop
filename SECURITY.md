# FFmpeg Forge — security, transparency and build provenance

This document describes what FFmpeg Forge does on your computer, what it never does, where every binary in the
portable package comes from, and how to rebuild the program yourself and get exactly the same file.
It reflects the security review made for version 3.0.1.2.

## What FFmpeg Forge does

- It converts files with FFmpeg and FFprobe (started directly with an argument list, never through a shell).
- It runs its optional helpers only when you use the matching feature: `ForgeRTX.exe` (NVIDIA RTX Video),
  `ForgeOptiX.exe` (OptiX Denoiser), `dovi_tool.exe` (Dolby Vision), the Python helpers of the AI engines, Monkey's
  Audio `MAC.exe`, and Visual Enhancer's `VE_CLI.exe` if you point it to your own installation.
- When you click an **Install …** button of an optional AI engine, it copies the matching plain-text script from the
  `installers` folder into that engine's folder and runs it in a visible console window. You can read these scripts
  before using them.
- It stops its own child processes (`taskkill /T /F` on their process id) when you cancel a conversion.
- It opens web pages (FFmpeg filter documentation, the Monkey's Audio download page) in your browser when you click them.

## What FFmpeg Forge never does

- No telemetry, no analytics, no update check, no background network connection. The program itself (`FFmpegForge.exe`)
  contains no network code at all: network access happens only inside the installer scripts and the Python helpers you
  start, to download the components and models you asked for.
- No collection or transmission of personal data. It does not read your user name, computer name, hardware identifiers,
  browser data or clipboard (it only writes to the clipboard when you click "Copy").
- No autostart entries, no scheduled tasks, no services, no firewall or Defender changes. The registry is changed
  only if you tick **Explorer right-click menu** (DESTINATION section): see below.
- No administrator rights: the manifest requests `asInvoker`, and the installers work in FFmpeg Forge's own folder.
- No obfuscation, no packer (no UPX), no anti-debugging, no virtual-machine or sandbox detection, no encrypted strings,
  no code downloaded and executed by the program itself.

## Explorer right-click menu (optional, off by default)

When you tick **Explorer right-click menu: "Convert with FFmpeg Forge"**, FFmpeg Forge adds, for your Windows account
only (no administrator rights):

- `HKEY_CURRENT_USER\Software\Classes\SystemFileAssociations\.<extension>\shell\FFmpegForge.Convert` for each video,
  audio and image extension FFmpeg Forge reads (the menu entry and its icon);
- `HKEY_CURRENT_USER\Software\Classes\FFmpegForge.QuickConvert.Video`, `.Image` (3.0.1.5: no audio menu) and their
  `FFmpegForge.QuickConvert.*` sub-containers (the preset submenus,
  which start `FFmpegForge.exe --quick <preset> "<file>"`).

Unticking the option, choosing **Uninstall** at the bottom of the menu, or running `FFmpegForge.exe --unregister-shell`
removes exactly these keys. Before a conversion, the menu runs a tiny local FFmpeg test encode to find the GPU encoder
(NVENC, AMF, Quick Sync or Vulkan Video); nothing is sent over the network. The menu starts a
small progress window that converts the selected files next to the originals, never over them; the copies started by
Explorer for each selected file hand their file to the first one through a local named pipe (no network).
With the SeedVR2 1.4B model (3.0.1.5), the menu writes `forge_seedvr2_stream.py` (embedded in FFmpegForge.exe,
readable in `Source/aidenoise`) into a temporary folder and runs it with the Python of your SeedVR2 installation; it
starts SeedVR2's official command line (adding the 1.4B model, downloaded from huggingface.co/lvladikov/SeedVR2-1.4B)
and pipes the frames to FFmpeg. The temporary folder is deleted afterwards.

## Data stored on your computer (portable mode: the `Settings` folder)

| File | Content |
| --- | --- |
| `Settings/settings.ini` | your choices in the interface and the folders you selected |
| `Settings/formats.cache` | the list of formats of your FFmpeg build |
| `FFmpegForge-error.log` | only after an unexpected error: program folder, Windows version, technical error details |
| `Kandinsky/last_run.log` | log of the last Kandinsky Upscaler run |

Nothing of this leaves your computer.

## Network access (only after you click an Install button or use an AI engine)

| Host | Why | Integrity |
| --- | --- | --- |
| github.com (astral-sh/uv) | uv 0.13.10, the Python installer | SHA-256 checked |
| github.com (cszn/KAIR) | SCUNet denoiser model | SHA-256 checked |
| github.com (source archives) | VOSR, WanGP, SeedVR2, RelayVSR, kandinsky-6-sr | pinned to a commit |
| download.pytorch.org, pypi.org | PyTorch and Python packages | official indexes, HTTPS |
| huggingface.co | AI model weights | HTTPS; RelayVSR and Kandinsky VSR 2.0 pinned to a commit |

Downloads use `curl.exe` and `tar.exe`, both built into Windows 10 (1803+) and 11; no PowerShell is used.

## Security notes for users

- **Python / ONNX AI (your own models):** a Python script (`.py`) you import runs as a program with your user rights,
  and TorchScript files (`.pt`, `.ckpt`) can contain code. FFmpeg Forge asks for confirmation before importing them.
  `.onnx` and `.safetensors` files contain only data. Pickle files (`.pth`, `.bin`) are loaded by spandrel with a
  restricted unpickler.
- **Visual Enhancer:** FFmpeg Forge only calls your own installation of Visual Enhancer and does not contain any of its files.

## Provenance of the binaries (Windows portable package)

| File | Origin | SHA-256 | Verified |
| --- | --- | --- | --- |
| `FFmpegForge.exe` | this source code, `Source/build.sh` (Roslyn 4.8, deterministic) | see `SHA256SUMS.txt` | rebuilt: byte-identical |
| `ForgeRTX.exe` | `Source/rtxhelper/ForgeRTX.c`, `Source/build-helpers.sh` (MinGW-w64) | see `SHA256SUMS.txt` | rebuilt: byte-identical |
| `ForgeOptiX.exe` | `Source/optixhelper/ForgeOptiX.cpp` + NVIDIA OptiX SDK headers (github.com/NVIDIA/optix-dev) | see `SHA256SUMS.txt` | rebuilt: byte-identical |
| `bin/ffmpeg.exe` | FFmpeg 9.0.2 full build by Gyan Doshi (gyan.dev), GPL v3 | `589e50b766d251afdf181dd664d40bd94407e200b019989fd7468c7d118a28d0` | identical to the official release `GyanD/codexffmpeg` 9.0.2 `ffmpeg-9.0.2-full_build.7z` |
| `bin/ffprobe.exe` | same release | `02264dfa4f56baaa31e443ece8aa16d397f6b008200e7fd184d22b9009e75fd3` | identical |
| `bin/ffplay.exe` | same release | `6de07c2f9e5580f6250220341a449b62e03b7b6619848011d9178b1f7599630e` | identical |
| `dovi_tool.exe` | dovi_tool 2.3.1 by quietvoid (MIT), `dovi_tool-2.3.1-x86_64-pc-windows-msvc.zip` | `b8f4c53f92c97952f5f51cf59e9e609de2642ae8266c9ef8f7b4fb1b404570d9` | identical to the official release |

## Reproducible build

```
# Linux / macOS (needs the .NET SDK 8 and Mono's reference assemblies: sudo apt install dotnet-sdk-8.0 mono-devel)
Source/build.sh                                   # -> ../FFmpegForge.exe and its SHA-256
OPTIX_DEV=/path/to/optix-dev Source/build-helpers.sh   # -> ../ForgeRTX.exe, ../ForgeOptiX.exe

# Windows (needs the .NET SDK 8)
powershell -File Source\build.ps1
```

- Compiler: Roslyn, the official Microsoft C# compiler, from the .NET SDK (version 4.8.0-7.25569.25 for 3.0.1.2), with
  `-deterministic` and `-pathmap`: the same sources and the same compiler version give a byte-identical executable,
  whatever the folder or the date. All options are in `Source/build.rsp`.
- Language C# 5, target .NET Framework 4.5 (runs on the .NET Framework 4.x built into Windows, and on Mono).
- The executable is not obfuscated, packed or modified after compilation. It embeds an application manifest (asInvoker,
  DPI awareness, supported Windows versions) and version information (company, product, copyright).
- The PE "timestamp" of a deterministic build is a hash of the content, not a date: this is normal for Roslyn builds.

## Code signing

The executables are prepared for Authenticode signing (manifest, version resources, no post-processing). Signing needs
a code-signing certificate that belongs to the publisher, so it is done by the publisher, for example:

```
signtool sign /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 /a FFmpegForge.exe ForgeRTX.exe ForgeOptiX.exe
signtool verify /pa /v FFmpegForge.exe
```

Sign only FFmpeg Forge's own files (`FFmpegForge.exe`, `ForgeRTX.exe`, `ForgeOptiX.exe`), never the third-party
binaries (FFmpeg, dovi_tool). Options: an OV/EV certificate from a certificate authority, Microsoft Trusted Signing
(Azure), or SignPath Foundation (free for open-source projects).

## Antivirus false positives

Unsigned programs from new publishers are often flagged by machine-learning or reputation engines. If your copy is
flagged, check that its SHA-256 matches `SHA256SUMS.txt`, and report the false positive to the antivirus vendor with a
link to the source code. Never disable your antivirus to run FFmpeg Forge.

## Reporting a security problem

Please open an issue on the project's repository (without exploit details), or contact the maintainer privately.
