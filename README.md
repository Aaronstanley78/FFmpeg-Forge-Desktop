<p align="center">
  <img src="docs/images/banner.png" alt="FFmpeg Forge 4.2" width="100%">
</p>

<p align="center">
  <b>A portable media studio for Windows, built on FFmpeg.</b><br>
  Convert, compress, restore, grade, mix and automate video, audio and pictures from one window.
</p>

<p align="center">
  <a href="../../releases/latest"><b>Download the latest release</b></a> &nbsp;|&nbsp;
  <a href="#whats-new-in-42">What's new</a> &nbsp;|&nbsp;
  <a href="#features">Features</a> &nbsp;|&nbsp;
  <a href="#optional-ai-engines">AI engines</a> &nbsp;|&nbsp;
  <a href="#security-and-integrity">Security</a> &nbsp;|&nbsp;
  <a href="#building-from-source">Build</a> &nbsp;|&nbsp;
  <a href="#license">License</a>
</p>

---

<p align="center">
  <img src="docs/images/main-modern.png" alt="FFmpeg Forge 4.2 main window" width="100%">
</p>

<p align="center"><sub>The screenshots come from a test build of the interface. The FFmpeg version shown in the header and the
"SSIM score" shown in the Encoding Lab come from that test environment (its FFmpeg has no libvmaf); the Windows
packages ship FFmpeg 9.1 and score with VMAF.</sub></p>

## Overview

FFmpeg Forge is a desktop front end for FFmpeg. You drop files or folders into the window, pick a format, and
click Convert. When you need more, the same window opens into a full toolset: smart encoding, an encoding lab,
restoration, colour grading, an audio lab, a node-based pipeline editor, a toolbox of 50 tools, quality control and
optional AI engines.

- **Portable.** Nothing to install, nothing written to the registry. Copy the folder to a USB stick or another PC
  and run `FFmpegForge.exe`.
