# Stop the Convoy

A one-level mobile 2D shooter made in Unity. A chain of robots crawls along a winding route towards the reactor; a fixed turret has to destroy every module before one of them gets there. Each hit damages a single module, a destroyed module disappears and the gap stays, the rest keep moving. The yellow explosive module damages its neighbours when it blows up. The robot closest to the reactor is circled in red with a "!". A run lasts 30–60 seconds, and a tap restarts it at once.

- Web: https://stop-the-convoy.pages.dev
- APK and the project archive: https://drive.google.com/drive/folders/1a4yYNPZ4WpItn8C_CrRBwM5UZt_KBuiM

## How to play
- **Point** (default): touch and hold. The turret turns to your finger and fires while you hold it. The aim line runs from the barrel through the finger to the screen edge, and the robot it crosses first is bracketed.
- **Dial**: drag sideways to turn the barrel, hold to fire. The finger works like a knob: the barrel turns by how far the finger moves, not towards where it is.
- **Settings**: the gear at the top right. The aiming mode, the number of robots and explosive modules, chain speed, HP, blast damage and reach, fire rate. "OK · RESTART" applies them and restarts the level; "RESET TO DEFAULTS" goes back to the config values.

## Balance
HP: light 31, armored 62, explosive 17; blast damage 5; chain speed 0.7. An accurate run wins in about 40–45 seconds, a passive one is lost at 57 seconds. The values live in `Content/Configs/Settings/TuningConfig.asset`, and the Settings panel overrides them until the app restarts.

## Open
- Unity 6000.3.30f1 with the Android and WebGL build support modules. Open the folder in Unity Hub, or `unity open .`.
- Git LFS before the first clone or pull: `git lfs install`. Binaries (images, audio, fonts, models) are stored there.
- The scene to play: `Assets/_Project/Content/Scenes/Main.unity`.

## Builds
Menu **Stop the Convoy › Build › Android Release / Android Dev / Web Release / Web Dev**. Each item builds its Build Profile from `Assets/_Project/Content/Configs/Editor/BuildProfiles/` into `Builds/<Platform>/<profile>/`.
- Release: Android IL2CPP ARM64 with the Master compiler configuration and LZ4HC; web with Brotli and wasm optimized for Disk Size with LTO. The release Player settings apply for the build only, so no settings file changes.
- Dev: development builds with fast build settings.
- The APK is signed with the debug key.
- On Android the system splash shows the app icon on the game's dark background, without Unity's splash.

### Web template
`Assets/WebGLTemplates/Convoy/` is my own page, with no framework: `index.html`, `TemplateData/style.css` and a small `loader.js`.
- On a phone the canvas fills the screen; the loader shows "STOP THE / CONVOY" with a bar and percent, and leaves once the game has drawn its first frames; in landscape a "ROTATE YOUR PHONE" overlay pauses the game.
- On a desktop the canvas sits in the centre at the window's full height in a phone's proportions, with a fullscreen button; on the left are the title, how to play and a QR code of the page's URL for a phone.
- `_headers` serves the Brotli files on Cloudflare Pages with the right `Content-Encoding`.
- Haptics on the web use `navigator.vibrate` (Chrome on Android; Safari on iPhone has none).

## Code
- `Assets/_Project/Code/<Area>/`: one assembly per area. `Shared` references nothing; every other area references `Shared` and only the areas ranked below it in `Code/Editor/Guards/AssemblyRules.cs` (`Game` below `UI`). The `Editor` assembly holds the Editor code and its EditMode tests; `AssemblyGuard` checks the references and that every menu and component sits under the product's own menu.
- `Assets/_Project/Content/<Type>/`: art, audio, prefabs, scenes and settings.
- Configs: the level (`LevelConfig`), the robot kinds (`RobotConfig`), the turret (`TurretConfig`), the Dial sensitivity (`AimConfig`), the balance (`TuningConfig`) and the effects (`Content/Configs/Feel/`) are ScriptableObjects under `Content/Configs/`; the Settings panel only overrides the balance values. `docs/design.md` lists where each value lives.
- Import defaults (Edit › Project Settings › Preset Manager, presets in `Content/Configs/Editor/ImportPresets/`): a sprite under `Content/Art/UI/` imports without mipmaps and packs into `Content/Art/UI/UiAtlas`; a sound under `Content/Audio/Sfx/` imports mono, Decompress On Load, Vorbis. A preset applies when a file is first imported.
- App icon: `Content/Art/Icons/ico_app.png`; on Android an adaptive icon from `ico_app_adaptive_bg.png` and `ico_app_adaptive_fg.png`.
- UI Toolkit: `Content/UI/PanelSettings.asset` (scaled from a 1080 px short side) with the theme `Content/UI/Theme.tss`; colours, spacing and type sizes are the variables of `Content/UI/Tokens.uss`.
- Analyzer rules: `Assets/Default.globalconfig`; each area's `.globalconfig` beside its `.asmdef` starts with a copy of it (`python3 scripts/analyzer-config.py` rewrites the copies). Layout: `.editorconfig`; `scripts/format.sh` fixes it in the files the branch changed (`--all`: every file).
- Tests: Window › General › Test Runner, or from a shell with the project closed: `<Unity> -batchmode -projectPath . -runTests -testPlatform EditMode`.

## Checks
`.github/workflows/checks.yml` runs `scripts/ci/` on every push and pull request: meta files, duplicate GUIDs, conflict markers, large files outside LFS, tracked secrets, namespaces, analyzer config of the areas, code policy and C# layout. Each script runs locally too. CI doesn't open Unity: the tests run locally.

`scripts/ci/code-policy.json` lists the APIs the code avoids, each with its reason; a deliberate exception goes to `scripts/ci/code-policy.allow` with why.

## Credits
Every sound is CC0: Kenney's sound packs and "Residual World" by SRG774. The font is Orbitron (SIL OFL 1.1), cut and renamed Convoy Display. The full list is in `docs/credits.md`.

## Docs
- `docs/design.md`: the palette, type, glow and timings, and where each value lives.
- `docs/credits.md`: the sounds and their authors.
- `docs/dependencies.md`: every dependency that isn't Unity's own, with its version and licence.
