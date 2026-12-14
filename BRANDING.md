# FFmpeg Forge — product identity guidelines

These rules apply to every change and every future version of FFmpeg Forge.

## Identity

- The product name is **FFmpeg Forge**, written exactly like this. Code takes it from `AppInfo.Name`; the version
  comes from `AppInfo.Version` (the assembly version in `src/Program.cs`). Never hard-code a version number in the
  interface, in logs or in generated files.
- Tagline: "Convert anything into everything" (`AppInfo.Tagline`).
- Visual identity (4.1): the "Midnight Blue" theme (navy page `#090D18`, cards `#111828`, blue accents `#4D94FF` /
  `#2563EB`) and the blue rounded play logo defined in `src/Controls.cs` (`Theme`, `Header.DrawLogo`; the same artwork
  is in `src/app.ico`), the left navigation bar, banner and switches of `src/Design41.cs`. Section titles are written
  in title case (`Design41.TitleCase`). Since 4.1 the classic design (graphite theme, cyan to indigo accents and the
  forge-spark logo) is the default and both are kept side by side: `Design41.Classic` (from `ui_design=` in
  settings.ini) chooses the colours of `Theme`, the logo of `Header.DrawLogo`, the header and drop zone paint and the
  layout of `MainForm.BuildUI`. `src/app.ico` is the classic icon of the executable, `src/app41.ico` the window icon
  of the 4.1 design. New windows use the same colours, fonts (Segoe UI / Segoe UI Semibold), dark title bar
  (`DarkTitle.Apply`) and buttons (`FlatBtn`).
- Window and message titles: `AppInfo.Name + " — <topic>"`.
- The interface language is English, with consistent names for features (for example "AI Denoiser").

## What the product never contains

- No badges, watermarks, signatures, footers or promotional mentions of code-generation tools or services
  ("built with …", "made with …"), in the interface, the metadata, the manifests, the documentation or the packages.
- No placeholder text, sample data, debug labels or prototype wording in the shipped interface.

## What must always be kept

- `AppInfo.Copyright` and the GNU GPL v3 licence (`LICENSE-GPL-3.0.txt`), with access to the complete source code.
- The licences and attributions of the third-party components: `THIRD-PARTY-NOTICES.txt`, `SHADER_LICENSES.txt`,
  `LICENSE-dovi_tool.txt`, `LICENSE-OptiX.txt`, `FFmpeg/LICENSE.txt` and `FFmpeg/README.txt`, and the list in
  `AppInfo.Bundled` shown in the About window. Update them whenever a component is added, removed or upgraded.
- The names of the third-party technologies and models where the user needs them to understand a feature or its
  licence (FFmpeg, NVIDIA RTX / OptiX, AMD FSR, Dolby Vision, SeedVR2, LTX 2.5, Kandinsky…), used descriptively,
  with their trademarks acknowledged in the notices.
