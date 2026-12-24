# AGENTS.md - Your Workspace

项目1: C:\source\repos\Gunsaw.Mods\Gunsaw.CharacterUnlocker
项目2: C:\source\repos\Gunsaw.Mods\Gunsaw.ChineseLocalization
共享 API Mod: C:\source\repos\Gunsaw.Mods\Gunsaw.ModApi
反编译软件: C:\dnSpy-net-win64
游戏本体: C:\gunsaw-demo-win

## Gunsaw Mod 开发约定

- 游戏运行时为 Unity 2021.1.16、Mono；加载器为 BepInEx 5.4.23.6；Mod 目标框架为 `netstandard2.0`。
- 新增 Mod API 先查看 `Gunsaw.ModApi` 的公共契约。共享插件 GUID 为 `com.github.zgteam233.gunsaw.modapi`，当前最低依赖版本为 `1.0.0`；消费者通过 `BepInDependency` 声明硬依赖。
- `Gunsaw.ModApi.dll` 必须作为独立插件部署到 `C:\gunsaw-demo-win\BepInEx\plugins`，不要复制进消费者 Mod 输出或合并程序集。
- 共享 API 已封装角色解锁、游戏状态、任务、玩家/武器快照、场景、资源、文本本地化和 Mod 日志。避免在消费者直接访问 `PlayerPrefs`、Harmony 文本 setter hook 或游戏单例；游戏内部类型保持在 API 适配层。
- ChineseLocalization 自己持有 `zh_cn.json` 和字体资源；共享 API 负责公共 TMP/UI 文本 hook 与翻译分发。角色临时解锁需恢复启动前状态。
- 游戏程序集位于 `C:\gunsaw-demo-win\Gunsaw_Data\Managed\Assembly-CSharp.dll`。已确认可复用入口包括 `GameManager`、`MainMenuManager`、`SceneLoader`、`MissionSelect`、`PlayerScript`、`BodyScript`、`WeaponPreset` 和 `ResourceManager`；反编译结果仅用于适配，不把可变游戏类型直接加入公共契约。
- Release 构建：`dotnet build .\Gunsaw.ModApi\Gunsaw.ModApi.slnx -c Release`、`dotnet build .\Gunsaw.CharacterUnlocker\Gunsaw.CharacterUnlocker.slnx -c Release`、`dotnet build .\Gunsaw.ChineseLocalization\Gunsaw.ChineseLocalization.slnx -c Release`。
- API 纯逻辑测试：`dotnet test .\Gunsaw.ModApi.Tests\Gunsaw.ModApi.Tests.csproj -c Release --collect:"XPlat Code Coverage" --settings .\Gunsaw.ModApi.Tests\coverage.runsettings`。