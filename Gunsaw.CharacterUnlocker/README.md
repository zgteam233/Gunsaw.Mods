# Gunsaw.CharacterUnlocker

A BepInEx plugin for Gunsaw that temporarily unlocks the character roster for the current session and restores the previous state on shutdown.

## Build and install

Build with:

```powershell
dotnet build .\Gunsaw.CharacterUnlocker.slnx -c Release
```

Install `Gunsaw.ModApi.dll` and `Gunsaw.CharacterUnlocker.dll` as separate plugins under `C:\gunsaw-demo-win\BepInEx\plugins`. CharacterUnlocker has a hard dependency on Gunsaw Mod API 1.0.0 or newer.
