using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace FFmpegForge
{
    /// 3.0.1.3 — Quick Convert: "Convert with FFmpeg Forge" in the Windows Explorer right-click menu.
    /// Right-click one or more media files, pick a preset, and FFmpeg Forge converts them in a small progress window,
    /// without opening the main window. The files are written next to the originals (or in the destination folder
    /// chosen in FFmpeg Forge), never over them.
    public class QuickPreset
    {
        public string Id, Label, FormatLabel, VCodec = "auto";
        public MediaKind Source;          // menu the preset appears in (kind of the right-clicked file)
        public int QualityIdx = 1, AKbps;
        public int BoxW, BoxH;            // 3.0.1.4: output frame (16:9 box), 0 = original size
        public bool Studio;               // 3.0.1.4: mastering preset (codec + resolution submenus)
        public string Group;              // submenu of the video menu ("Web & sharing", "Audio only")
        public string Suffix = "";
        public string PixFmt;             // 3.0.1.4 images: forced pixel format (PNG 8 / 16-bit), "auto-alpha" picks rgb / rgba
        public bool Heic;                 // 3.0.1.4 images: HEVC frame wrapped into .heic
        public string Family;             // 3.0.1.4: GPU encoder family (GpuEncoders), null = no GPU encoder exists for it
        public string Model;              // 3.0.1.5: upscaling model chosen after the resolution (Scaling key or "seedvr2"), null = automatic
        public int GpuQuality;            // 0 mastering, 1 high, 2 sharing        // added to the output name, e.g. " (4K, H.265 10-bit)"
        public QuickPreset(string id, MediaKind src, string label, string format) { Id = id; Source = src; Label = label; FormatLabel = format; }
    }

    /// 3.0.1.4: mastering codecs of the Explorer menu and the output sizes each one offers.
    public class StudioCodec
    {
        public string Key, Label, FormatLabel, VCodec; public int AKbps; public int MaxW;
        public string Family { get { return Key == "h266" || Key.StartsWith("png") || Key == "jpeg" || Key == "webp" ? null : Key == "heic" ? "hevc-image" : Key == "avif" ? "av1-image" : Key; } }
        public StudioCodec(string key, string label, string format, string vcodec, int akbps, int maxW) { Key = key; Label = label; FormatLabel = format; VCodec = vcodec; AKbps = akbps; MaxW = maxW; }
    }

    public class StudioSize
    {
        public string Key, Label; public int W, H;
        public StudioSize(string key, string label, int w, int h) { Key = key; Label = label; W = w; H = h; }
    }

    public static class QuickConvert
    {
        public static readonly QuickPreset[] Presets =
        {
            new QuickPreset("mp4",       MediaKind.Video, "MP4 — H.264 lossless",                 "MP4 — H.264 + AAC (universal)") { Family = "h264-8", GpuQuality = 0, AKbps = 320, Group = "Web & sharing" },
            new QuickPreset("mp4-hevc",  MediaKind.Video, "MP4 — H.265 lossless",                 "MP4 — H.264 + AAC (universal)") { Family = "h265-8", GpuQuality = 0, AKbps = 320, VCodec = "h265", Group = "Web & sharing" },
            new QuickPreset("mkv",       MediaKind.Video, "MKV — H.264 lossless (Matroska)",      "MKV — Matroska") { Family = "h264-8", GpuQuality = 0, AKbps = 320, Group = "Web & sharing" },
            new QuickPreset("webm",      MediaKind.Video, "WEBM — VP9 / AV1 (best quality)",      "WEBM — VP9 + Opus (web)") { Family = "webm", GpuQuality = 0, AKbps = 320, Group = "Web & sharing" },
            new QuickPreset("mov",       MediaKind.Video, "MOV — H.264 lossless (QuickTime)",     "MOV — QuickTime / Apple") { Family = "h264-8", GpuQuality = 0, AKbps = 320, Group = "Web & sharing" },
            new QuickPreset("gif",       MediaKind.Video, "GIF — animation",                      "GIF — Animation") { Group = "Web & sharing" },
            new QuickPreset("v-mp3",     MediaKind.Video, "MP3 — extract the audio",              "MP3 — MPEG Layer 3") { AKbps = 320, Group = "Audio only" },
            new QuickPreset("v-m4a",     MediaKind.Video, "M4A — extract the audio (AAC)",        "M4A — AAC (Apple / iTunes)") { AKbps = 256, Group = "Audio only" },
            new QuickPreset("mp3",       MediaKind.Audio, "MP3 — 320 kbps",                       "MP3 — MPEG Layer 3") { AKbps = 320 },
            new QuickPreset("m4a",       MediaKind.Audio, "M4A — AAC 256 kbps",                   "M4A — AAC (Apple / iTunes)") { AKbps = 256 },
            new QuickPreset("flac",      MediaKind.Audio, "FLAC — lossless",                      "FLAC — Lossless"),
            new QuickPreset("wav",       MediaKind.Audio, "WAV — PCM 16-bit",                     "WAV — PCM 16-bit"),
            new QuickPreset("opus",      MediaKind.Audio, "OPUS — Opus",                          "OPUS — Opus"),
            new QuickPreset("alac",      MediaKind.Audio, "M4A — ALAC Apple Lossless",            "M4A — ALAC Apple Lossless"),
            new QuickPreset("png",       MediaKind.Image, "PNG — lossless",                       "PNG — Lossless + transparence"),
            new QuickPreset("jpg",       MediaKind.Image, "JPG — photo",                          "JPG — Compressed photo"),
            new QuickPreset("webp",      MediaKind.Image, "WEBP — modern web",                    "WEBP — Modern web"),
            new QuickPreset("avif",      MediaKind.Image, "AVIF — next-gen (AV1)",                "AVIF — Next-gen (AV1)"),
        };

        static QuickPreset FindImage(string id)
        {
            var parts = id.Split(':');
            if (parts.Length != 3) return null;
            var c = StudioImages.FirstOrDefault(x => x.Key == parts[1]);
            var z = StudioSizes.FirstOrDefault(x => x.Key == parts[2]);
            if (c == null || z == null || z.W > c.MaxW) return null;
            string size = z.W > 0 ? z.Label.Split(new[] { " — " }, StringSplitOptions.None)[0] : "original size";
            var q = new QuickPreset(id, MediaKind.Image, c.Label + "  ·  " + size, c.FormatLabel)
            {
                BoxW = z.W, BoxH = z.H, Studio = true, QualityIdx = 0, Family = c.Family,
                Suffix = " (" + (z.W > 0 ? size + ", " : "") + c.Label.Split(new[] { " — " }, StringSplitOptions.None)[0] + (c.Key == "png8" ? " 8-bit" : c.Key == "png16" ? " 16-bit" : "") + ")"
            };
            if (c.Key == "png8") q.PixFmt = "8";
            if (c.Key == "png16") q.PixFmt = "16";
            if (c.Key == "heic") { q.Heic = true; q.VCodec = "heicframe"; }
            return q;
        }

        /// Mastering codecs (Explorer menu > Convert with FFmpeg Forge > codec > resolution).
        /// MaxW: largest output width each encoder accepts (FFmpeg / encoder limits measured for 3.0.1.4).
        public static readonly StudioCodec[] StudioCodecs =
        {
            new StudioCodec("h264-8",    "H.264 — 8-bit",              "MP4 — H.264 + AAC (universal)",        "h264bd8",  320, 15360),
            new StudioCodec("h264-10",   "H.264 — 10-bit",             "MP4 — H.264 + AAC (universal)",        "h264bd10", 320, 15360),
            new StudioCodec("h265-8",    "H.265 (HEVC) — 8-bit",       "MP4 — H.264 + AAC (universal)",        "h265bd8",  320, 15360),
            new StudioCodec("h265-10",   "H.265 (HEVC) — 10-bit",      "MP4 — H.264 + AAC (universal)",        "h265bd10", 320, 15360),
            new StudioCodec("h266",      "H.266 (VVC) — 10-bit",       "MP4 — H.264 + AAC (universal)",        "h266",     320, 15360),
            new StudioCodec("prores-hq", "Apple ProRes 422 HQ",        "MOV — Apple ProRes 422 HQ",            "auto",     0,   21504),
            new StudioCodec("prores-xq", "Apple ProRes 4444 XQ",       "MOV — Apple ProRes 4444 XQ (alpha)",   "prores_4444xq_video", 0, 21504),
            new StudioCodec("ffv1",      "FFV1 — lossless archive",    "MKV — FFV1 lossless archive",          "auto",     0,   15360),
        };

        /// Output frames (16:9; portrait sources get the same frame turned 90°). 22K is 21504 × 12096, the largest
        /// 16:9 picture FFmpeg can process (its frame-size limit), ProRes only.
        public static readonly StudioSize[] StudioSizes =
        {
            new StudioSize("src",   "Original size",           0,     0),
            new StudioSize("720",   "720p — 1280 × 720",       1280,  720),
            new StudioSize("1080",  "1080p — 1920 × 1080",     1920,  1080),
            new StudioSize("4k",    "4K UHD — 3840 × 2160",    3840,  2160),
            new StudioSize("8k",    "8K — 7680 × 4320",        7680,  4320),
            new StudioSize("16k",   "16K — 15360 × 8640",      15360, 8640),
            new StudioSize("22k",   "22K — 21504 × 12096",     21504, 12096),
        };

        public static IEnumerable<StudioSize> SizesFor(StudioCodec c) { return StudioSizes.Where(z => z.W <= c.MaxW); }

        /// 3.0.1.4: picture formats of the Explorer menu (format > resolution). MaxW: largest width each encoder
        /// accepts (WebP is limited to 16383 px, HEVC encoders to 16K; PNG / JPEG / AVIF go to 22K).
        public static readonly StudioCodec[] StudioImages =
        {
            new StudioCodec("png8",  "PNG — 8-bit",            "PNG — Lossless + transparence", "png8",  0, 21504),
            new StudioCodec("png16", "PNG — 16-bit",           "PNG — Lossless + transparence", "png16", 0, 21504),
            new StudioCodec("jpeg",  "JPEG — photo",           "JPG — Compressed photo",        "jpeg",  0, 21504),
            new StudioCodec("avif",  "AVIF — next-gen (AV1)",  "AVIF — Next-gen (AV1)",         "avif",  0, 21504),
            new StudioCodec("webp",  "WEBP — modern web",      "WEBP — Modern web",             "webp",  0, 15360),
            new StudioCodec("heic",  "HEIC — HEVC image",      "MP4 — H.264 + AAC (universal)", "heic",  0, 15360),
        };

        /// 3.0.1.5: upscaling models offered after the resolution (GPU: libplacebo shaders / scalers, SeedVR2: CUDA).
        public static readonly string[] QuickModels = { "fsr", "fsr2", "fsr3", "nis", "sgsr", "anime4k", "ewa", "lanczos", "spline", "bicubic", "nearest", "seedvr2" };
        public const string SeedLabel = "SeedVR2 1.4B — AI restoration (NVIDIA CUDA)";

        public static string ModelLabel(string key)
        {
            if (key == "seedvr2") return SeedLabel;
            if (key == "fsr3") return "FSR 3 — temporal + frame generation ×2 (generation on CPU)";
            if (key == "fsr2") return "FSR 2 — temporal upscaling";
            return Scaling.Get(key).Label;
        }

        public static string ModelShort(string key)
        {
            switch (key)
            {
                case "seedvr2": return "SeedVR2 1.4B";
                case "fsr": return "FSR 1"; case "fsr2": return "FSR 2"; case "fsr3": return "FSR 3";
                case "nis": return "NIS"; case "sgsr": return "SGSR"; case "anime4k": return "Anime4K";
                case "ewa": return "EWA Lanczos Sharp"; case "lanczos": return "Lanczos"; case "spline": return "Spline";
                case "bicubic": return "Bicubic"; case "nearest": return "Nearest";
                default: return key;
            }
        }

        /// Models for a chosen preset id ("s:<codec>:<size>" / "i:<format>:<size>"); null = no model step
        /// (original size, other presets). SeedVR2 up to 4K (VRAM), FSR 2 / 3 for videos only.
        public static List<KeyValuePair<string, string>> ModelChoices(string id, out string title)
        {
            title = null;
            var parts = (id ?? "").Split(':');
            if (parts.Length != 3 || (parts[0] != "s" && parts[0] != "i")) return null;
            var z = StudioSizes.FirstOrDefault(x => x.Key == parts[2]);
            if (z == null || z.W <= 0) return null;
            bool video = parts[0] == "s";
            title = "Upscaling model  ·  " + z.Label.Split(new[] { " — " }, StringSplitOptions.None)[0];
            var l = new List<KeyValuePair<string, string>>();
            foreach (var m in QuickModels)
            {
                if (!video && (m == "fsr2" || m == "fsr3")) continue;
                if (m == "seedvr2" && z.W > 3840) continue;
                l.Add(new KeyValuePair<string, string>(id + ":" + m, ModelLabel(m)));
            }
            return l;
        }

        /// "s:<codec>:?", "i:<format>:?", "pick:web", "pick:audio": the choice is made in PickForm.
        public static bool IsAsk(string id) { return id != null && (id.EndsWith(":?") || id.StartsWith("pick:")); }

        /// Title and choices (preset id, label) of an "ask" id; null when the id is unknown.
        public static List<KeyValuePair<string, string>> Choices(string id, out string title)
        {
            title = null;
            var l = new List<KeyValuePair<string, string>>();
            if (id == "pick:web" || id == "pick:audio")
            {
                string grp = id == "pick:web" ? "Web & sharing" : "Audio only";
                title = grp;
                foreach (var p in Presets.Where(x => x.Source == MediaKind.Video && x.Group == grp)) l.Add(new KeyValuePair<string, string>(p.Id, p.Label));
                return l;
            }
            var parts = (id ?? "").Split(':');
            if (parts.Length != 3 || parts[2] != "?") return null;
            var c = (parts[0] == "s" ? StudioCodecs : parts[0] == "i" ? StudioImages : new StudioCodec[0]).FirstOrDefault(x => x.Key == parts[1]);
            if (c == null) return null;
            title = c.Label;
            foreach (var z in SizesFor(c)) l.Add(new KeyValuePair<string, string>(parts[0] + ":" + c.Key + ":" + z.Key, z.Label));
            return l;
        }

        public static QuickPreset Find(string id)
        {
            // 3.0.1.5: "s:<codec>:<size>:<model>" / "i:<format>:<size>:<model>"
            var pm = (id ?? "").Split(':');
            if (pm.Length == 4 && (pm[0] == "s" || pm[0] == "i"))
            {
                if (!QuickModels.Contains(pm[3]) || (pm[0] == "i" && (pm[3] == "fsr2" || pm[3] == "fsr3"))) return null;
                var b = Find(pm[0] + ":" + pm[1] + ":" + pm[2]);
                if (b == null || b.BoxW <= 0 || (pm[3] == "seedvr2" && b.BoxW > 3840)) return null;
                b.Id = id; b.Model = pm[3];
                b.Label += "  ·  " + ModelShort(pm[3]);
                if (b.Suffix != null && b.Suffix.EndsWith(")")) b.Suffix = b.Suffix.Substring(0, b.Suffix.Length - 1) + ", " + ModelShort(pm[3]) + ")";
                return b;
            }
            var p = Presets.FirstOrDefault(x => x.Id == id);
            if (p == null && id != null && id.StartsWith("i:")) return FindImage(id);
            if (p != null || id == null || !id.StartsWith("s:")) return p;
            // s:<codec>:<size>
            var parts = id.Split(':');
            if (parts.Length != 3) return null;
            var c = StudioCodecs.FirstOrDefault(x => x.Key == parts[1]);
            var z = StudioSizes.FirstOrDefault(x => x.Key == parts[2]);
            if (c == null || z == null || z.W > c.MaxW) return null;
            return new QuickPreset(id, MediaKind.Video, c.Label + "  ·  " + (z.W > 0 ? z.Label.Split(new[] { " — " }, StringSplitOptions.None)[0] : "original size"), c.FormatLabel)
            { VCodec = c.VCodec, AKbps = c.AKbps, QualityIdx = 0, BoxW = z.W, BoxH = z.H, Studio = true, Family = c.Family,
              Suffix = " (" + (z.W > 0 ? z.Label.Split(new[] { " — " }, StringSplitOptions.None)[0] + ", " : "") + c.Label.Replace(" — ", " ").Replace(" (HEVC)", "").Replace(" (VVC)", "").Replace("Apple ", "").Replace(" lossless archive", "") + ")" };
        }

        // ---------------------------------------------------------------------------------------------
        //  Explorer menu (current user only: HKEY_CURRENT_USER\Software\Classes, no administrator rights)
        // ---------------------------------------------------------------------------------------------
        const string VerbName = "FFmpegForge.Convert";
        const string MenuPrefix = "FFmpegForge.QuickConvert.";      // HKCU\Software\Classes\FFmpegForge.QuickConvert.Video …
        public const string MenuTitle = "Convert with FFmpeg Forge";

        static IEnumerable<KeyValuePair<string, MediaKind>> Extensions()
        {
            foreach (var set in new[] { Formats.VideoExt, Formats.AudioExt, Formats.ImageExt })
                foreach (var e in set)
                {
                    var k = Formats.KindFromExt("x." + e);
                    if (k != MediaKind.Unknown) yield return new KeyValuePair<string, MediaKind>(e, k);
                }
        }

        static string Exe { get { try { return Path.GetFullPath(typeof(QuickConvert).Assembly.Location); } catch { return Application.ExecutablePath; } } }
        static string Q(string s) { return "\"" + s + "\""; }

        public static bool IsRegistered
        {
            get
            {
                if (!AppPaths.IsWindows) return false;
                try { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes\SystemFileAssociations\.mp4\shell\" + VerbName)) return k != null; }
                catch { return false; }
            }
        }

        /// The menu points to another copy / folder of FFmpeg Forge (portable folder moved).
        public static bool RegisteredElsewhere
        {
            get
            {
                if (!AppPaths.IsWindows) return false;
                try
                {
                    using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes\" + MenuPrefix + @"Image\shell\01\command"))
                    {
                        string v = k != null ? k.GetValue("") as string : null;
                        return v != null && v.IndexOf(Exe, StringComparison.OrdinalIgnoreCase) < 0;
                    }
                }
                catch { return false; }
            }
        }

        static void Command(Microsoft.Win32.RegistryKey k, string label, string args, bool separatorBefore = false)
        {
            k.SetValue("MUIVerb", label);
            k.SetValue("MultiSelectModel", "Player");      // any number of selected files
            if (separatorBefore) k.SetValue("CommandFlags", 0x20, Microsoft.Win32.RegistryValueKind.DWord);
            using (var c = k.CreateSubKey("command")) c.SetValue("", Q(Exe) + " " + args);
        }

        /// A submenu. Each submenu is its own registry container (ExtendedSubCommandsKey) instead of being nested in
        /// its parent: Explorer shows only about 16 static entries per container, nested entries included, so one
        /// container holding every codec and every resolution was cut short after the first codecs.
        static Microsoft.Win32.RegistryKey Cascade(Microsoft.Win32.RegistryKey parentShell, string id, string label, string container, bool separatorBefore = false)
        {
            using (var k = parentShell.CreateSubKey(id))
            {
                k.SetValue("MUIVerb", label);
                k.SetValue("ExtendedSubCommandsKey", container);
                k.SetValue("MultiSelectModel", "Player");
                if (separatorBefore) k.SetValue("CommandFlags", 0x20, Microsoft.Win32.RegistryValueKind.DWord);
            }
            return Microsoft.Win32.Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + container + @"\shell");
        }

        /// The menu was written by another copy or another version of FFmpeg Forge: write it again.
        /// Changes whenever the menu layout changes, so an existing menu is rebuilt (r4: flat menu + resolution window).
        static readonly string MenuStamp = AppInfo.Version + "-r5";

        public static bool NeedsRefresh
        {
            get
            {
                if (!IsRegistered) return false;
                if (RegisteredElsewhere) return true;
                try
                {
                    using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Classes\" + MenuPrefix + "Video"))
                        return k == null || (k.GetValue("MenuVersion") as string) != MenuStamp;
                }
                catch { return false; }
            }
        }

        public static void Register()
        {
            if (!AppPaths.IsWindows) throw new PlatformNotSupportedException("The Explorer menu is available on Windows.");
            Unregister();
            var cu = Microsoft.Win32.Registry.CurrentUser;
            using (var v = cu.CreateSubKey(@"Software\Classes\" + MenuPrefix + "Video")) v.SetValue("MenuVersion", MenuStamp);
            foreach (var kind in new[] { MediaKind.Video, MediaKind.Image })     // 3.0.1.5: videos and pictures only (audio: in FFmpeg Forge)
            {
                using (var shell = cu.CreateSubKey(@"Software\Classes\" + MenuPrefix + kind + @"\shell"))
                {
                    int n = 1;
                    Func<string> next = () => (n++).ToString("00");
                    // Explorer shows at most about 16 static entries for the whole menu, submenus included, so each
                    // codec / format is one entry: the resolution is chosen in a small window (PickForm).
                    if (kind == MediaKind.Video)
                    {
                        foreach (var c in StudioCodecs)
                            using (var k = shell.CreateSubKey(next())) Command(k, c.Label + "…", "--quick s:" + c.Key + ":? \"%1\"");
                        using (var k = shell.CreateSubKey(next())) Command(k, "Web & sharing…", "--quick pick:web \"%1\"", true);
                    }
                    else if (kind == MediaKind.Image)
                    {
                        foreach (var c in StudioImages)
                            using (var k = shell.CreateSubKey(next())) Command(k, c.Label + "…", "--quick i:" + c.Key + ":? \"%1\"");
                    }
                    else
                    {
                        foreach (var p in Presets.Where(x => x.Source == kind))
                            using (var pk = shell.CreateSubKey(next())) Command(pk, p.Label, "--quick " + p.Id + " \"%1\"");
                    }
                    using (var k = shell.CreateSubKey(next()))
                    {
                        Command(k, "Open in FFmpeg Forge…", "\"%1\"", true);
                        k.SetValue("MultiSelectModel", "Single");
                    }
                    // removes this menu; tick the option in FFmpeg Forge (DESTINATION) to add it again
                    using (var k = shell.CreateSubKey(next())) Command(k, "Uninstall", "--unregister-shell --from-menu", true);
                }
            }
            foreach (var e in Extensions().Where(x => x.Value != MediaKind.Audio))
                using (var k = cu.CreateSubKey(@"Software\Classes\SystemFileAssociations\." + e.Key + @"\shell\" + VerbName))
                {
                    k.SetValue("MUIVerb", MenuTitle);
                    k.SetValue("Icon", Q(Exe) + ",0");
                    k.SetValue("ExtendedSubCommandsKey", MenuPrefix + e.Value);
                    k.SetValue("MultiSelectModel", "Player");
                }
        }

        /// Removes every key the menu created (and only those).
        public static void Unregister()
        {
            if (!AppPaths.IsWindows) return;
            var cu = Microsoft.Win32.Registry.CurrentUser;
            foreach (var e in Extensions())
            {
                string ext = @"Software\Classes\SystemFileAssociations\." + e.Key;
                try { cu.DeleteSubKeyTree(ext + @"\shell\" + VerbName, false); } catch { }
                DeleteIfEmpty(cu, ext + @"\shell");      // the keys created for the menu, only when nothing else uses them
                DeleteIfEmpty(cu, ext);
            }
            try
            {
                using (var classes = cu.OpenSubKey(@"Software\Classes"))
                    if (classes != null)
                        foreach (var n in classes.GetSubKeyNames())
                            if (n.StartsWith(MenuPrefix, StringComparison.OrdinalIgnoreCase))     // the menu containers (and only them)
                                try { cu.DeleteSubKeyTree(@"Software\Classes\" + n, false); } catch { }
            }
            catch { }
            DeleteIfEmpty(cu, @"Software\Classes\SystemFileAssociations");
        }

        static void DeleteIfEmpty(Microsoft.Win32.RegistryKey root, string path)
        {
            try
            {
                using (var k = root.OpenSubKey(path))
                    if (k == null || k.SubKeyCount > 0 || k.ValueCount > 0) return;
                root.DeleteSubKey(path, false);
            }
            catch { }
        }

        // ---------------------------------------------------------------------------------------------
        //  One small window for all the files of a right-click: Explorer starts FFmpeg Forge once per file;
        //  the first copy shows the window and the next ones hand it their file through a local pipe.
        // ---------------------------------------------------------------------------------------------
        static string PipeName { get { return "FFmpegForge.QuickConvert." + Environment.UserName.GetHashCode().ToString("x8"); } }
        static string MutexName { get { return @"Local\FFmpegForge.QuickConvert"; } }

        /// Entry point for: FFmpegForge.exe --quick <preset> <file> [file…]
        public static void Run(string presetId, string[] files)
        {
            string title;
            if (IsAsk(presetId) ? Choices(presetId, out title) == null : Find(presetId) == null) { MessageBox.Show("Unknown preset: " + presetId, AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            bool first;
            using (var m = new Mutex(true, MutexName, out first))
            {
                if (!first)
                {
                    if (SendToHost(presetId, files)) return;
                    // the window is closing: wait for it and become the new host
                    try { first = m.WaitOne(5000); } catch (AbandonedMutexException) { first = true; }
                    if (!first) return;
                }
                var form = new QuickForm();
                foreach (var f in files) form.Add(presetId, f);
                var server = new Thread(() => Serve(form)) { IsBackground = true };
                server.Start();
                Application.Run(form);
                try { m.ReleaseMutex(); } catch { }
            }
        }

        static bool SendToHost(string preset, string[] files)
        {
            for (int attempt = 0; attempt < 100; attempt++)     // up to about 30 s: the first copy may still be starting
            {
                try
                {
                    using (var c = new NamedPipeClientStream(".", PipeName, PipeDirection.Out))
                    {
                        c.Connect(200);
                        var b = Encoding.UTF8.GetBytes(preset + "\n" + string.Join("\n", files) + "\n");
                        c.Write(b, 0, b.Length);
                        c.Flush();
                        return true;
                    }
                }
                catch { Thread.Sleep(100); }
            }
            return false;
        }

        static void Serve(QuickForm form)
        {
            while (!form.IsDisposed && !form.IsHandleCreated) Thread.Sleep(50);     // files are added once the window exists
            while (!form.IsDisposed)
            {
                try
                {
                    using (var s = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte))
                    {
                        s.WaitForConnection();
                        string text;
                        using (var r = new StreamReader(s, Encoding.UTF8)) text = r.ReadToEnd();
                        var lines = text.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Trim('\r')).ToArray();
                        if (lines.Length < 2) continue;
                        string id = lines[0], t;
                        if (IsAsk(id) ? Choices(id, out t) == null : Find(id) == null) continue;
                        foreach (var f in lines.Skip(1))
                        {
                            string ff = f;
                            try { form.BeginInvoke((Action)(() => form.Add(id, ff))); } catch { }
                        }
                    }
                }
                catch { Thread.Sleep(200); }
            }
        }

        // ---------------------------------------------------------------------------------------------
        //  Conversion (the same CommandBuilder as the main window, with the preset's settings)
        // ---------------------------------------------------------------------------------------------
        static Dictionary<string, string> settings;
        static Dictionary<string, string> Settings
        {
            get
            {
                if (settings != null) return settings;
                var d = new Dictionary<string, string>();
                try
                {
                    string p = Path.Combine(AppPaths.DataDir, "settings.ini");
                    if (File.Exists(p))
                        foreach (var line in File.ReadAllLines(p, Encoding.UTF8))
                        {
                            int i = line.IndexOf('=');
                            if (i > 0) d[line.Substring(0, i)] = line.Substring(i + 1);
                        }
                }
                catch { }
                settings = d;
                return d;
            }
        }

        public static bool InitFFmpeg()
        {
            string saved; Settings.TryGetValue("ffmpeg", out saved);
            return Runner.AutoDetect(saved);
        }

        /// SeedVR2 folder chosen in FFmpeg Forge (or the default install).
        public static void InitSeed()
        {
            string v;
            if (Settings.TryGetValue("seed_dir", out v)) SeedEngine.Dir = v;
            if (SeedEngine.ScriptDir(SeedEngine.Dir) == null && SeedEngine.ScriptDir(SeedEngine.DefaultInstallDir) != null) SeedEngine.Dir = SeedEngine.DefaultInstallDir;
        }

        /// Short side SeedVR2 restores to: the picture fitted into the chosen frame.
        public static int SeedTarget(QuickPreset p, Job job)
        {
            int bw = p.BoxW, bh = p.BoxH, w = job.Width, h = job.Height;
            if (w <= 0 || h <= 0 || bw <= 0) return 0;
            if (h > w) { int t = bw; bw = bh; bh = t; }
            double f = Math.Min((double)bw / w, (double)bh / h);
            int ow = (int)Math.Round(w * f), oh = (int)Math.Round(h * f);
            ow -= ow % 2; oh -= oh % 2;
            return Math.Min(ow, oh);
        }

        static IEnumerable<string> Words(string a) { return (a ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); }

        /// 3.0.1.5 SeedVR2 video: the final encode fed by SeedVR2's frames (raw RGB on stdin): fitted into the exact
        /// frame (bars like a Blu-ray), BT.709, GPU encoder of the preset, audio from the source.
        public static void SeedEncode(QuickPreset p, ConvSettings s, Job job, string output, List<string> pre, List<string> post)
        {
            int bw = p.BoxW, bh = p.BoxH;
            if (job.Height > job.Width) { int t = bw; bw = bh; bh = t; }
            var fmt = s.Format;
            string vkey = s.VCodec != null && s.VCodec != "auto" ? s.VCodec : fmt.VCodec;
            bool even = CommandBuilder.NeedsEven(vkey) || s.ForceVideoArgs != null;
            pre.AddRange(new[] { "-hide_banner", "-y", "-loglevel", "error" });
            if (s.ForceVulkan) pre.AddRange(Words(Scaling.VulkanArgs));
            string vf = "scale=" + bw + ":" + bh + ":force_original_aspect_ratio=decrease:flags=lanczos" + (even ? ":force_divisible_by=2" : "") +
                        ",pad=" + bw + ":" + bh + ":(ow-iw)/2:(oh-ih)/2:color=black,setsar=1,scale=out_color_matrix=bt709:out_range=tv,format=yuv444p10le" +
                        (string.IsNullOrEmpty(s.AppendVf) ? "" : "," + s.AppendVf);
            post.AddRange(new[] { "-i", job.Path, "-map", "0:v:0" });
            string akey = s.ACodec != null && s.ACodec != "auto" ? s.ACodec : fmt.ACodec;
            if (akey == null || akey == "none" || (job.Probed && !job.HasAudio)) post.Add("-an");
            else { post.AddRange(new[] { "-map", "1:a:0?" }); post.AddRange(Words(CommandBuilder.AudioArgs(akey, s.AKbps))); }
            post.AddRange(new[] { "-vf", vf });
            post.AddRange(Words(s.ForceVideoArgs ?? CommandBuilder.VideoArgs(vkey, s, fmt.Ext)));
            post.AddRange(new[] { "-color_primaries", "bt709", "-color_trc", "bt709", "-colorspace", "bt709", "-sn", "-shortest" });
            post.AddRange(Words(fmt.Extra));
            post.AddRange(new[] { "-strict", "-2", output });
        }

        public static string OutputFolder(string src)
        {
            string same, dir;
            if (Settings.TryGetValue("samedir", out same) && same == "0" && Settings.TryGetValue("outdir", out dir) && !string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                return dir;
            return Path.GetDirectoryName(src);
        }

        public static ConvSettings SettingsFor(QuickPreset p) { string e; return SettingsFor(p, null, out e); }

        /// GPU encoder for the preset (NVENC, AMF, Quick Sync or Vulkan Video), applied to the settings.
        static bool ApplyGpuEncoder(QuickPreset p, ConvSettings s, string extra, out string error)
        {
            error = null;
            if (p.Family == null) return true;                      // no GPU encoder exists for this format
            var e = GpuEncoders.Find(p.Family, p.GpuQuality);
            if (e == null) { error = "No GPU encoder for " + p.Label + " on this PC. " + GpuEncoders.Requirement(p.Family); return false; }
            bool hevc = e.Args.Contains("hevc_");
            bool apple = s.Format.Ext == "mp4" || s.Format.Ext == "mov" || s.Format.Ext == "m4v";
            s.ForceVideoArgs = e.Args + (hevc && apple && !p.Heic ? " -tag:v hvc1" : "") + (extra ?? "");
            s.AppendVf = e.Vf;
            s.ForceVulkan = e.Vulkan;
            s.GpuName = e.Name;
            return true;
        }

        /// Settings of a preset for this file — GPU only (3.0.1.4): resizing with libplacebo on the GPU (FSR 1 for
        /// enlargements: EASU edge-directed upscaling + RCAS sharpening; EWA Lanczos for reductions) and encoding with
        /// the GPU's video encoder. Videos are fitted into the exact 16:9 frame with black bars, like a Blu-ray.
        public static ConvSettings SettingsFor(QuickPreset p, Job job, out string error)
        {
            error = null;
            var fmt = Formats.All.FirstOrDefault(x => x.Label == p.FormatLabel);
            if (fmt == null) { error = "This preset's format is not available in your FFmpeg build."; return null; }
            var s = new ConvSettings { Format = fmt, VCodec = p.VCodec, QualityIdx = p.QualityIdx, AKbps = p.AKbps };
            s.ScaleFidelity = false; s.ScaleFullChroma = false;      // keep exactly the chosen codec / bit depth
            if (p.Source == MediaKind.Image) return ImageSettings(p, s, job, out error);
            if (p.Source != MediaKind.Video) return s;
            if (!ApplyGpuEncoder(p, s, null, out error)) return null;
            // 3.0.1.5, no quality loss: lossless audio (ALAC in MP4 / MOV, FLAC in MKV); WEBM only allows Opus (510 kb/s)
            string fa = fmt.ACodec ?? "";
            if (fa == "aac" || fa == "mp3" || fa == "ac3" || fa == "eac3" || fa == "vorbis") s.ACodec = fmt.Ext == "mkv" ? "flac" : "alac";
            if (fa == "opus") s.AKbps = 510;
            if (!p.Studio) return s;
            int bw = p.BoxW, bh = p.BoxH;
            s.PresetIdx = bw >= 7680 ? 3 : 4;                       // H.266 (CPU encoder): slow up to 4K, medium above
            // 3.0.1.5: H.266 has no lossless mode (libvvenc): its best quality, QP 0
            if (p.VCodec == "h266") s.ForceVideoArgs = System.Text.RegularExpressions.Regex.Replace(CommandBuilder.VideoArgs("h266", s, fmt.Ext), @"-qp \d+", "-qp 0");
            if (bw <= 0 || job == null) return s;
            int w = job.Width, h = job.Height;
            if (w > 0 && h > w) { int t = bw; bw = bh; bh = t; }    // portrait video: portrait frame
            s.ResW = bw; s.ResH = bh; s.ScaleMode = 1;              // fit + bars to the exact frame
            double f = w > 0 && h > 0 ? Math.Min((double)bw / w, (double)bh / h) : 2;
            s.ScaleEnabled = true;
            s.ScaleFactor = 0;                                      // the Resolution setting decides the size
            s.ScaleType = f > 1.05 ? "fsr" : "ewa";                 // both run on the GPU (Vulkan)
            s.ScaleSharpness = Math.Max(bw, bh) >= 3840 ? 85 : 70;  // crisper for 4K and more (Blu-ray / UHD look)
            ApplyModel(p, s, f);
            return s;
        }

        /// 3.0.1.5: the model chosen in the Explorer menu, for enlargements (reductions keep EWA Lanczos). All run on the
        /// GPU through libplacebo; SeedVR2 is handled by QuickForm (its output is then only fitted into the frame).
        static void ApplyModel(QuickPreset p, ConvSettings s, double f)
        {
            if (p.Model == null || p.Model == "seedvr2" || f <= 1.05) return;
            s.ScaleType = p.Model;
            if (p.Model == "nearest" || p.Model == "bicubic" || p.Model == "lanczos" || p.Model == "spline") s.ScaleOptimized = true;    // libplacebo (GPU), not swscale
        }

        static bool HasAlpha(Job job)
        {
            string f = (job != null ? job.PixFmt : null) ?? "";
            return f.StartsWith("rgba") || f.StartsWith("bgra") || f.StartsWith("argb") || f.StartsWith("abgr") || f.StartsWith("ya") ||
                   f.StartsWith("yuva") || f.StartsWith("gbrap") || f == "pal8";
        }

        /// Pictures: fitted inside the frame (no bars on photos), resized on the GPU like the videos. HEIC and AVIF are
        /// encoded by the GPU's HEVC / AV1 encoder; PNG, JPEG and WEBP have no GPU encoder (the file is written by
        /// FFmpeg after the GPU processing).
        static ConvSettings ImageSettings(QuickPreset p, ConvSettings s, Job job, out string error)
        {
            error = null;
            s.ImgQuality = 100;
            bool alpha = HasAlpha(job);
            // 3.0.1.5, no quality loss: WEBP lossless; JPEG has no lossless mode: its best quality (q 1, full 4:4:4 colour)
            if (p.FormatLabel.StartsWith("WEBP")) s.ForceVideoArgs = CommandBuilder.ImageArgs("webpll", 100);
            if (p.FormatLabel.StartsWith("JPG")) s.ForceVideoArgs = "-c:v mjpeg -qmin 1 -qmax 1 -q:v 1 -pix_fmt yuvj444p";
            if (p.PixFmt == "8") s.CustomArgs = "-pix_fmt " + (alpha ? "rgba" : "rgb24");
            if (p.PixFmt == "16") s.CustomArgs = "-pix_fmt " + (alpha ? "rgba64be" : "rgb48be");
            if (p.Heic) s.StillDuration = 1;
            if (p.Heic && !ApplyGpuEncoder(p, s, " -color_primaries bt709 -color_trc iec61966-2-1 -colorspace smpte170m -tag:v hvc1 -frames:v 1", out error)) return null;
            if (p.FormatLabel.StartsWith("AVIF"))
            {
                if (!ApplyGpuEncoder(p, s, " -frames:v 1", out error)) return null;
                s.AppendVf = "crop=trunc(iw/2)*2:trunc(ih/2)*2" + (s.AppendVf != null ? "," + s.AppendVf : "");     // AV1 4:2:0: even size
            }
            int bw = p.BoxW, bh = p.BoxH;
            if (bw <= 0 || job == null || job.Width <= 0 || job.Height <= 0) return s;
            int w = job.Width, h = job.Height;
            if (h > w) { int t = bw; bw = bh; bh = t; }
            double f = Math.Min((double)bw / w, (double)bh / h);
            s.ScaleEnabled = true;
            s.ScaleType = f > 1.05 ? "fsr" : "ewa";                 // GPU (Vulkan)
            s.ScaleFactor = f;                                      // exact fit, no bars
            s.ScaleSharpness = Math.Max(bw, bh) >= 3840 ? 85 : 70;
            ApplyModel(p, s, f);
            return s;
        }

        /// Free output path next to the source: name.ext, name (2).ext… — never the source itself, never an existing file.
        public static string OutputPath(string src, ConvSettings s, string suffix = "", string extOverride = null)
        {
            string dir = OutputFolder(src), name = Path.GetFileNameWithoutExtension(src) + (suffix ?? ""), ext = "." + (extOverride ?? s.Format.Ext);
            string p = Path.Combine(dir, name + ext);
            for (int n = 2; File.Exists(p) || string.Equals(Path.GetFullPath(p), Path.GetFullPath(src), StringComparison.OrdinalIgnoreCase); n++)
                p = Path.Combine(dir, name + " (" + n + ")" + ext);
            return p;
        }
    }

    /// The small Quick Convert window: one line per file, overall progress, Cancel / Open folder / Close.
    public class QuickForm : Form
    {
        class Item { public QuickPreset Preset; public string Path, Output, Status = "Waiting"; public double Progress; public bool Done, Failed; public ListViewItem Row; }

        readonly List<Item> items = new List<Item>();
        readonly ListView list;
        readonly ProgressBar2 bar;
        readonly Label status;
        readonly FlatBtn bCancel, bOpen, bClose;
        Thread worker;
        volatile bool cancel;
        string lastFolder;
        bool ffmpegOk;

        public QuickForm()
        {
            Text = AppInfo.Name + " — Quick convert";
            Font = new Font("Segoe UI", 9f);
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false;
            ClientSize = new Size(Theme.S(760), Theme.S(330));
            StartPosition = FormStartPosition.Manual;
            var wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(wa.Right - Width - Theme.S(16), wa.Bottom - Height - Theme.S(16));
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            TopMost = false;

            var head = new Panel { Dock = DockStyle.Top, Height = Theme.S(58), BackColor = Theme.Side };
            head.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                Header.DrawLogo(g, new RectangleF(Theme.S(16), Theme.S(11), Theme.S(36), Theme.S(36)));
                using (var f1 = new Font("Segoe UI Semibold", 12f))
                using (var f2 = new Font("Segoe UI", 8.5f))
                {
                    TextRenderer.DrawText(g, "Quick convert", f1, new Point(Theme.S(62), Theme.S(9)), Theme.Text, TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, AppInfo.Name + " " + AppInfo.Version + "  ·  files are written next to the originals, never over them", f2, new Point(Theme.S(63), Theme.S(33)), Theme.Muted, TextFormatFlags.NoPadding);
                }
            };
            list = new ListView
            {
                Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable,
                BackColor = Theme.Card, ForeColor = Theme.Text, BorderStyle = BorderStyle.None, MultiSelect = false, Font = new Font("Segoe UI", 9f)
            };
            list.OwnerDraw = true;
            list.DrawColumnHeader += (s, e) =>
            {
                using (var b = new SolidBrush(Theme.Panel)) e.Graphics.FillRectangle(b, e.Bounds);
                using (var pen = new Pen(Theme.Border)) e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                TextRenderer.DrawText(e.Graphics, e.Header.Text, list.Font, Rectangle.Inflate(e.Bounds, -Theme.S(6), 0), Theme.Muted, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
            };
            list.DrawItem += (s, e) => { e.DrawDefault = true; };
            list.DrawSubItem += (s, e) => { e.DrawDefault = true; };
            list.Columns.Add("File", Theme.S(230)); list.Columns.Add("Preset", Theme.S(260)); list.Columns.Add("Status", Theme.S(220));
            list.Resize += (s, e) => { int w = list.ClientSize.Width - list.Columns[0].Width - list.Columns[1].Width; if (w > 40) list.Columns[2].Width = w; };
            list.DoubleClick += (s, e) => { if (list.SelectedItems.Count == 1) { var it = (Item)list.SelectedItems[0].Tag; if (it.Done && !it.Failed) Reveal(it.Output); } };
            var mid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(Theme.S(12), Theme.S(10), Theme.S(12), Theme.S(6)) };
            mid.Controls.Add(list);

            var foot = new Panel { Dock = DockStyle.Bottom, Height = Theme.S(96), BackColor = Theme.Side, Padding = new Padding(Theme.S(12), Theme.S(8), Theme.S(12), Theme.S(10)) };
            status = new Label { Dock = DockStyle.Top, Height = Theme.S(20), ForeColor = Theme.Muted, Text = "Starting…" };
            bar = new ProgressBar2 { Dock = DockStyle.Top, Height = Theme.S(8) };
            var btns = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = Theme.S(40), FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, Theme.S(4), 0, 0) };
            bClose = new FlatBtn("Close") { Width = Theme.S(96), Height = Theme.S(34), Margin = new Padding(Theme.S(8), 0, 0, 0) };
            bOpen = new FlatBtn("Open folder") { Icon = "folder", Width = Theme.S(140), Height = Theme.S(34), Margin = new Padding(Theme.S(8), 0, 0, 0), Enabled = false };
            bCancel = new FlatBtn("Cancel") { Width = Theme.S(100), Height = Theme.S(34), Margin = new Padding(Theme.S(8), 0, 0, 0) };
            bClose.Click += (s, e) => Close();
            bOpen.Click += (s, e) => { if (lastFolder != null) Reveal(lastFolder); };
            bCancel.Click += (s, e) => { cancel = true; bCancel.Enabled = false; status.Text = "Cancelling…"; };
            btns.Controls.Add(bClose); btns.Controls.Add(bOpen); btns.Controls.Add(bCancel);
            foot.Controls.Add(btns); foot.Controls.Add(bar); foot.Controls.Add(status);
            status.BringToFront();

            Controls.Add(mid); Controls.Add(foot); Controls.Add(head);
            mid.BringToFront();
            ffmpegOk = QuickConvert.InitFFmpeg();
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); DarkTitle.Apply(Handle); }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (worker != null && worker.IsAlive && !cancel)
            {
                if (MessageBox.Show(this, "A conversion is running. Stop it and close?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) { e.Cancel = true; return; }
                cancel = true;
            }
            base.OnFormClosing(e);
        }

        // files of one right-click arrive one per process: one window asks once, the answer is reused while
        // files of the same click keep arriving (a few seconds)
        readonly List<KeyValuePair<string, string>> startup = new List<KeyValuePair<string, string>>();
        readonly Dictionary<string, List<string>> asking = new Dictionary<string, List<string>>();
        readonly Dictionary<string, KeyValuePair<string, DateTime>> answered = new Dictionary<string, KeyValuePair<string, DateTime>>();

        public void Add(string id, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (!IsHandleCreated) { startup.Add(new KeyValuePair<string, string>(id, path)); return; }
            if (!QuickConvert.IsAsk(id)) { var p = QuickConvert.Find(id); if (p != null) Enqueue(p, path); return; }
            List<string> waiting;
            if (asking.TryGetValue(id, out waiting)) { waiting.Add(path); return; }
            KeyValuePair<string, DateTime> a;
            if (answered.TryGetValue(id, out a) && (DateTime.Now - a.Value).TotalSeconds < 4)
            {
                answered[id] = new KeyValuePair<string, DateTime>(a.Key, DateTime.Now);
                if (a.Key != null) { var p = QuickConvert.Find(a.Key); if (p != null) Enqueue(p, path); }
                CloseIfIdle();
                return;
            }
            var paths = new List<string> { path };
            asking[id] = paths;
            string title;
            var choices = QuickConvert.Choices(id, out title);
            string pick = null;
            using (var f = new PickForm(title, choices, paths))
            {
                if (f.ShowDialog(Visible ? this : null) == DialogResult.OK) pick = f.Choice;
            }
            // 3.0.1.5: then the upscaling model (FSR 1 / 2 / 3, NIS, SGSR, Anime4K… or SeedVR2 1.4B)
            string mtitle = null;
            var models = pick != null ? QuickConvert.ModelChoices(pick, out mtitle) : null;
            if (models != null)
                using (var f = new PickForm(mtitle, models, paths))
                    pick = f.ShowDialog(Visible ? this : null) == DialogResult.OK ? f.Choice : null;
            asking.Remove(id);
            answered[id] = new KeyValuePair<string, DateTime>(pick, DateTime.Now);
            if (pick != null) { var p = QuickConvert.Find(pick); if (p != null) foreach (var x in paths) Enqueue(p, x); }
            CloseIfIdle();
        }

        /// Nothing was chosen and nothing is queued: the progress window is not needed.
        void CloseIfIdle()
        {
            if (items.Count == 0 && asking.Count == 0)
            {
                var t = new System.Windows.Forms.Timer { Interval = 4500 };
                t.Tick += (s, e) => { t.Stop(); t.Dispose(); if (items.Count == 0 && asking.Count == 0 && !IsDisposed) Close(); };
                t.Start();
            }
        }

        public void Enqueue(QuickPreset p, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (items.Any(i => !i.Done && i.Preset == p && string.Equals(i.Path, path, StringComparison.OrdinalIgnoreCase))) return;
            var it = new Item { Preset = p, Path = path };
            it.Row = new ListViewItem(new[] { Path.GetFileName(path), p.Label, it.Status }) { Tag = it, ToolTipText = path };
            items.Add(it);
            list.Items.Add(it.Row);
            cancel = false;
            StartWorker();
            UpdateFooter();
        }

        void StartWorker()
        {
            if (!IsHandleCreated) return;            // started from OnShown once the window exists
            if (worker == null || !worker.IsAlive)
            {
                worker = new Thread(Work) { IsBackground = true };
                worker.Start();
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartWorker();
            var first = startup.ToList(); startup.Clear();
            if (first.Count > 0) BeginInvoke((Action)(() => { foreach (var x in first) Add(x.Key, x.Value); }));
        }

        void UI(Action a) { try { if (!IsDisposed) BeginInvoke(a); } catch { } }

        void UpdateFooter()
        {
            int total = items.Count, done = items.Count(i => i.Done);
            double prog = total == 0 ? 0 : items.Sum(i => i.Done ? 1.0 : i.Progress) / total;
            bar.Value = prog;
            bool busy = worker != null && worker.IsAlive && done < total;
            bCancel.Enabled = busy && !cancel;
            bOpen.Enabled = lastFolder != null;
            int failed = items.Count(i => i.Failed);
            if (!busy) status.Text = done + " of " + total + " file(s) converted" + (failed > 0 ? "  ·  " + failed + " failed (double-click a line for details)" : "") + ".";
        }

        void SetRow(Item it, string st)
        {
            it.Status = st;
            UI(() => { if (it.Row != null) { it.Row.SubItems[2].Text = st; it.Row.ForeColor = it.Failed ? Theme.Error : it.Done ? Theme.Success : Theme.Text; } UpdateFooter(); });
        }

        void Work()
        {
            while (true)
            {
                Item it = null;
                Invoke((Action)(() => { it = items.FirstOrDefault(i => !i.Done); }));
                if (it == null) break;
                if (cancel) { it.Done = true; it.Failed = true; SetRow(it, "Cancelled"); continue; }
                Convert(it);
            }
            UI(() =>
            {
                UpdateFooter();
                // 3.0.1.5: the window closes by itself when every file is converted (it stays open to show a failure)
                if (items.Count > 0 && items.All(i => i.Done && !i.Failed)) { var t = new System.Windows.Forms.Timer { Interval = 800 }; t.Tick += (s, e) => { t.Stop(); t.Dispose(); if (!IsDisposed && (worker == null || !worker.IsAlive) && items.All(i => i.Done && !i.Failed)) Close(); }; t.Start(); }
            });
        }

        void Convert(Item it)
        {
            UI(() => status.Text = "Converting " + Path.GetFileName(it.Path) + " → " + it.Preset.Label);
            if (!ffmpegOk) { Fail(it, "FFmpeg was not found: open FFmpeg Forge once and choose \"FFmpeg location…\"."); return; }
            if (!File.Exists(it.Path)) { Fail(it, "File not found."); return; }
            SetRow(it, "Analysing…");
            var job = new Job { Path = it.Path, Kind = Formats.KindFromExt(it.Path) };
            Runner.Probe(job);
            if (it.Preset.Studio && it.Preset.Source == MediaKind.Video && !job.HasVideo) { Fail(it, "This file has no video picture."); return; }
            string lastErr = null, serr;
            int code = -2;
            SeedEngine.Plan seedPic = null;
            if (it.Preset.Model == "seedvr2")
            {
                QuickConvert.InitSeed();
                string ierr;
                if (!EnsureSeed(it, out ierr)) { if (cancel) { it.Done = true; it.Failed = true; SetRow(it, "Cancelled"); return; } Fail(it, ierr); return; }
                int seedShort = QuickConvert.SeedTarget(it.Preset, job);
                if (seedShort <= 0) { Fail(it, "Could not read the picture size (ffprobe)."); return; }
                if (it.Preset.Source == MediaKind.Video) { ConvertSeedVideo(it, job, seedShort); return; }
                // picture: SeedVR2 restores it to the frame size, then it is converted like any picture
                seedPic = SeedEngine.BuildQuickImage(job, seedShort, out serr);
                if (seedPic == null) { Fail(it, serr); return; }
                SetRow(it, "SeedVR2…");
                code = SeedEngine.RunQuick(seedPic, false, pr => { it.Progress = pr * 0.9; SetRow(it, "SeedVR2  " + (int)Math.Round(pr * 100) + " %"); }, l => { }, () => cancel, out lastErr);
                if (code != 0)
                {
                    SeedEngine.CleanupQuick(seedPic);
                    if (cancel) { it.Done = true; it.Failed = true; SetRow(it, "Cancelled"); return; }
                    Fail(it, "SeedVR2 failed. Full log: " + Path.Combine(Path.GetTempPath(), "FFmpegForge-SeedVR2-last.log") + "\n\n" + (lastErr ?? "").Trim()); return;
                }
                job = new Job { Path = seedPic.SeedOut, Kind = MediaKind.Image };
                Runner.Probe(job);
            }
            SetRow(it, "Checking the GPU…");
            var s = QuickConvert.SettingsFor(it.Preset, job, out serr);
            if (s == null) { Fail(it, serr); return; }
            it.Output = QuickConvert.OutputPath(it.Path, s, it.Preset.Suffix, it.Preset.Heic ? "heic" : null);
            // HEIC: the GPU writes one HEVC frame into a temporary MP4, HeifWriter turns it into the .heic file
            string target = it.Preset.Heic ? Path.Combine(Path.GetTempPath(), "FFmpegForge-heic-" + Guid.NewGuid().ToString("N").Substring(0, 8) + ".mp4") : it.Output;
            double expected; string err;
            string args = CommandBuilder.Build(job, s, target, out expected, out err);
            if (args == null) { Fail(it, err ?? "This file cannot be converted with this preset."); return; }
            string tag = (s.ScaleEnabled ? (s.ScaleType == "fsr" ? "FSR" : "GPU scaling") : "") + (s.GpuName != null ? (s.ScaleEnabled ? " + " : "") + s.GpuName : "");
            SetRow(it, "0 %");
            long lastUi = 0; var sw = Stopwatch.StartNew();
            try
            {
                code = Runner.Run(args, expected, p =>
                {
                    it.Progress = p;
                    long now = sw.ElapsedMilliseconds;
                    if (now - lastUi < 200 && p < 1) return;
                    lastUi = now;
                    SetRow(it, (int)Math.Round(p * 100) + " %" + (tag.Length > 0 ? "  ·  " + tag : ""));
                }, l => { }, () => cancel, out lastErr);
            }
            catch (Exception ex) { code = -2; lastErr = ex.Message; }
            if (it.Preset.Heic)
            {
                if (code == 0 && File.Exists(target))
                    try { string herr = HeifWriter.FromMp4(target, it.Output, 0, 0, false); if (herr != null) { code = 3; lastErr = herr; } }
                    catch (Exception ex) { code = 3; lastErr = "HEIC: " + ex.Message; }
                try { if (File.Exists(target)) File.Delete(target); } catch { }
            }
            if (code != 0 && !cancel && (s.ScaleEnabled || s.ForceVulkan))
                lastErr = "GPU processing failed (FSR / scaling and Vulkan encoders need a Vulkan 1.3 graphics driver; very large frames need a GPU that accepts them).\n\n" + (lastErr ?? "");
            if (seedPic != null) SeedEngine.CleanupQuick(seedPic);
            if (code == 0 && File.Exists(it.Output) && new FileInfo(it.Output).Length > 0)
            {
                it.Done = true; it.Progress = 1;
                lastFolder = it.Output;
                SetRow(it, "Done  ·  " + Path.GetFileName(it.Output));
                return;
            }
            try { if (File.Exists(it.Output)) File.Delete(it.Output); } catch { }
            if (cancel) { it.Done = true; it.Failed = true; SetRow(it, "Cancelled"); return; }
            Fail(it, string.IsNullOrWhiteSpace(lastErr) ? "FFmpeg stopped with code " + code + "." : lastErr.Trim());
        }

        static readonly object seedInstallLock = new object();

        /// 3.0.1.5: SeedVR2 is installed on first use. Asks once, runs the installer from the "installers" folder (official
        /// SeedVR2 command line, uv + Python 3.12, PyTorch CUDA: about 4 GB) in a console window and waits for it.
        bool EnsureSeed(Item it, out string error)
        {
            error = null;
            lock (seedInstallLock)
            {
                if (SeedEngine.Ready) return true;
                if (!AppPaths.IsWindows) { error = "SeedVR2 is installed from FFmpeg Forge on Windows (SeedVR2 section > Install SeedVR2)."; return false; }
                string root = SeedEngine.DefaultInstallDir;
                DialogResult answer = DialogResult.No;
                Invoke((Action)(() =>
                {
                    answer = MessageBox.Show(this,
                        "SeedVR2 is not installed yet. FFmpeg Forge can install it now in:\n" + root + "\n\n" +
                        "Download: about 4 GB (the official SeedVR2 command line, Python 3.12 and PyTorch with CUDA), then the " +
                        "SeedVR2 1.4B model (2.9 GB) on the first conversion. A console window shows the progress; the conversion " +
                        "starts as soon as the installation is finished (close the console window when it says \"SeedVR2 is installed\").\n\nInstall SeedVR2 now?",
                        AppInfo.Name + " — SeedVR2", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                }));
                if (answer != DialogResult.Yes) { error = "SeedVR2 is not installed (installation declined). Install it from FFmpeg Forge: SeedVR2 section > Install SeedVR2."; return false; }
                try
                {
                    SetRow(it, "Installing SeedVR2 (console window)…");
                    string bat = SeedEngine.WriteInstaller(root);
                    var p = Installers.RunBatch(bat, root);
                    if (p != null) while (!p.WaitForExit(500)) if (cancel) { error = "Cancelled"; return false; }
                    SeedEngine.Dir = root;
                }
                catch (Exception ex) { error = "Could not install SeedVR2: " + ex.Message; return false; }
                if (!SeedEngine.Ready) { error = "The SeedVR2 installation did not finish (see its console window). Run it again from FFmpeg Forge: SeedVR2 section > Install SeedVR2."; return false; }
                return true;
            }
        }

        /// 3.0.1.5: SeedVR2 1.4B on a video, exported directly: SeedVR2's frames go straight into the final GPU
        /// encode (no picture files, no intermediate video, one compression).
        void ConvertSeedVideo(Item it, Job job, int target)
        {
            string serr, lastErr;
            SetRow(it, "Checking the GPU…");
            var s = QuickConvert.SettingsFor(it.Preset, job, out serr);
            if (s == null) { Fail(it, serr); return; }
            s.ScaleEnabled = false;
            it.Output = QuickConvert.OutputPath(it.Path, s, it.Preset.Suffix);
            var pre = new List<string>(); var post = new List<string>();
            QuickConvert.SeedEncode(it.Preset, s, job, it.Output, pre, post);
            var plan = SeedEngine.BuildQuickVideo(job, target, pre, post, it.Output, out serr);
            if (plan == null) { Fail(it, serr); return; }
            string tag = "SeedVR2 1.4B" + (s.GpuName != null ? " + " + s.GpuName : "");
            SetRow(it, "0 %  ·  " + tag + " (first run: model download)");
            long lastUi = 0; var sw = Stopwatch.StartNew();
            int code;
            try
            {
                code = SeedEngine.RunQuick(plan, true, pr =>
                {
                    it.Progress = pr;
                    long now = sw.ElapsedMilliseconds;
                    if (now - lastUi < 300 && pr < 1) return;
                    lastUi = now;
                    SetRow(it, (int)Math.Round(pr * 100) + " %  ·  " + tag);
                }, l => { }, () => cancel, out lastErr);
            }
            catch (Exception ex) { code = -2; lastErr = ex.Message; }
            if (code == 0 && File.Exists(it.Output) && new FileInfo(it.Output).Length > 0 && (lastErr == null || !lastErr.Contains("Final encode:")))
            {
                it.Done = true; it.Progress = 1;
                lastFolder = it.Output;
                SetRow(it, "Done  ·  " + Path.GetFileName(it.Output));
                return;
            }
            try { if (File.Exists(it.Output)) File.Delete(it.Output); } catch { }
            if (cancel) { it.Done = true; it.Failed = true; SetRow(it, "Cancelled"); return; }
            Fail(it, "SeedVR2 export failed (SeedVR2 needs an NVIDIA GPU with CUDA and SeedVR2 installed from FFmpeg Forge). Full log: " +
                     Path.Combine(Path.GetTempPath(), "FFmpegForge-SeedVR2-last.log") + "\n\n" + (lastErr ?? "").Trim());
        }

        void Fail(Item it, string why)
        {
            it.Done = true; it.Failed = true;
            UI(() => { if (it.Row != null) it.Row.ToolTipText = why; });
            lock (errors) errors[it] = why;
            it.Output = null;
            SetRow(it, "Failed");
        }

        readonly Dictionary<Item, string> errors = new Dictionary<Item, string>();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            list.ShowItemToolTips = true;
            list.DoubleClick += (s, e2) =>
            {
                if (list.SelectedItems.Count != 1) return;
                var it = (Item)list.SelectedItems[0].Tag;
                string why;
                lock (errors) if (it.Failed && errors.TryGetValue(it, out why))
                    MessageBox.Show(this, Path.GetFileName(it.Path) + "\n\n" + (why.Length > 1500 ? why.Substring(why.Length - 1500) : why), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };
        }

        static void Reveal(string path)
        {
            try
            {
                if (AppPaths.IsWindows) Process.Start(new ProcessStartInfo(Installers.WindowsDir("explorer.exe"), "/select,\"" + path + "\"") { UseShellExecute = true });
                else Process.Start(new ProcessStartInfo(AppPaths.IsMac ? "open" : "xdg-open", "\"" + (Directory.Exists(path) ? path : Path.GetDirectoryName(path)) + "\"") { UseShellExecute = false });
            }
            catch { }
        }
    }

    /// Slim themed progress bar (cyan → indigo).
    /// 3.0.1.4: resolution (or preset) chosen after clicking a codec in the Explorer menu.
    public class PickForm : Form
    {
        public string Choice;
        readonly Label count;
        readonly List<string> files;

        public PickForm(string title, List<KeyValuePair<string, string>> choices, List<string> files)
        {
            this.files = files;
            Text = AppInfo.Name + " — " + title;
            Font = new Font("Segoe UI", 9f);
            BackColor = Theme.Bg; ForeColor = Theme.Text;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; MinimizeBox = false; ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen; TopMost = true; KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            int w = Theme.S(choices.Max(c => c.Value.Length) > 46 ? 440 : 340), y = Theme.S(14), bh = Theme.S(34), gap = Theme.S(6);
            var head = new Label { Text = title, Font = new Font("Segoe UI Semibold", 12f), AutoSize = false, Location = new Point(Theme.S(16), y), Size = new Size(w - Theme.S(32), Theme.S(26)), ForeColor = Theme.Text };
            Controls.Add(head); y += Theme.S(28);
            count = new Label { AutoSize = false, Location = new Point(Theme.S(16), y), Size = new Size(w - Theme.S(32), Theme.S(18)), ForeColor = Theme.Muted };
            Controls.Add(count); y += Theme.S(26);
            foreach (var c in choices)
            {
                var b = new FlatBtn(c.Value) { Location = new Point(Theme.S(16), y), Size = new Size(w - Theme.S(32), bh), Tag = c.Key };
                b.Click += (s, e) => { Choice = (string)((Control)s).Tag; DialogResult = DialogResult.OK; Close(); };
                Controls.Add(b); y += bh + gap;
            }
            y += Theme.S(6);
            var cancel = new FlatBtn("Cancel") { Location = new Point(w - Theme.S(16) - Theme.S(100), y), Size = new Size(Theme.S(100), bh) };
            cancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancel); y += bh + Theme.S(14);
            ClientSize = new Size(w, y);
            KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); } };
            var t = new System.Windows.Forms.Timer { Interval = 300 };     // files of the same right-click keep arriving
            t.Tick += (s, e) => UpdateCount();
            t.Start();
            Disposed += (s, e) => { t.Stop(); t.Dispose(); };
            UpdateCount();
        }

        void UpdateCount()
        {
            count.Text = files.Count == 1 ? System.IO.Path.GetFileName(files[0]) : files.Count + " files";
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); DarkTitle.Apply(Handle); }
        protected override void OnShown(EventArgs e) { base.OnShown(e); Activate(); }
    }

    public class ProgressBar2 : Control
    {
        double v;
        public double Value { get { return v; } set { v = Math.Max(0, Math.Min(1, value)); Invalidate(); } }
        public ProgressBar2() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Theme.Side);
            var r = new RectangleF(0, 0, Width - 1, Height - 1);
            using (var p = Theme.Round(r, Height / 2f)) using (var b = new SolidBrush(Theme.Card)) g.FillPath(b, p);
            if (v > 0)
            {
                var f = new RectangleF(0, 0, Math.Max(Height, (float)(r.Width * v)), r.Height);
                using (var p = Theme.Round(f, Height / 2f))
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(new RectangleF(0, 0, Math.Max(1, Width), Height), Theme.Cyan, Theme.Indigo, 0f))
                    g.FillPath(b, p);
            }
        }
    }
}
