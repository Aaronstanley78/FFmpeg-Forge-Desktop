# FFmpeg Forge

**Convert anything into everything.**

FFmpeg Forge is a Windows video, audio and image converter built on FFmpeg. It gives you every format and encoder of
your FFmpeg build behind a clear interface, adds GPU upscaling and optional AI restoration, and converts files straight
from the Windows Explorer right-click menu.

Current version: **3.0.1.5**. Portable: nothing to install, nothing written to the registry unless you turn on the
Explorer menu.

![FFmpeg Forge main window](docs/images/main-window.png)

*Drop files or whole folders, pick VIDEO, AUDIO or IMAGE and the output format, and convert. FFmpeg Forge reads every
format and encoder of your FFmpeg build and suggests a better compression when a file allows it.*

## Features

### Conversion
- Every output format and encoder of the bundled FFmpeg 9.0.2, with tuned presets first.
- Video: H.264, H.265, H.266, AV1, VP9, Apple ProRes (422 Proxy to 4444 XQ), Avid DNxHR, FFV1 and more.
- Audio: MP3, AAC, FLAC, ALAC, WAV, Opus, AC-3 / E-AC-3, DTS, Monkey's Audio (.ape), MLP, DSD (DSF / DFF) and more.
- Images: PNG 8 / 16-bit, JPEG, WEBP, AVIF, HEIC, and every still-image type of FFmpeg.
- Batch conversion of files and whole folders; the originals are never overwritten.
- Trim, rotate, resize, frame rate, bitrate or quality, filter chain and advanced filtergraph.
- HDR and Dolby Vision handling (dovi_tool), SDR to HDR.
- Immersive audio: layouts up to 9.1.6 and 22.2, automatic upmix, spatial audio for headphones.
- DVD and Blu-ray ripping.

### Upscaling on the GPU
FSR 1, FSR 2 and FSR 3 (temporal), NVIDIA Image Scaling, Snapdragon GSR, Anime4K, EWA Lanczos Sharp, OptiScaler output
stage, and the classic scalers (xBR, hqx, Integer, Lanczos, Bicubic, Spline...). All are open-source implementations
run through FFmpeg's libplacebo filter (Vulkan).

### Optional AI engines
Installed on demand from FFmpeg Forge, with plain-text scripts in the `installers` folder that you can read first.
None of them is bundled.

![AI engines in the settings panel](docs/images/ai-engines.png)

- NVIDIA RTX Video (super resolution, TrueHDR) and NVIDIA OptiX denoiser
- SeedVR2 (3B, 7B and the 1.4B distilled model), LTX 2.5 Upscale, Kandinsky VSR
- AI Denoiser (SCUNet), RazorNext, VisionNext, OptiPulsar / FocusPulsar
- QTGMC deinterlacing

### Explorer right-click menu
Tick **Explorer right-click menu** in the DESTINATION section, then right-click any video or picture and choose
**Convert with FFmpeg Forge**:
1. a codec or format: H.264 / H.265 8 and 10-bit, H.266, ProRes 422 HQ / 4444 XQ, FFV1, PNG 8 / 16-bit, JPEG, AVIF,
   WEBP, HEIC, or Web & sharing presets;
2. a resolution: original, 720p, 1080p, 4K, 8K, 16K or 22K;
3. an upscaling model: FSR 1 / 2 / 3, NIS, SGSR, Anime4K, EWA Lanczos Sharp, Lanczos, Spline, Bicubic, Nearest, or
   SeedVR2 1.4B (AI restoration, up to 4K).

Processing runs on the GPU with no quality loss: H.264, H.265 and HEIC are lossless with NVIDIA NVENC; FFV1, PNG and
WEBP are lossless; formats with no lossless mode (ProRes, H.266, JPEG, AVIF) use their best quality; audio is lossless
(ALAC / FLAC). The menu is added for your Windows account only; the **Uninstall** entry at the bottom removes it.

