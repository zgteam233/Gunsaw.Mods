# Gunsaw Mod API

A standalone BepInEx 5 plugin that centralizes stable APIs for Gunsaw mods. It targets `netstandard2.0` and requires the API plugin to load before dependent mods.

## Build and install

Build from the workspace:

```powershell
dotnet build .\Gunsaw.ModApi\Gunsaw.ModApi.slnx -c Release
```

Copy `Gunsaw.ModApi.dll` from `bin\Release\netstandard2.0` into a folder under `C:\gunsaw-demo-win\BepInEx\plugins`. Install each dependent mod separately; the API assembly is intentionally not copied into their output folders.

## API surface

Consumers reference `Gunsaw.ModApi.dll`, declare a hard BepInEx dependency on `GunsawApi.PluginGuid` with minimum version `GunsawApi.ApiVersion`, then access `GunsawApi.Current` from their plugin lifecycle.

`IGunsawApi` provides:

- `CreateContext`: mod-scoped logging without exposing BepInEx logger types.
- `Characters`: character catalog snapshots and temporary/permanent unlock operations backed by the game's `charUnlocked{index}` preferences.
- `GameState`: availability, pause state, pause/unpause, restart, and return-to-menu operations backed by `GameManager`.
- `Missions`: progress, mission metadata, and unlock-checked mission loading backed by `MissionSelect`.
- `Player` and `Weapons`: read-only snapshots sourced from `PlayerScript`, `BodyScript`, `GameManager`, and `WeaponPreset`.
- `GameResources`: footstep and splash sound access sourced from `ResourceManager`, using the API's stable `SurfaceType` enum.
- `Scenes`: active scene, scene-loaded notifications, and scene loading through `SceneLoader`.
- `Localization`: ordered translator registration, TMP/legacy text processors, and refresh of loaded scene text. The shared plugin owns the Harmony hooks.
- `Assets`: typed Unity `Resources.Load` lookup.

The public game-facing API uses snapshots and semantic methods rather than exposing mutable game singletons or save keys. The provider currently adapts `GameManager`, `MainMenuManager`, `SceneLoader`, `MissionSelect`, `PlayerScript`, `BodyScript`, `WeaponPreset`, and `ResourceManager`; a capability should be added only when the game's implementation supports it.
