# Stop the Convoy

Stop the Convoy is a Unity prototype for Android, iOS and the web.

## Open
- Unity 6000.3.30f1 with the Android, iOS and WebGL build support modules. Open the folder in Unity Hub, or `unity open .`.
- Git LFS before the first clone or pull: `git lfs install`. Binaries (images, audio, fonts, models) are stored there.
- The scene to play: `Assets/_Project/Content/Scenes/Main.unity`.
- Android build: File › Build Profiles › Android › Build. The Player settings make an IL2CPP ARM64 APK signed with the debug key.

## Code
- `Assets/_Project/Code/<Area>/`: one assembly per area. `Shared` references nothing; every other area references `Shared` and only the areas ranked below it in `Code/Editor/Guards/AssemblyRules.cs` (`Game` below `UI`). The `Editor` assembly holds the Editor code and its EditMode tests; `AssemblyGuard` checks the references and that every menu and component sits under the product's own menu.
- `Assets/_Project/Content/<Type>/`: art, audio, prefabs, scenes and settings.
- Import defaults (Edit › Project Settings › Preset Manager, presets in `Content/Configs/Editor/ImportPresets/`): a sprite under `Content/Art/UI/` imports without mipmaps and packs into `Content/Art/UI/UiAtlas`; a sound under `Content/Audio/Sfx/` imports mono, Decompress On Load, Vorbis. A preset applies when a file is first imported.
- App icon: `Content/Art/Icons/ico_app.png` is a placeholder; replace the file with the game's icon (1024 px).
- UI Toolkit: `Content/UI/PanelSettings.asset` (scaled from a 1080 px short side) with the theme `Content/UI/Theme.tss`; colours, spacing and type sizes are the variables of `Content/UI/Tokens.uss`.
- Analyzer rules: `Assets/Default.globalconfig`; each area's `.globalconfig` beside its `.asmdef` starts with a copy of it (`python3 scripts/analyzer-config.py` rewrites the copies). Layout: `.editorconfig`; `scripts/format.sh` fixes it in the files the branch changed (`--all`: every file).
- Tests: Window › General › Test Runner, or from a shell with the project closed: `<Unity> -batchmode -projectPath . -runTests -testPlatform EditMode`.

## Checks
`.github/workflows/checks.yml` runs `scripts/ci/` on every push and pull request: meta files, duplicate GUIDs, conflict markers, large files outside LFS, tracked secrets, namespaces, analyzer config of the areas, code policy and C# layout. Each script runs locally too. CI doesn't open Unity: the tests run locally.

`scripts/ci/code-policy.json` lists the APIs the code avoids, each with its reason; a deliberate exception goes to `scripts/ci/code-policy.allow` with why.

## Docs
- `docs/dependencies.md`: every dependency that isn't Unity's own, with its version and licence.