<table>
  <tr>
    <td align="center" valign="top"><img src="docs/images/explorer-resolution.png" alt="Choosing the resolution" width="300"><br><sub>After the codec: the resolution</sub></td>
    <td align="center" valign="top"><img src="docs/images/explorer-models.png" alt="Choosing the upscaling model" width="390"><br><sub>Then the upscaling model; the export starts at once</sub></td>
  </tr>
</table>

### Preview
As soon as an export starts, a preview window shows the original on the left and the output on the right, with the
progress and the time left. Videos are refreshed about once per second of video; pictures show the result as soon as
it is written.

![Side-by-side preview](docs/images/preview.png)

## Requirements
- Windows 10 or 11, 64-bit, .NET Framework 4.x (built into Windows)
- GPU upscaling: a graphics driver with Vulkan 1.3
- Explorer menu encoding: NVIDIA NVENC, AMD AMF, Intel Quick Sync or Vulkan Video (lossless: NVIDIA NVENC)
- RTX Video, OptiX and the CUDA AI engines (SeedVR2...): an NVIDIA GPU

## Getting started
1. Download `FFmpegForge-<version>-Portable-Windows.zip` (or `.rar`) from the Releases page.
2. Extract the whole folder anywhere (for example `C:\FFmpeg`) and run `FFmpegForge.exe`.
3. Drop files or folders into the window, choose VIDEO, AUDIO or IMAGE and the output format, then click CONVERT.

In portable mode all settings stay in the `Settings` folder; delete `portable.txt` to keep them in
`%APPDATA%\FFmpegForge` instead.

The executables are not code-signed. If SmartScreen warns you, choose "More info" then "Run anyway". Each release lists
the SHA-256 of every file in `SHA256SUMS.txt`.

## Building from source
The build is deterministic: the same sources and the same compiler give a byte-identical `FFmpegForge.exe`.

- Windows: run `build.bat`.
- Linux / macOS: run `./build.sh [output.exe]`. It needs the Roslyn compiler from the .NET SDK (`dotnet-sdk-8.0`) and
  the .NET Framework 4.5 reference assemblies from Mono (`mono-devel`).
- The NVIDIA helpers (`ForgeRTX.exe`, `ForgeOptiX.exe`) are built with MinGW-w64: see `build-helpers.sh`,
  `rtxhelper` and `optixhelper`.

The release package adds FFmpeg 9.0.2 (gyan.dev full build) in `bin`, dovi_tool and the built helpers.

## Repository layout
| Path | Content |
| --- | --- |
| `src/` | C# source (WinForms, .NET Framework 4.5) |
| `shaders/` | GLSL scaling shaders (FSR, NIS, SGSR, Anime4K, OptiScaler) embedded in the executable |
| `aidenoise/`, `qtgmc/` | Python helpers of the optional AI engines, embedded in the executable |
| `installers/` | plain-text install scripts of the optional engines |
| `rtxhelper/`, `optixhelper/`, `helpers-res/` | NVIDIA RTX Video and OptiX helpers (C / C++) |
| `art/` | interface artwork |
| `docs/images/` | screenshots used in this README |
| `build.*` | build scripts and compiler options |
| `SECURITY.md` | what the program does on your computer |
| `USER-GUIDE.txt` | how to use the main window |
| `CHANGELOG.txt` | changes, newest first |

## Security
FFmpeg Forge is not obfuscated, not packed, collects no data and does not run in the background. `SECURITY.md` lists
everything it does on your computer: files, the registry keys of the optional Explorer menu, the network downloads of
the optional engines and the processes it starts.

## License
FFmpeg Forge is released under the GNU General Public License v3 (`LICENSE`).

Third-party components keep their own licences and attributions: see `THIRD-PARTY-NOTICES.txt`,
`SHADER_LICENSES.txt`, `LICENSE-dovi_tool.txt` and `LICENSE-OptiX.txt`, also listed in the About window (click the
logo at the top left). FFmpeg 9.0.2 (gyan.dev full build) is GPL v3, dovi_tool is MIT, the FSR / NIS / SGSR shaders
are MIT / BSD. The optional engines and models are downloaded under their own licences. All trademarks belong to their
owners and are used only to name the technologies FFmpeg Forge works with.
