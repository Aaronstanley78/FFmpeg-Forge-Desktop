# FFmpeg Forge 2027.0

Convert, edit, restore and enlarge videos, sound and pictures, with FFmpeg and optional AI models. For Windows 10 and 11. Free software under the GNU GPL v3.

![A tour of FFmpeg Forge: the five pages, then a render](docs/images/tour.gif)

**[Download the portable version for Windows](../../releases/latest)** (64-bit, one RAR file, FFmpeg included). Extract it with WinRAR or 7-Zip, then run `FFmpeg\FFmpegForge.exe`. There is nothing to install.

## Contents

| | |
| --- | --- |
| [What you can do](#what-you-can-do) | the program in ten lines |
| [New in 2027.0](#new-in-20270) | 664 AI models, Stem Studio, new Atmos placement |
| [The window](#the-window) | the five pages |
| [Explorer menu](#explorer-menu) | convert with a right-click |
| [AI models](#ai-models) | enlarge and repair |
| [The studios](#the-studios) | editing, restoration, HDR, encoding |
| [Sound](#sound) | separation, Atmos, Audio Lab |
| [All the other tools](#all-the-other-tools) | the complete list |
| [Command line](#command-line) | for scripts |
| [Requirements](#requirements) and [known limits](#known-limits) | before you start |
| [What is in this repository](#what-is-in-this-repository) and [build it yourself](#build-it-yourself) | for developers |

## What you can do

- **Convert** to 274 formats: videos, sound and pictures, one file or a whole folder.
- **Encode with your graphics card** (NVIDIA, AMD, Intel) or with the processor.
- **Enlarge and repair** videos and pictures with AI models.
- **Restore** VHS tapes, DVDs and old films.
- **Edit** on several video and audio tracks.
- **Separate** the voices and instruments of a song.
- **Mix in 7.1 or 7.1.6** for Dolby Atmos.
- **Prepare HDR and cinema files.**
- **Check** a file before you deliver it.
- **Automate** with the Explorer menu, watch folders, the command line or a REST API.

Your original files are not overwritten, unless you tick "Overwrite existing files".

## New in 2027.0

### 664 AI models from OpenModelDB

The enlargement and repair models of [openmodeldb.info](https://openmodeldb.info/), for videos and pictures. Search, click, convert:

![Choosing an OpenModelDB model in the Convert window](docs/images/openmodeldb.gif)

This is the result of that conversion, made by the program:

![The same picture before and after an OpenModelDB model](docs/images/openmodeldb-before-after.gif)

- **From Explorer:** right-click > FFmpeg Forge > 664 AI models (OpenModelDB).
- **From the main window:** PROCESS > OpenModelDB. This window shows the author, the licence and the description of each model.
- **Nothing to download in advance.** Each model is downloaded and checked when you first use it. All of them together would take about 40 GB.
- **Licences differ.** About 4 models out of 10 are for non-commercial use only. The licence is shown before you choose.

![The OpenModelDB window: search, filters and details of a model](docs/images/openmodeldb.png)

**[See the full list of models](docs/MODELS.md)**

### Stem Studio

Separates a song into voices and instruments. Listen while it works, press **S** (solo) or **M** (mute) on any track, then export the stems.

![Stem Studio: separation, playback, solo on the drums and on the synth](docs/images/stem-studio.gif)

*The separation is sped up nine times: this test computer has no graphics card.*

| Model | Separates | Download |
| --- | --- | --- |
| BS-RoFormer (viperx) | Vocals and instrumental | 639 MB |
| BS-RoFormer (aufr33) | Male and female voices | 527 MB |
| BS-RoFormer (ZFTurbo / MVSep) | Up to 53 stems: drums, bass, guitar, synth, piano, strings... | 1.37 GB |

### New Dolby Atmos 7.1.6 placement

In the Demucs remix, the voice is further forward. Behind it come the synth, the strings, the guitar, the piano, then the rest of the music. Drums and bass stay just behind the voice.

[Release notes of 2027.0](docs/RELEASE-NOTES-2027.0.md)

## The window

One window, five pages. The settings stay on the right.

**MEDIA:** your files, a viewer with In and Out points, scopes, a timeline and the render queue. Tick the files, choose a preset, press START RENDER.

![MEDIA page: files, viewer, scopes, timeline, render queue and settings](docs/images/main-media.png)

**PROCESS:** every studio and tool.

![PROCESS page: studios and tools](docs/images/main-process.png)

**QC:** automatic control of a source or a finished file. It looks for decoding errors, black or frozen passages, interlacing, silence, loudness and true peak.

![QC page: automatic control, viewer and scopes](docs/images/main-qc.png)

**OUTPUT:** destination folder, timecode, metadata and trim.

![OUTPUT page: destination, timecode, metadata and trim](docs/images/main-output.png)

**RENDER:** the queue and the activity log.

![RENDER page: queue with progress and activity log](docs/images/main-render.png)

## Explorer menu

Right-click files in Windows Explorer, then **FFmpeg Forge**. On Windows 11 it is under **Show more options**. Turn it on once on the OUTPUT page.

| Files | Entries |
| --- | --- |
| Videos | Convert, Same as last time, To MP4, To MP3, Enlarge or repair with AI, 664 AI models, Stem Studio, AutoPilot |
| Pictures | Convert, Same as last time, To JPEG, To PNG, Enlarge or repair with AI, 664 AI models |
| Sound | Convert, Same as last time, To MP3, To FLAC, Stem Studio, Surround remix 7.1 / Dolby Atmos |

**Convert** asks everything in one window: format, size and enhancement.

![Convert window: format, size and enhancement](docs/images/explorer-convert.png)

All the selected files share one progress window:

![Progress window with one card per file](docs/images/explorer-progress.png)

## AI models

Three models are included and work right away, on NVIDIA, AMD and Intel cards (DirectX 12) or on the processor.

**WinkyUpscaler 2**, by [Luca Castelli](https://github.com/zyromay/WinkyUpscaler-2) (Apache-2.0). Sharp and natural. Detailed for the best picture, Fast for videos.

![The same picture before and after WinkyUpscaler 2](docs/images/winky-before-after.gif)

**Steppe 2.1**, by [TensorForger](https://github.com/TensorForger/ComfyUI-Steppe) (MIT). Redraws natural detail such as fur, skin and fabric. Small text and small faces can change.

![The same picture before and after Steppe 2.1](docs/images/steppe-before-after.gif)

**MIRNet-v2**, by [Syed Waqas Zamir and co-authors](https://github.com/swz30/MIRNetv2). Smooths and cleans, and can remove camera noise at the same size. **Non-commercial use only.**

![The same picture before and after MIRNet-v2](docs/images/mirnet-before-after.gif)

The others are installed on request, from **AI models** or at their first use:

| For | Models |
| --- | --- |
| Rebuilding detail | SeedVR2 (1.4B, 3B, 7B, 7B Sharp), Kandinsky ImageSR 2.0, FlashVSR 1.1, ReCaVSR, VOSR 2.0, LTX 2.5 CQ Enhancer |
| Enlarging | 664 OpenModelDB models, HEART, Real-ESRGAN, HAT, DAT, SwinIR, BasicVSR++ |
| NVIDIA RTX cards | RTX Video Super Resolution, RTX TrueHDR, DLSS, OptiX Denoiser |
| Noise, blur and colour | SCUNet, Restormer, UniMotionDeblur, Colorization ECCV16 |
| Faces and objects | GFPGAN, CodeFormer, ProPainter, LaMa |
| Smooth motion | RIFE, FILM, GMFSS Fortuna |
| Masks and depth | SAM 2, BiRefNet, Robust Video Matting, Depth Anything V2, MoGe-2 |
| Sound | Stem Studio models, Demucs, AudioSR, DeepFilterNet, RNNoise, Whisper, CLAP |

Downloads show the file, the percentage, the speed and the time left:

![Download of a model in the Explorer window](docs/images/model-download.png)

You can also add your own models in the Python / ONNX AI section.

## The studios

### Forge Studio

A multitrack editor with live preview: video and audio tracks, 30 effects per clip, transitions, history and `.forgeproject` files. Panels can move to a second screen. Beginner, Advanced and Expert modes.

![Forge Studio: playback, effects of a clip, original and render comparison](docs/images/forge-studio.gif)

The effects of a clip are also a graph:

![Forge Studio: effect graph and original / render comparison](docs/images/forge-studio-graph.png)

And there is a workspace for colour, with scopes:

![Forge Studio: Colour workspace with scopes](docs/images/forge-studio-colour.png)

### AutoPilot 3.0

Drop a video, and AutoPilot analyses it and proposes the treatment. Faces, texts, background and motion are treated separately. The result is compared with the source: where the model invented something, the source comes back.

![AutoPilot 3.0: analysis, pipeline, scenes and estimates](docs/images/autopilot-3.png)

### Restoration Studio 3.0

Ten engines for tapes, films and DVDs: VHS Ultimate (PAL, SECAM, NTSC), Film Restore, Face Preserve, Chroma AI, Anti-Flicker, Motion Repair, Grain Match, DVD Remaster, Anti-Halo and Texture Recovery.

![Restoration Studio 3.0: a damaged film before and after](docs/images/restoration-studio-3.png)

### HDR & Cinema Studio

HDR to SDR scene by scene, SDR to HDR10, HDR10+ metadata, film looks, six scopes, and Digital Cinema Packages (2K or 4K, not encrypted).

![HDR and Cinema Studio: six scopes](docs/images/hdr-cinema-studio.png)

### Smart Encode 2.0

"6 MB at most, less than 30 minutes, best quality": the encoders are compared on your video, each scene gets its own quality, and the final file is checked.

![Smart Encode 2.0: bits per scene and decisions](docs/images/smart-encode-2.png)

### AI Benchmark

Which model suits your computer? It measures speed, fidelity, sharpness, stability, artefacts, video memory and energy on your own video.

![AI Benchmark: comparison of the installed models](docs/images/ai-benchmark.png)

### GPU Engine 2.0

Tests what works on your computer: CUDA, TensorRT, DirectML, OpenVINO, Vulkan and ONNX Runtime. The size of the tiles follows the free video memory.

### Render Manager

All the renders in one list, several at once, with priorities, a night schedule and other computers of your network. Pause, cancel or remove any of them. Interrupted renders continue after their finished stages.

![Render Manager](docs/images/render-manager.png)

## Sound

- **Stem Studio and Demucs:** separate a song, then listen, export or remix it.
- **Dolby Atmos 7.1.6 remix:** written as an ADM Broadcast Wave, the exchange format of Atmos tools. It is a master: the streaming and Blu-ray formats are made from it with Dolby's own encoder.
- **Immersive upmix:** from stereo up to 7.1.4, 9.1.6 or 22.2, and a 3D version for headphones.
- **Audio Lab:** noise, reverb, clipping, clicks, vinyl, equaliser, compressor, spectrogram and phase.
- **Whisper:** speech to subtitles.
- **Channel routing** and an **audio recorder**.

## All the other tools

| Tool | What it does |
| --- | --- |
| Lossless cut, merge, crop | Without encoding again |
| In and Out points | Precise trimming window |
| Multitrack editor | The editor of version 4 |
| Pipeline Studio | A node editor for FFmpeg filters, AI models and scripts |
| Filter graph | The filters as nodes |
| Subtitles | Extract, convert, burn |
| Toolbox | 50 small tools: chroma key, masks, chapters, metadata, servers, plugins... |
| VHS SECAM 4K, DVD to 1080p | Ready-made restorations |
| Color Studio | Wheels, curves, LUTs, ACES and OpenColorIO, up to 4 grades to compare |
| HDR10+ and Dolby Vision | Dynamic metadata |
| Encoding Lab | Compares codecs, with VMAF curves |
| Rip a DVD / Blu-ray | Discs without protection |
| Download a video | YouTube and other sites, with yt-dlp |
| Watch folders | New files are converted by themselves |
| Projects | Save and open, with automatic saving |
| Forge Player | Plays files, playlists, web radio and TV channels |
| FFmpeg command | Shows the command of the current settings |

For enlarging without AI: FSR 1, 2 and 3, NIS, SGSR, Anime4K, EWA Lanczos and the Forge HQ engines.

## Command line

`forge.cmd`, next to the program, runs without a window:

```
forge info film.mkv
forge convert film.mkv --format mp4 --quality 3 --out D:\Done
forge convert photo.png --preset i:jpeg:src
forge check film.mxf
forge gif film.mp4 --start 12 --dur 5
forge server --api
```

`forge help` lists all the commands.

## Requirements

- Windows 10 or 11, 64-bit, with .NET Framework 4.x (built into Windows).
- **Conversions:** any computer.
- **Included AI models:** any DirectX 12 card, or the processor (fine for pictures, very slow for videos).
- **OpenModelDB and Stem Studio:** an NVIDIA card is advised. Python and PyTorch are installed once, after a question (about 3 GB). For the 53 stems, 16 GB of video memory is advised.
- **Largest models** (SeedVR2 7B, LTX 2.5 CQ Enhancer): an NVIDIA card with 12 to 24 GB of video memory.

This version is published for Windows. The Linux and macOS editions stay at 5.1.

## Known limits

- The Windows program was tested in a Windows-compatible environment (Wine), not on a real Windows PC. The GPU engines were written without a card to test them on, and fall back to the processor when they fail. Please open an issue with your card model.
- 108 of the 664 OpenModelDB models were downloaded and run. The others use the same types of network, but their download sites could not be reached during the tests. A few must be downloaded with your browser.
- The new 7.1.6 placement was measured with test sounds, not with a full Demucs separation.
- LTX 2.5 CQ Enhancer has not been run with the real model yet.
- Most AI models treat videos frame by frame. AI models can invent detail: check faces and small text.
- Try a DCP on a cinema server before a screening.

## What is in this repository

| Folder | Content |
| --- | --- |
| `Source/src` | the program (C#) |
| `Source/openmodeldb` | the OpenModelDB catalogue, and the script that builds it |
| `Source/aidenoise` | the Python engines: AI models, Stem Studio |
| `Source/engine` | the process engine (Rust) |
| `Source/winkyhelper`, `Source/rtxhelper`, `Source/optixhelper` | the C and C++ helpers for the graphics cards |
| `Source/photoshop` | the FFmpeg Forge filter for Photoshop |
| `Source/installers` | the install scripts of the optional AI engines, in plain text |
| `Source/shaders` | the enlargement shaders |
| `Source/unix` | the Linux and macOS adaptation |
| `docs` | release notes, list of models, pictures |

The programs, FFmpeg and the models are not in the repository: they are in the [portable version](../../releases/latest).

## Build it yourself

- **Windows:** run `Source\build.bat`. It uses the C# compiler of the .NET Framework.
- **Linux:** `bash Source/build.sh` with the .NET SDK and `mono-devel`. The same sources and compiler give the same file, byte for byte.
- **WinkyUpscaler 2, Steppe 2.1, MIRNet-v2:** see `Source/build-winky.sh`, `Source/steppehelper` and `Source/mirnethelper`.
- **Linux and macOS packages:** see [Source/unix/BUILD-UNIX.md](Source/unix/BUILD-UNIX.md).

FFmpeg goes into `bin\` next to `FFmpegForge.exe`. The portable version already has it.

## Licence

[GNU GPL v3](LICENSE), except the MIRNet-v2 models (non-commercial). Components and models: [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). Security and network access: [SECURITY.md](SECURITY.md). Older versions: [5.1](docs/RELEASE-NOTES-5.1.md), [5.0](docs/RELEASE-NOTES-5.0.md), [4.3](docs/RELEASE-NOTES-4.3.md), [4.2](docs/RELEASE-NOTES-4.2.md).

The pictures and animations were recorded in the program, on a test computer without a graphics card. Demo pictures: NASA (portrait of Eileen Collins), NASA / ESA (Hubble), and CC0 photos from scikit-image.
