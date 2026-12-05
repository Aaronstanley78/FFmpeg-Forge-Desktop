using System;
using System.Reflection;

namespace FFmpegForge
{
    /// Product identity in one place: name, version, tagline, copyright and the third-party notices shown in the
    /// About window. Every window, log, file header and message takes the product name and version from here.
    public static class AppInfo
    {
        public const string Name = "FFmpeg Forge";
        public const string Tagline = "Convert anything into everything";
        public const string Description = "Universal video, audio and image converter";
        public const string Copyright = "Copyright © 2026 FFmpeg Forge contributors";
        public const string License = "Free software under the GNU General Public License v3";

        static string version;
        /// Full version, e.g. 3.0.1.2 (from the assembly's informational version).
        public static string Version
        {
            get
            {
                if (version != null) return version;
                try
                {
                    var a = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(typeof(AppInfo).Assembly, typeof(AssemblyInformationalVersionAttribute));
                    version = a != null && !string.IsNullOrEmpty(a.InformationalVersion) ? a.InformationalVersion : typeof(AppInfo).Assembly.GetName().Version.ToString();
                }
                catch { version = "3.0"; }
                return version;
            }
        }

        /// Major.minor, e.g. 3.0 (film-strip edge printing).
        public static string ShortVersion
        {
            get { var p = Version.Split('.'); return p.Length >= 2 ? p[0] + "." + p[1] : Version; }
        }

        public static string NameAndVersion { get { return Name + " " + Version; } }

        /// Components shipped with FFmpeg Forge and their licences (full texts in the files named).
        public static readonly string[][] Bundled =
        {
            new[] { "FFmpeg 9.0.2 (ffmpeg, ffprobe, ffplay)", "GNU GPL v3", "FFmpeg developers, ffmpeg.org. Windows build by Gyan Doshi (gyan.dev). Licence and build details: FFmpeg\\LICENSE.txt, FFmpeg\\README.txt" },
            new[] { "dovi_tool 2.3.1", "MIT", "quietvoid, github.com/quietvoid/dovi_tool. LICENSE-dovi_tool.txt" },
            new[] { "AMD FidelityFX Super Resolution 1.0 (FSR shader port)", "MIT", "Advanced Micro Devices, Inc. SHADER_LICENSES.txt" },
            new[] { "NVIDIA Image Scaling SDK 1.0.3 (NIS shader port)", "MIT", "NVIDIA Corporation & affiliates. SHADER_LICENSES.txt" },
            new[] { "Snapdragon Game Super Resolution 1 (SGSR shader port)", "BSD-3-Clause", "Qualcomm Innovation Center, Inc. SHADER_LICENSES.txt" },
            new[] { "Anime4K v4", "MIT", "bloc97. SHADER_LICENSES.txt" },
            new[] { "OptiScaler RCAS / Output Scaling shaders (port)", "GNU GPL v3", "OptiScaler contributors. SHADER_LICENSES.txt" },
            new[] { "IRCAM LISTEN HRTF database (as redistributed in WebKit)", "BSD-style", "IRCAM / AKG; Google Inc. SHADER_LICENSES.txt" },
            new[] { "SCUNet network definition", "Apache-2.0", "Kai Zhang et al., github.com/cszn/SCUNet. Source\\aidenoise\\LICENSE-SCUNet.txt" },
            new[] { "NVIDIA OptiX SDK headers (ForgeOptiX.exe)", "NVIDIA SDK licence", "NVIDIA Corporation. LICENSE-OptiX.txt" },
        };

        /// Components downloaded only when the user installs an optional engine (not shipped).
        public static readonly string[][] Optional =
        {
            new[] { "uv, Python, PyTorch, NumPy and other Python packages", "their own licences (MIT, Apache-2.0, BSD, PSF)" },
            new[] { "SCUNet model, NERVE (OptiPulsar), VOSR (VisionNext), RelayVSR (RazorNext)", "Apache-2.0 / their own licences" },
            new[] { "SeedVR2, WanGP / LTX 2.5, Kandinsky 6.0 VSR, spandrel, VapourSynth / vsjetpack", "their own licences" },
            new[] { "Monkey's Audio (MAC.exe), Visual Enhancer (VE_CLI.exe)", "your own installation, under its own licence" },
        };

        /// Plain-text notices (About window, THIRD-PARTY-NOTICES.txt).
        public static string NoticesText()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(NameAndVersion + " - " + Description);
            sb.AppendLine(Copyright + ". " + License + " (LICENSE-GPL-3.0.txt). The complete source code is in the Source folder.");
            sb.AppendLine("This program comes with ABSOLUTELY NO WARRANTY.");
            sb.AppendLine();
            sb.AppendLine("Third-party components included:");
            foreach (var c in Bundled) sb.AppendLine("  - " + c[0] + "  [" + c[1] + "]\r\n      " + c[2]);
            sb.AppendLine();
            sb.AppendLine("Downloaded only when you install an optional engine, under their own licences:");
            foreach (var c in Optional) sb.AppendLine("  - " + c[0] + "  [" + c[1] + "]");
            sb.AppendLine();
            sb.AppendLine("All trademarks (NVIDIA, RTX, OptiX, DLSS, AMD, FidelityFX, Dolby, Dolby Vision, Dolby Atmos, DTS, Snapdragon, Windows...) belong to their owners and are used only to name the technologies FFmpeg Forge works with.");
            return sb.ToString();
        }
    }
}
