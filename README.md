# FFmpeg Forge 5.0

Convert, edit, restore and encode videos, audio and pictures on Windows, with FFmpeg and optional AI models. Free software under the GNU GPL v3.

![FFmpeg Forge 5.0: media, viewer, scopes, timeline, render queue and settings](docs/images/main-media.png)

**[Download the portable version](../../releases/latest)** (Windows 10 / 11, 64-bit). Nothing to install: extract the whole archive, then run `FFmpeg\FFmpegForge.exe`. FFmpeg 9.1 is included.

## What's new in 5.0

| | |
| --- | --- |
| [New interface](#the-new-interface) | five pages, one window |
| [Forge Studio](#forge-studio) | multitrack editing with live preview |
| [AutoPilot 3.0](#forge-autopilot-30) | drop a video, the rest is decided for you |
| [Restoration Studio 3.0](#forge-restoration-studio-30) | ten engines for tapes, films and DVDs |
| [HDR & Cinema Studio](#forge-hdr--cinema-studio) | HDR, scopes, film looks, DCP |
| [Smart Encode 2.0](#forge-smart-encode-20) | a maximum size, a maximum time, the best quality |
| [AI Benchmark](#forge-ai-benchmark) | which model is right for your computer |
| [GPU Engine 2.0](#forge-gpu-engine-20) | NVIDIA, AMD and Intel cards |
| [Render Manager](#forge-render-manager) | pause, resume, night, several computers |

Full list: [release notes](docs/RELEASE-NOTES-5.0.md).

## The new interface

258 formats, hardware encoding, filters, batch processing, Explorer right-click menu, watch folders, command line and REST API, in one window with five pages.

**MEDIA** (picture above): files, viewer with playback and In / Out points, scopes, timeline and settings. Tick files in the render queue, choose a workflow preset, press START RENDER.

**PROCESS:** every studio and tool.

![PROCESS page: studios and tools](docs/images/main-process.png)

**QC:** automatic control of a source or a finished file, next to its scopes.

![QC page: automatic control, viewer and scopes](docs/images/main-qc.png)

**OUTPUT:** destination, timecode, metadata and trim.

![OUTPUT page: destination, timecode, metadata and trim](docs/images/main-output.png)

**RENDER:** the queue and the activity log.

![RENDER page: queue with progress and activity log](docs/images/main-render.png)

## Forge Studio

Video and audio tracks, 30 effects per clip, transitions, history, and `.forgeproject` files. Panels can be moved or detached onto a second screen. Beginner, Advanced and Expert modes.

![Forge Studio: multitrack timeline, media, monitor and inspector](docs/images/forge-studio.png)

The effects of a clip are also a graph, and the monitor compares the original with the render:

![Forge Studio: effect graph and original / render comparison](docs/images/forge-studio-graph.png)

![Forge Studio: Colour workspace with scopes](docs/images/forge-studio-colour.png)

## Forge AutoPilot 3.0

Faces, texts, background and motion are treated separately. The AI model is chosen by content, damage and free video memory. The result is compared with the source: where the model invented something, the source comes back.

![AutoPilot 3.0: analysis, pipeline, scenes and estimates](docs/images/autopilot-3.png)

## Forge Restoration Studio 3.0

VHS Ultimate (PAL, SECAM, NTSC), Film Restore, Face Preserve, Chroma AI, Anti-Flicker, Motion Repair, Grain Match, DVD Remaster, Anti-Halo and Texture Recovery.

![Restoration Studio 3.0: a damaged film before and after](docs/images/restoration-studio-3.png)

## Forge HDR & Cinema Studio

HDR to SDR scene by scene, SDR to HDR10, HDR10+ metadata, film looks, and Digital Cinema Packages (2K or 4K, not encrypted).

![HDR and Cinema Studio: six scopes](docs/images/hdr-cinema-studio.png)

## Forge Smart Encode 2.0

"6 MB at most, less than 30 minutes, best quality": encoders are compared on your video, each scene gets its own quality, and the final file is checked.

![Smart Encode 2.0: bits per scene and decisions](docs/images/smart-encode-2.png)

## Forge AI Benchmark

Speed, fidelity, sharpness, stability, AI artefacts, video memory and energy, measured on your own video.

![AI Benchmark: comparison of the installed models](docs/images/ai-benchmark.png)

## Forge GPU Engine 2.0

Tests what works on your computer: CUDA, TensorRT, DirectML, OpenVINO, Vulkan, ONNX Runtime, zero-copy. The tiles follow the free video memory. ROCm is for Linux; on Windows, AMD cards use DirectML.

## Forge Render Manager

All renders in one list, several at once, with priorities and a night schedule. Interrupted renders continue after their finished stages.

![Render Manager](docs/images/render-manager.png)

## Requirements

- Windows 10 / 11, 64-bit, .NET Framework 4.x (built into Windows)
- For most AI models: an NVIDIA card. The upscalers also run on AMD and Intel cards through the GPU Engine.
- AI models are not included. They are installed on request, each under its own licence.

## Known limits of 5.0

- The new interface was tested in a Windows-compatible environment (Wine), not yet on a real Windows PC.
- CUDA, TensorRT, DirectML, hardware encoders, zero-copy and several cards were written without a card to test them on. They fall back to the processor when they fail. Please open an issue with your card model.
- Try a DCP on a cinema server before a screening.

## Build it yourself

- **Windows:** run `Source\build.bat`. It uses the C# compiler of the .NET Framework.
- **Linux:** `bash Source/build.sh` with the .NET SDK and `mono-devel`. The same sources and compiler give the same file, byte for byte.

FFmpeg goes into `bin\` next to `FFmpegForge.exe`; the portable version already has it.

## Licence

[GNU GPL v3](LICENSE). Components and models: [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). Security: [SECURITY.md](SECURITY.md).

Screenshots taken with the same program on a test computer without a graphics card. Demo pictures: NASA (portrait of Eileen Collins), NASA / ESA (Hubble), and CC0 photos from scikit-image.
