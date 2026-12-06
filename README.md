<p align="center">
  <img src="docs/screenshots/banner.png" alt="FFmpeg Forge 4.1" width="100%">
</p>

<p align="center">
  <b>A portable media studio for Windows, built on FFmpeg.</b><br>
  Convert, compress, restore, grade, mix and automate video, audio and pictures from one window.
</p>

<p align="center">
  <a href="../../releases/latest"><b>Download the latest release</b></a> &nbsp;|&nbsp;
  <a href="#features">Features</a> &nbsp;|&nbsp;
  <a href="#optional-ai-engines">AI engines</a> &nbsp;|&nbsp;
  <a href="#security-and-integrity">Security</a> &nbsp;|&nbsp;
  <a href="#building-from-source">Build</a> &nbsp;|&nbsp;
  <a href="#license">License</a>
</p>

---

<p align="center">
  <img src="docs/screenshots/main.png" alt="FFmpeg Forge main window (classic interface)" width="100%">
</p>

## Overview

FFmpeg Forge is a desktop front end for FFmpeg. You drop files or folders into the window, pick a format, and
click Convert. When you need more, the same window opens into a full toolset: restoration, colour grading, an audio
lab, a node-based pipeline editor, a toolbox of 50 tools, quality control and optional AI engines.

- **Portable.** Nothing to install, nothing written to the registry or to AppData. Copy the folder to a USB stick
  or another PC and run `FFmpegForge.exe`.
