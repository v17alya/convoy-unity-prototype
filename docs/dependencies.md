# Dependencies

Every dependency that isn't Unity's own: what it is, how it came in, its licence, and where it runs. A new
dependency gets its row in the commit that adds it.

| Name | Version | Way in | Licence | Notice | Licence text | Purpose | Player or Editor | Native parts | Data collected | link.xml | Update source | Seat or paid licence |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| com.gustavopsantos.reflex | 14.5.0 | OpenUPM scoped registry | MIT | yes | `docs/licences/Reflex.txt` | the DI container of the composition root | player | none | none | the project's runtime assemblies kept whole | `scripts/versions.py` (openupm com.gustavopsantos.reflex) | none |
| com.unity.splines | 2.9.2 | Unity registry | Unity Companion License | no | the package (`LICENSE.md`) | the convoy's route, edited in the Scene view | player | none | none | none | Package Manager | none |
| com.kyrylokuzyk.primetween | 1.5.3 | npm scoped registry | PrimeTween's own: binary use free, no source or tarball redistributed | no | `docs/licences/PrimeTween.txt` | tweens | player | none | none | none | `scripts/versions.py` (npm com.kyrylokuzyk.primetween) | none |
| com.boxqkrtm.ide.cursor | 2.0.31 | OpenUPM scoped registry | MIT | no | the package | opens scripts in Cursor and writes its .csproj files | Editor | none | none | none | `scripts/versions.py` (openupm com.boxqkrtm.ide.cursor) | none |
| Convoy Display (modified Orbitron) | Orbitron 2.001, the variable font of google/fonts `ofl/orbitron`, cut into static weights 600, 700, 800 and 900, subset to the game's characters and renamed (Reserved Font Name) with fontTools | by hand into `Assets/_Project/Content/UI/Fonts/` (`ConvoyDisplay-*.ttf`) | SIL OFL 1.1 | yes | `Assets/_Project/Content/UI/Fonts/ConvoyDisplay-OFL.txt` | the UI font | player | none | none | none | github.com/google/fonts `ofl/orbitron` | none |
| Microsoft.Unity.Analyzers | 1.28.0 | NuGet by hand into `Assets/_Project/Code/Shared/Analyzers/` | MIT | no | the package | Unity correctness rules in the compile | Editor (compile only) | none | none | none | `scripts/versions.py` | none |
| StyleCop.Analyzers | 1.3.180 | NuGet by hand into `Assets/_Project/Code/Shared/Analyzers/` | MIT | no | the package | member order and file layout rules | Editor (compile only) | none | none | none | `scripts/versions.py` | none |
| Microsoft.CodeAnalysis.CSharp.CodeStyle | matches the Editor's compiler | NuGet by hand into `Assets/_Project/Code/Shared/Analyzers/` | MIT | no | the package | naming and code style rules | Editor (compile only) | none | none | none | `scripts/versions.py` | none |
| Microsoft.CodeAnalysis.NetAnalyzers | 8.0.0 | NuGet by hand into `Assets/_Project/Code/Shared/Analyzers/` | MIT | no | the package | culture-safe text rules | Editor (compile only) | none | none | none | `scripts/versions.py` | none |
| qrcode-generator | 2.0.4 | npm tarball by hand: `dist/qrcode.js` copied unchanged into `Assets/WebGLTemplates/Convoy/TemplateData/` | MIT | yes | `Assets/WebGLTemplates/Convoy/TemplateData/qrcode-generator-LICENSE.txt` | the QR code of the page URL on the desktop web page | web page (template), not the player | none | none | none | npm qrcode-generator | none |