- **FFmpeg included.** FFmpeg 9.1 (`ffmpeg`, `ffprobe`, `ffplay`) is in `bin\`. Every format and filter of that
  build is read at first start and offered in the interface.
- **Two packages.** Windows x64, and Windows 11 on ARM (native ARM64 build of the program, FFmpeg, libmpv and the
  process engine).
- **Originals stay safe.** Files are written next to the source or into a folder you choose. An existing name
  becomes `name (2).mp4`.
- **Optional AI engines.** Nothing is bundled. Each engine is downloaded from its official source, only when you
  ask for it, and every file fetched directly is checked against its SHA-256.

## What's new in 4.2

| Feature | In short |
| --- | --- |
| Forge Smart Encode | Finds the codec and quality value that reach a VMAF score or a file size, measured on samples of your video |
| Forge Encoding Lab | Codec comparison, optimal CRF, rate / quality curves, CPU / GPU speed, grain analysis, defect maps, HTML report |
| Forge AutoPilot 2.0 | Cuts the video into scenes and gives each scene only the treatment it needs, then Smart Encode |
| LoRAs for videos | Applies LTX-2 LoRA files during the encode (LTX-2 video model through WanGP) |
| Restoration Studio 2.0 | Smart deinterlacing, auto IVTC, frame repair, chroma shift repair, film gate stabilisation, grain reconstruction, AI deblur, scene-adaptive restoration, face tracking and more |
| New AI models | HAT, DAT, SwinIR, BasicVSR++, RealBasicVSR, FILM, GMFSS, SAM 2, ProPainter, LaMa, BiRefNet, Depth Anything V2 |
| Process engine in Rust | `forge-engine.exe` runs FFmpeg and the AI engines; cancelling stops every child process |
| Download a video | YouTube and other sites through yt-dlp, exact custom resolution, any codec; also as `ForgeDownloader.exe` |
| Forge Player | libmpv player with HDR, WASAPI exclusive mode, equalizer, online TV and web radio |
| FFmpeg 9.1, ARM64 | FFmpeg 9.1 in both packages, and a native Windows on ARM package |

The full list is in [RELEASE_NOTES.md](RELEASE_NOTES.md) and [CHANGELOG.txt](CHANGELOG.txt).

### Forge Smart Encode

Smart Encode (VIDEO SETTINGS) chooses the encoder settings for you before the export. Representative samples of the
video, made with your filters, size and frame rate, are encoded losslessly, then encoded again at several quality
values and scored with VMAF (libvmaf, built into the included FFmpeg). A search converges in 3 to 6 tests per codec.

- **Targets:** a VMAF score (the smallest file that still reaches it), a file size (the best picture that fits,
  audio counted), or best quality / size (VMAF 95).
- **Codecs:** H.264, HEVC 10-bit, AV1 10-bit (SVT-AV1), VVC when the FFmpeg build has it, and NVIDIA NVENC H.264 /
  HEVC / AV1 when the GPU is present. Only the chosen codec is tuned, or every codec the container accepts.
- **Transparent:** the log lists every measured point, the chosen setting, and after the export the real size of
  the video stream against the estimate.

<p align="center">
  <img src="docs/images/smart-encode.png" alt="Smart Encode in VIDEO SETTINGS" width="45%">
</p>

### Forge Encoding Lab

A laboratory for quality enthusiasts, working on your own video (left bar > Encoding Lab). Everything is measured,
nothing is simulated.

- Codec comparison at a VMAF or size target: estimated size and score of each codec, the best one in green.
- The optimal quality value of each codec (CRF / CQ / QP search) and the rate / quality curve of every point.
- CPU / GPU comparison with the encoding speed measured on the samples.
- Grain analysis, with the AV1 film-grain option for grainy sources.
- Quality across the video: the score of each part and the frame-by-frame curve.
- Compression defect map: the weakest frame of each codec, with a heat map of the difference with the source.
- HTML comparison report with the tables, charts and defect maps in one file.
- "Use the best in the conversion" selects that codec and the same Smart Encode target in the main window.

<p align="center">
  <img src="docs/images/encoding-lab.png" alt="Encoding Lab: codec comparison and rate / quality curves" width="100%">
</p>

<p align="center">
  <img src="docs/images/encoding-lab-defects.png" alt="Encoding Lab: quality across the video and compression defect map" width="49%">
  <img src="docs/images/encoding-lab-report.png" alt="Encoding Lab HTML report" width="49%">
</p>

### Forge AutoPilot 2.0

Processing becomes smart for each scene, not only for the whole file (left bar > AutoPilot).

1. The video is cut into its scenes (FFmpeg scene detection, scenes of 1 s or more).
2. Each scene is measured: noise (Immerkaer sigma on grey frames, so camera motion does not count as noise), blur
   and compression artefacts.
3. Each scene gets only what it needs:

   | Diagnosis | Treatment |
   | --- | --- |
   | High noise | AI Denoiser (if installed), otherwise FFmpeg denoise |
   | Blurry picture | SeedVR2 restoration at the same size (if installed), otherwise FFmpeg sharpen |
   | Compression artefacts | FFmpeg deblock |
   | Clean picture | No filter |

4. The scenes are put back together frame-exactly in one lossless pass (AI scenes are processed one by one and laid
   over their own frames), then Smart Encode picks the codec and quality of the final MKV / MP4.

Every treatment can be changed in the window before the processing.

<p align="center">
  <img src="docs/images/autopilot-2.png" alt="Forge AutoPilot 2.0: scene timeline, plan and scene table" width="100%">
</p>

### LoRAs for videos

A LoRAs section in VIDEO SETTINGS (and IMAGE SETTINGS) applies LoRA files made for Lightricks' LTX-2 video model
(LTX-2, LTX-2.3, LTX-2.5), for example video enhancer and restoration LoRAs, while the video is encoded. The source
guides an LTX-2 video-to-video generation run by WanGP with the LoRAs at their weights; long videos are processed in
overlapping windows. Each file is checked before the encode: a file that is not a LoRA, or a LoRA for another model
(Wan, Flux, HunyuanVideo, Stable Diffusion, Qwen-Image), is refused with the reason. LoRA files are not included.

<p align="center">
  <img src="docs/images/loras.png" alt="LoRAs section in VIDEO SETTINGS" width="45%">
</p>

## Features

### Conversion and compression

- Video, audio and picture conversion to every format your FFmpeg build supports, with tuned presets for the
  common ones (MP4, MKV, MOV, WEBM, ProRes, DNxHR, FFV1, MXF broadcast formats, AV1, H.266, HEIC, AVIF, APE, MLP...).
- Smart Encode (above) and "Optimized compression", which suggests settings with an estimated size and time.
- GPU encoders (NVIDIA NVENC, AMD, Intel, Vulkan Video) and GPU upscaling models (AMD FSR 1/2/3, NVIDIA NIS,
  Anime4K, EWA Lanczos and more through libplacebo / Vulkan).
- NVIDIA RTX Video Super Resolution and RTX TrueHDR (SDR to HDR10) on RTX GPUs, and the NVIDIA OptiX denoiser.
- Loudness targets (streaming -16 LUFS, EBU R128, ATSC A/85), channel routing matrix, burned-in subtitles,
  timecode and metadata.
- Quality check after export (VMAF, PSNR, SSIM) with a plain-language verdict.
- Explorer right-click menu: convert a video or picture to a codec and resolution without opening the window.

The classic interface is one click away (Tools > "Switch to the classic interface"):

<p align="center">
  <img src="docs/images/main-classic.png" alt="Classic interface" width="100%">
</p>

### Restoration Studio 2.0

A dedicated window for old and damaged sources: VHS and analogue tape, DVD, Super 8, old film, anime, smartphone
and heavily compressed video. Each video is measured first; choose the kind of source and a strength and the right
treatments are ticked for you. Drag the line in the preview to compare the original and the result.

- **Measured, then treated:** smart deinterlacing (progressive, interlaced, telecine or mixed), auto IVTC, frame
  repair (spots and whole damaged frames), temporal deflicker, chroma shift repair, film gate stabilisation, grain
  reconstruction, duplicate frame repair, scene-adaptive restoration.
- **FFmpeg treatments:** dust and scratches, compression artefacts, VHS defects, chromatic aberration, moire,
  stabilisation, banding, noise, colour correction.
- **AI treatments (optional):** face restoration (CodeFormer or GFPGAN) with face tracking, AI deblur (Restormer),
  temporal consistency, colorization, frame interpolation x2 (RIFE, FILM or GMFSS).

<p align="center">
  <img src="docs/images/restoration-studio.png" alt="Restoration Studio 2.0 with the before / after preview" width="100%">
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
  <img src="docs/images/color-studio.png" alt="Color Studio with color wheels and waveform" width="100%">
</p>

### Audio Lab

- Graphic parametric EQ of up to 12 bands drawn over the file's own spectrum, with presets.
- Interactive spectrogram, phase analysis (goniometer, correlation, mono compatibility) and CLAP content
  classification with suggested treatments.
- Noise reduction (FFmpeg, RNNoise, DeepFilterNet), dereverberation (WPE), declip, declick, vinyl restoration,
  multiband compression and AudioSR super-resolution.
- AI upmix: Demucs separates the instruments, and FFmpeg Forge places them in 5.1, 7.1, 5.1.4 or 7.1.4.

<p align="center">
  <img src="docs/images/audio-lab.png" alt="Audio Lab parametric EQ over the file spectrum" width="100%">
</p>

### Audio separation and multichannel remix (Demucs)

Tools > Audio separation splits a song or a soundtrack into 2, 4 or 6 stems (vocals, drums, bass, guitar, piano,
other). It can also place them straight into a **7.1** or **7.1.6** mix: vocals in the centre, bass to the LFE,
instruments across the front and the surrounds, ambience in the height channels. It is a channel-based bed, not
Dolby Atmos objects.

<p align="center">
  <img src="docs/images/demucs.png" alt="Demucs audio separation with the 7.1.6 remix" width="60%">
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
  <img src="docs/images/pipeline-studio.png" alt="Forge Pipeline Studio node editor" width="100%">
</p>

### Forge Toolbox (50 tools)

One window, 50 tools that work on the files you add or on the queue:

| Group | Tools |
| --- | --- |
| Analyse and cut | Black bars, scene detection, split at scene changes, silent passages, duplicate frames |
| AI vision | Smart reframing, horizontal to vertical, face and licence plate blur, object tracking and removal (SAM 2, ProPainter, LaMa), background removal (BiRefNet), chroma key, depth maps |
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
  <img src="docs/images/toolbox.png" alt="Forge Toolbox" width="100%">
</p>

### Also included

Download a video (YouTube and other sites through yt-dlp, also as `ForgeDownloader.exe`), Forge Player (libmpv),
audio input recording, timeline with frame-accurate In / Out points, side-by-side and curtain preview, scopes,
lossless cut / merge / crop, watch folders, an advanced queue, DVD and Blu-ray ripping, AviSynth scripts, subtitle
tools, 32K PNG output, image sequences, a filter graph node view, and Ctrl+F search across every setting and filter.

Download only videos you own or have the right to download. The terms of YouTube and of other sites may forbid
downloading.

## Optional AI engines

The AI Model Manager (left bar > AI Models) lists every optional engine with its state and its licence.
**Install** installs it (most models inside the program, in a window that shows every step and checks every file
against its SHA-256; the larger engines through a plain-text install script); **Uninstall** deletes its files after
confirmation.

<p align="center">
  <img src="docs/images/ai-models.png" alt="AI Model Manager" width="65%">
</p>

| Engine | Purpose | Licence |
| --- | --- | --- |
| AI runtime + AI Denoiser (SCUNet) | Python, PyTorch CUDA, ONNX Runtime; needed by most engines below | Apache-2.0 / BSD / MIT |
| SeedVR2 | Video restoration and upscale | Apache-2.0 |
| RazorNext, VisionNext, OptiPulsar, Kandinsky | Super-resolution | Apache-2.0 |
| LTX 2.5 Upscale and LoRAs (WanGP) | Generative upscale, LTX-2 LoRAs | WanGP Community License, LTX-2 Community License |
| HAT, DAT, SwinIR | Picture and frame upscaling | Apache-2.0 |
| BasicVSR++, RealBasicVSR | Temporal video restoration and upscale | Apache-2.0 |
| RIFE, FILM, GMFSS Fortuna | Frame interpolation x2 | MIT / Apache-2.0 / MIT |
| SAM 2, ProPainter, LaMa | Object tracking and removal | Apache-2.0 / S-Lab 1.0 (non-commercial) / Apache-2.0 |
| BiRefNet, Depth Anything V2 | Background removal, depth maps | MIT / Apache-2.0 (Small), CC-BY-NC-4.0 (Base / Large) |
| Restormer | Motion deblurring | MIT |
| CodeFormer, GFPGAN v1.4 | Face restoration | S-Lab 1.0 (non-commercial) / Apache-2.0 |
| Colorization (ECCV16), Real-ESRGAN | Colorization, restoration x4 | BSD-2 / BSD-3 |
| QTGMC | Deinterlacing (VapourSynth) | GPL / MIT |
| Demucs, Whisper | Audio separation, transcription to `.srt` | MIT |
| DeepFilterNet, RNNoise, WPE, AudioSR, CLAP | Audio clean-up, super-resolution, classification | MIT / Apache-2.0 |
| OpenColorIO, HDR10+ tool | Colour management, HDR10+ metadata | BSD-3 / MIT |

Most AI engines need an NVIDIA GPU with CUDA. The model weights download from their official sources. Check each
licence before commercial use.

## Requirements

- **x64 package:** Windows 10 (1809 or later) or Windows 11, 64-bit, .NET Framework 4.5 or later (built into Windows).
- **ARM64 package:** Windows 11 on ARM, .NET Framework 4.8.1 (part of Windows 11). The NVIDIA engines are x64 only.
- GPU features (FSR, NIS, libplacebo models) need a Vulkan driver. RTX Video and OptiX need an NVIDIA RTX GPU.
- Most AI engines need an NVIDIA GPU (CUDA) and several GB of disk space.

## Getting started

1. Download `FFmpegForge-4.2-Portable-Windows-x64.rar` (or `-ARM64.rar`) from the [latest release](../../releases/latest).
2. Check its SHA-256 against the value in the release notes.
3. Extract it anywhere (for example `D:\FFmpegForge`) and run `FFmpegForge.exe`.
4. Drop files or folders into the window, choose Video, Audio or Image and the output format, then click **Convert**.

The first start reads every format of the bundled FFmpeg (a few seconds), then caches the list. Settings are kept
in the `Settings` folder. Delete `portable.txt` to keep them in `%APPDATA%\FFmpegForge` instead.

The executables are not code-signed. If SmartScreen warns you, click "More info" then "Run anyway", after checking
the SHA-256 of the archive.

## Security and integrity

- `SHA256SUMS.txt` in each package lists the SHA-256 of every file.
- Installers are plain-text `.bat` scripts in `installers\`; the in-app installers download only from official
  sources (GitHub releases, PyPI, the model authors' pages) and check the SHA-256 of every file they fetch directly.
- No telemetry, no analytics, no update check. Network access happens only when you install or use an optional
  engine, download a video or open an online stream. The local REST API and the LAN server are off by default and
  need a random access key.
- [SECURITY.md](SECURITY.md) describes what the program does and never does, where each binary comes from, every
  network address it may contact, and how to make a reproducible build.

To check an archive in PowerShell:

```powershell
Get-FileHash .\FFmpegForge-4.2-Portable-Windows-x64.rar -Algorithm SHA256
```

## Building from source

This repository holds the complete source code (C# 5, .NET Framework 4.5, WinForms; the process engine in Rust).

| Part | Build |
| --- | --- |
| `FFmpegForge.exe`, `ForgeDownloader.exe` | `build.bat` (C# compiler that ships with Windows), or `build.ps1` / `build.sh` (Roslyn, deterministic: two builds give byte-identical files) |
| `forge-engine.exe` | `engine/build_engine.bat` or `engine/build_engine.sh` (Rust standard library only, byte-identical rebuilds) |
| `ForgeRTX.exe`, `ForgeOptiX.exe` | `build-helpers.sh` (MinGW); the OptiX headers are not included, see `optixhelper/README.txt` |

The user guide is in [USER-GUIDE.txt](USER-GUIDE.txt), the history in [CHANGELOG.txt](CHANGELOG.txt).

## License

FFmpeg Forge is released under the **GNU General Public License v3.0** ([LICENSE](LICENSE)).
Copyright (c) 2026 FFmpeg Forge contributors.

The licences and attributions of the bundled components (FFmpeg, libmpv, dovi_tool, shaders, HRTF data, NVIDIA
OptiX runtime terms...) are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt), [SHADER_LICENSES.txt](SHADER_LICENSES.txt),
[LICENSE-dovi_tool.txt](LICENSE-dovi_tool.txt), [LICENSE-OptiX.txt](LICENSE-OptiX.txt), and in the About window.

FFmpeg is a trademark of Fabrice Bellard. NVIDIA, RTX, OptiX, AMD, FSR, Dolby Vision, YouTube and the other names
used here are trademarks of their respective owners, used only to describe compatibility. FFmpeg Forge is not
affiliated with or endorsed by them.