- **FFmpeg included.** A full FFmpeg build (`ffmpeg`, `ffprobe`, `ffplay`) is in `bin\`. Every format and filter
  of that build is read at first start and offered in the interface.
- **Originals stay safe.** Files are written next to the source or into a folder you choose. An existing name
  becomes `name (2).mp4`.
- **Optional AI engines.** Nothing is bundled. Each engine is downloaded from its official source by a readable
  install script, only when you ask for it.

## Features

### Conversion and compression

- Video, audio and picture conversion to every format your FFmpeg build supports, with tuned presets for the
  common ones (MP4, MKV, MOV, WEBM, ProRes, DNxHR, FFV1, MXF broadcast formats, AV1, H.266, HEIC, AVIF, APE, MLP...).
- "Optimized compression" measures each video and suggests settings with an estimated size and time.
- GPU encoders (NVIDIA NVENC, AMD, Intel, Vulkan Video) and GPU upscaling models (AMD FSR 1/2/3, NVIDIA NIS,
  Anime4K, EWA Lanczos and more through libplacebo / Vulkan).
- NVIDIA RTX Video Super Resolution and RTX TrueHDR (SDR to HDR10) on RTX GPUs, and the NVIDIA OptiX denoiser.
- Loudness targets (streaming -16 LUFS, EBU R128, ATSC A/85), channel routing matrix, burned-in subtitles,
  timecode and metadata.
- Quality check after export (VMAF, PSNR, SSIM) with a plain-language verdict.
- Explorer right-click menu: convert a video or picture to a codec and resolution without opening the window.

The **new 4.1 interface** (navigation bar, midnight blue design) is one click away: Tools > "Switch to the new 4.1
interface". The classic interface stays the default.

<p align="center">
  <img src="docs/screenshots/main_modern.png" alt="New 4.1 interface with the navigation bar" width="100%">
</p>

### Restoration Studio

A dedicated window for old and damaged sources: VHS and analogue tape, DVD, Super 8, old film, anime, smartphone
and heavily compressed video. Choose the kind of source and a strength; the right treatments are ticked for you.
Drag the line in the preview to compare the original and the result on the same frame.

- FFmpeg treatments (no install needed): dust and scratches, damaged frames, compression artefacts, flicker, VHS
  defects, chromatic aberration, moire, two-pass stabilisation, banding, noise, colour correction, film grain.
- AI treatments (optional): face restoration (CodeFormer or GFPGAN), colorization of black and white films,
  RIFE frame interpolation x2.
- **Forge AutoPilot** analyses a video (noise, blur, compression, shake, colour, flicker, interlacing) and proposes
  the whole pipeline. It is also in the Explorer right-click menu.

<p align="center">
  <img src="docs/screenshots/restoration_studio.png" alt="Restoration Studio with the before / after preview" width="100%">
</p>

### Color Studio

- Color wheels (Lift, Gamma, Gain, Offset), saturation, contrast and temperature.
- RGB curves and HSL curves (hue, saturation and lightness of one colour range).
- LUT Studio: import a 3D LUT, or export the whole grade as a 64-point `.cube` for Resolve, Premiere or OBS.
- Colour management (Rec.709, sRGB, Display P3, Rec.2020, PQ, HLG), ACES, and any OpenColorIO config.
- Auto Color Match to a reference video or picture.
- Scopes: waveform in % or nits, RGB parade, vectorscope, histogram, false colour and gamut warning.
- Four grades (A to D) to compare side by side before the encode.
- HDR10+ and Dolby Vision tools (dovi_tool is bundled).

<p align="center">
  <img src="docs/screenshots/color_studio.png" alt="Color Studio with color wheels and waveform" width="100%">
</p>

### Audio Lab

- Graphic parametric EQ of up to 12 bands drawn over the file's own spectrum, with presets.
- Interactive spectrogram, phase analysis (goniometer, correlation, mono compatibility) and CLAP content
  classification with suggested treatments.
- Noise reduction (FFmpeg, RNNoise, DeepFilterNet), dereverberation (WPE), declip, declick, vinyl restoration,
  multiband compression and AudioSR super-resolution.
- AI upmix: Demucs separates the instruments, and FFmpeg Forge places them in 5.1, 7.1, 5.1.4 or 7.1.4.

<p align="center">
  <img src="docs/screenshots/audio_lab.png" alt="Audio Lab parametric EQ over the file spectrum" width="100%">
</p>

### Audio separation and multichannel remix (Demucs)

Tools > Audio separation splits a song or a soundtrack into 2, 4 or 6 stems (vocals, drums, bass, guitar, piano,
other). It can also place them straight into a **7.1** or **7.1.6** mix: vocals in the centre, bass to the LFE,
instruments across the front and the surrounds, ambience in the height channels. The 7.1.6 result is a 14-channel
WAV / MKV or one mono WAV per channel for a DAW. It is a channel-based bed, not Dolby Atmos objects.

<p align="center">
  <img src="docs/screenshots/demucs.png" alt="Demucs audio separation with the 7.1.6 remix" width="60%">
</p>

### Forge Pipeline Studio

A node editor that connects every engine of FFmpeg Forge into one graph: FFmpeg filters, deinterlacing, QTGMC,
SeedVR2, Restoration Studio, AI Denoiser, AI models, RIFE, Color Studio, Audio Lab, VapourSynth and Python nodes,
and encoders.

- Branches and several outputs from one decode.
- Condition nodes (resolution, frame rate, HDR, interlaced, codec, bitrate...) and Join nodes.
- FFmpeg nodes are merged into one pass; engine results are cached and reused while nothing upstream changes.
- Workflows are plain JSON (`.forgepipe`) that you can share. Five templates are included.
- Command line: `forge pipeline <file.forgepipe> <file...>`

<p align="center">
  <img src="docs/screenshots/pipeline_studio.png" alt="Forge Pipeline Studio node editor" width="100%">
</p>

### Forge Toolbox (50 tools)

One window, 50 tools that work on the files you add or on the queue:

| Group | Tools |
| --- | --- |
| Analyse and cut | Black bars, scene detection, split at scene changes, silent passages, duplicate frames |
| AI vision | Smart reframing, horizontal to vertical, face and licence plate blur, object tracking, background removal, chroma key, depth maps |
| 3D and VR | 2D to 3D (experimental), VR 180 / 360, SBS / Top-Bottom / anaglyph |
| Animations and pictures | Optimised GIF / WebP / APNG, stickers, contact sheets, thumbnails |
| Chapters and metadata | Smart chapters, chapter editor, metadata editor |
| Integrations | MediaInfo, MKVToolNix, ExifTool, VapourSynth, OpenImageIO, camera RAW |
| Professional export | OpenEXR, DPX / TIFF / PNG 16-bit sequences, editing proxies |
| Sync and editing | External audio sync, multi-camera sync, multitrack editor, transitions, keyframes, masks |
| Performance | AI model comparison, benchmark, resumable encoding, projects, cache management |
| Network and automation | Distributed encoding, LAN server, local REST API, Forge CLI, plugins, preset centre |
| Quality control | Technical report (HTML / JSON), broadcast compliance check (EBU R128, ATSC A/85, ARIB, OP-59) |

<p align="center">
  <img src="docs/screenshots/toolbox.png" alt="Forge Toolbox" width="100%">
</p>

### Also included

Timeline with frame-accurate In / Out points, side-by-side and curtain preview, scopes, lossless cut / merge /
crop, watch folders, an advanced queue (per-file settings, drag to reorder, pause / resume), DVD and Blu-ray
ripping, AviSynth scripts, subtitle tools, 32K PNG output, image sequences, a filter graph node view, and Ctrl+F
search across every setting and filter.

## Optional AI engines

The AI Model Manager (header button or Tools menu) lists every optional engine with its state and its licence.
**Install** opens the engine's plain-text install script in a console window; **Uninstall** deletes its files after
confirmation.

<p align="center">
  <img src="docs/screenshots/ai_models.png" alt="AI Model Manager" width="65%">
</p>

| Engine | Purpose | Licence |
| --- | --- | --- |
| AI runtime + AI Denoiser (SCUNet) | Python 3.12, PyTorch CUDA, ONNX Runtime; needed by most engines below | Apache-2.0 / BSD / MIT |
| SeedVR2 | Video restoration and upscale | Apache-2.0 |
| RazorNext | Temporal super-resolution | Apache-2.0 |
| VisionNext | Super-resolution | Apache-2.0 |
| OptiPulsar | Fast super-resolution x2 / x4 | Apache-2.0 |
| Kandinsky | AI upscaling | Apache-2.0 |
| LTX 2.5 Upscale (WanGP) | Video upscale | see WanGP |
| QTGMC | Deinterlacing (VapourSynth) | GPL / MIT |
| RIFE | Frame interpolation x2 (any Vulkan GPU) | MIT |
| Demucs | Audio separation and multichannel remix | MIT |
| Whisper | Transcription to `.srt` subtitles | MIT |
| CodeFormer | Face restoration | S-Lab License 1.0 (non-commercial use only) |
| GFPGAN v1.4 | Face restoration | Apache-2.0 |
| Colorization (ECCV16) | Black and white to colour | BSD-2-Clause |
| Real-ESRGAN | Restoration and upscale x4 | BSD-3-Clause |
| OpenColorIO | Colour management and ACES | BSD-3-Clause |
| HDR10+ tool | HDR10+ metadata | MIT |
| DeepFilterNet | Dialogue clean-up | MIT / Apache-2.0 |
| RNNoise models | Noise suppression (FFmpeg arnndn) | see the model repository |
| Dereverberation (WPE) | Removes room reverberation | MIT |
| AudioSR | Audio super-resolution to 48 kHz | MIT |
| CLAP | Audio content classification | Apache-2.0 |
| Vision tools | Reframing, blur, tracking, background removal, depth | Apache-2.0 / GPL-3.0 (RVM) |
| MediaInfo / OpenImageIO / RAW | Reports, EXR / DPX / TIFF pictures, camera RAW | BSD-2 / Apache-2.0 / MIT (LibRaw LGPL) |
| ExifTool | Picture and video metadata | Perl Artistic / GPL |

Most AI engines need an NVIDIA GPU with CUDA. The model weights download from their official sources on first use.
Check each licence before commercial use.

## Requirements

- Windows 10 or 11, 64-bit.
- .NET Framework 4.x (built into Windows).
- GPU features (FSR, NIS, libplacebo models) need a Vulkan driver. RTX Video and OptiX need an NVIDIA RTX GPU.
- Most AI engines need an NVIDIA GPU (CUDA) and several GB of disk space.

## Getting started

1. Download `FFmpegForge-4.1-Portable-Windows.rar` from the [latest release](../../releases/latest).
2. Check its SHA-256 against the value in the release notes (see below).
3. Extract it anywhere (for example `D:\FFmpegForge`) and run `FFmpegForge.exe`.
4. Drop files or folders into the window, choose Video, Audio or Image and the output format, then click
   **Convert**.

The first start reads every format of the bundled FFmpeg (a few seconds), then caches the list. Settings are kept
in the `Settings` folder. Delete `portable.txt` to keep them in `%APPDATA%\FFmpegForge` instead.

The executables are not code-signed. If SmartScreen warns you, click "More info" then "Run anyway", after checking
the SHA-256 of the archive.

## Security and integrity

- `SHA256SUMS.txt` in the package lists the SHA-256 of every file.
- The AI installers are plain-text `.bat` scripts in `installers\`. Read them before use. They download only from
  official sources (GitHub releases, PyPI, the PyTorch index, the model authors' pages) and check the SHA-256 of
  every release file they fetch directly.
- No telemetry, no analytics, no update check. Network access happens only when you install or use an optional
  engine. The local REST API and the LAN server are off by default and need a random access key.
- `SECURITY.md` describes what the program does and never does, where each binary comes from, and how to make a
  reproducible build.

To check the archive in PowerShell:

```powershell
Get-FileHash .\FFmpegForge-4.1-Portable-Windows.rar -Algorithm SHA256
```

## Building from source

The complete source code is in `Source\` (C# 5, .NET Framework 4.5, WinForms).

- **Windows, quick build:** run `Source\build.bat`. It uses the C# compiler that ships with Windows.
- **Reproducible build:** `Source\build.ps1` on Windows, or `Source/build.sh` on Linux / macOS (Roslyn, deterministic
  output). Two builds of the same source give a byte-identical `FFmpegForge.exe`.

## License

FFmpeg Forge is released under the **GNU General Public License v3.0** (`LICENSE-GPL-3.0.txt`).
Copyright (c) 2026 FFmpeg Forge contributors.

The licences and attributions of the bundled components (FFmpeg, dovi_tool, shaders, HRTF data, NVIDIA OptiX
runtime terms...) are in `THIRD-PARTY-NOTICES.txt`, `SHADER_LICENSES.txt`, `LICENSE-dovi_tool.txt`,
`LICENSE-OptiX.txt` and the `FFmpeg\` folder, and in the About window (click the logo).

FFmpeg is a trademark of Fabrice Bellard. NVIDIA, RTX, OptiX, AMD, FSR, Dolby Vision and the other names used
here are trademarks of their respective owners, used only to describe compatibility. FFmpeg Forge is not affiliated
with or endorsed by them.
