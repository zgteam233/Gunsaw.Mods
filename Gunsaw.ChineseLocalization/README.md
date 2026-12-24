# Gunsaw Chinese Localization

A BepInEx 5 plugin that translates Gunsaw's Unity UI text at runtime without
modifying the game's assemblies or asset files.

## Build

The project expects the game at `C:\gunsaw-demo-win` and BepInEx 5 under that
directory. Build with:

```powershell
dotnet build .\Gunsaw.ChineseLocalization.slnx -c Release
```

The build output contains the plugin DLL, `Newtonsoft.Json.dll`, `zh_cn.json`,
and the `Fonts` folder. Copy those files and the folder together into a folder
under the game's `BepInEx\plugins` directory to install. Also install
`Gunsaw.ModApi.dll` as a separate plugin under `BepInEx\plugins`; this mod has a
hard dependency on Gunsaw Mod API 1.0.0 or newer.

## Text catalog and fonts

The plugin hooks TextMeshPro and Unity UI text assignments and scans loaded
scenes for serialized text. All catalog entries are in `zh_cn.json`; every
translation is currently blank, so the mod leaves the game's text unchanged.
The catalog includes strings found in code and serialized Unity scenes,
prefabs, and assets, including object names and dialogue/data fields. Text baked
into images and strings assembled only from runtime values may not be present.

The plugin bundles GNU Unifont (`Fonts\unifont-18.0.02.otf`) and builds a
dynamic TextMeshPro fallback at runtime. Unity UI text uses the same bundled
font.