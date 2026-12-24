# Gunsaw Shared Mod API - Development Plan

## Overview
Create a BepInEx plugin that centralizes reusable Gunsaw and Unity mod services, then migrate CharacterUnlocker and ChineseLocalization to depend on it.

## Task Breakdown

### Task 1: Create the shared API plugin
- **ID**: shared-api
- **type**: default
- **Description**: Add a netstandard2.0 BepInEx 5 plugin with a versioned public API and a required dependency ID. Implement common logging/context, game preference and character-unlock access, game/scene lifecycle, mission/scene access, and shared text-translation hooks for TMP and legacy Unity UI text. Inspect and wrap only stable, useful portions of `GameManager`, `MainMenuManager`, `SceneLoader`, `MissionSelect`, `MissionManager`, `PlayerScript`, `BodyScript`, `WeaponPreset`, `WeaponScript`, and `ResourceManager`; keep Unity/game implementation types internal. Add focused tests for service logic using fake backends and require at least 90% coverage of testable service code.
- **File Scope**: `Gunsaw.ModApi/**`, `Gunsaw.ModApi.Tests/**`, `Gunsaw.ModApi.slnx`
- **Dependencies**: None
- **Test Command**: `dotnet test .\Gunsaw.ModApi.Tests\Gunsaw.ModApi.Tests.csproj -c Release --collect:"XPlat Code Coverage" --settings .\Gunsaw.ModApi.Tests\coverage.runsettings`
- **Test Focus**: API availability/versioning; character preference reads/writes and save behavior; scene/game readiness and absent-manager cases; translator registration order and disposal; text hook dispatch; no volatile game singleton/component types in public signatures beyond stable Unity text/asset types required by callbacks.

### Task 2: Migrate CharacterUnlocker
- **ID**: migrate-character-unlocker
- **type**: default
- **Description**: Replace direct `PlayerPrefs` access with the shared API's character/progression service, declare the hard dependency on the API plugin, and preserve the current temporary unlock-and-restore behavior.
- **File Scope**: `Gunsaw.CharacterUnlocker\CharacterUnlocker.cs`, `Gunsaw.CharacterUnlocker\Plugin.cs`, `Gunsaw.CharacterUnlocker\Gunsaw.CharacterUnlocker.csproj`
- **Dependencies**: depends on shared-api
- **Test Command**: `dotnet test .\Gunsaw.ModApi.Tests\Gunsaw.ModApi.Tests.csproj -c Release --collect:"XPlat Code Coverage" --settings .\Gunsaw.ModApi.Tests\coverage.runsettings`
- **Test Focus**: all existing character slots are backed up once, unlocked, saved, and restored on shutdown; repeated restore is safe; missing API dependency is reported by BepInEx.

### Task 3: Migrate ChineseLocalization
- **ID**: migrate-chinese-localization
- **type**: default
- **Description**: Replace the mod-owned Harmony setter patches and scene subscription with the shared localization/lifecycle API. Keep the Chinese catalog, font loading, glyph fallback, and Chinese-specific layout behavior in this mod; register translation and text-processing callbacks through the shared API. Declare the API plugin dependency.
- **File Scope**: `Gunsaw.ChineseLocalization\Plugin.cs`, `Gunsaw.ChineseLocalization\TextLocalization.cs`, `Gunsaw.ChineseLocalization\Gunsaw.ChineseLocalization.csproj`
- **Dependencies**: depends on shared-api
- **Test Command**: `dotnet test .\Gunsaw.ModApi.Tests\Gunsaw.ModApi.Tests.csproj -c Release --collect:"XPlat Code Coverage" --settings .\Gunsaw.ModApi.Tests\coverage.runsettings`
- **Test Focus**: exact, prefix, suffix, and pattern translations; callback cleanup; existing-scene refresh; text/font processing; no duplicate Harmony patches or direct ownership of shared scene/text hooks.

### Task 4: Validate deployment and integration
- **ID**: validate-shared-api
- **type**: default
- **Description**: Build the API and both consumers in Release, verify project references and BepInEx load ordering, review deployment outputs, and check the installed-game loader log where a safe game launch is available. Do not copy files into the game installation as part of validation.
- **File Scope**: all three project files and their test project; no game-install files
- **Dependencies**: depends on migrate-character-unlocker, migrate-chinese-localization
- **Test Command**: `dotnet build .\Gunsaw.ModApi\Gunsaw.ModApi.csproj -c Release --nologo; dotnet build .\Gunsaw.CharacterUnlocker\Gunsaw.CharacterUnlocker.slnx -c Release --nologo; dotnet build .\Gunsaw.ChineseLocalization\Gunsaw.ChineseLocalization.slnx -c Release --nologo; dotnet test .\Gunsaw.ModApi.Tests\Gunsaw.ModApi.Tests.csproj -c Release --collect:"XPlat Code Coverage" --settings .\Gunsaw.ModApi.Tests\coverage.runsettings`
- **Test Focus**: clean Release builds; API DLL is separately deployable and not duplicated into consumer plugin folders; consumers require the API plugin; testable API logic reaches at least 90% coverage; runtime logs contain no missing-dependency or duplicate-patch errors.

## Acceptance Criteria
- [ ] A standalone BepInEx API plugin exposes a versioned, documented public contract and keeps volatile game/Unity implementation details internal.
- [ ] CharacterUnlocker and ChineseLocalization use the shared API rather than owning duplicated game/text hooks.
- [ ] Existing unlock/restore, translation, font fallback, and layout behavior is preserved.
- [ ] The API's tested service logic has at least 90% coverage.
- [ ] All three projects build in Release and consumers declare the API dependency.
- [ ] No game installation files are changed by the implementation or validation.

## Technical Notes
- Both consumers target `netstandard2.0`; the installed game is Unity 2021.1.16.16457987 with Mono CLR 4.0.30319, BepInEx 5.4.23.6, and Harmony.
- The current mods directly use BepInEx logging, Unity `PlayerPrefs`, Harmony, `SceneManager`, `TMP_Text`, and Unity UI `Text`. The game assembly confirms reusable surfaces in `GameManager`, `MainMenuManager`, `SceneLoader`, `MissionSelect`, `MissionManager`, `PlayerScript`, `BodyScript`, `WeaponPreset`, `WeaponScript`, and `ResourceManager`.
- Use a hard BepInEx dependency and a project reference with copy-local disabled so the shared API remains a separately installed plugin.
- Do not expose raw `PlayerPrefs` keys or mutable game singleton/component types as the main API. Use semantic service contracts, capability checks, and explicit unavailable states.
- The bundled Chinese font and translation data stay owned by ChineseLocalization; the shared API owns only common translation dispatch and Unity text hooks.
- This is game-specific and not supplied by BepInEx itself; BepInEx remains the existing maintained loader and dependency mechanism.
- No UI work is required.
