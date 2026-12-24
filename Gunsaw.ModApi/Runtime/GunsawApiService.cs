using System;
using BepInEx.Logging;

namespace Gunsaw.ModApi.Runtime;

internal sealed class GunsawApiService : IGunsawApi
{
    private readonly ManualLogSource _logger;

    internal GunsawApiService(ManualLogSource logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        GameState = new GameStateService();
        Characters = new CharacterService(new UnityCharacterPreferenceStore());
        Missions = new MissionService();
        Player = new PlayerService();
        Weapons = new WeaponService();
        GameResources = new GameResourcesService();
        Scenes = new SceneService();
        Localization = new TextLocalizationService();
        Assets = new AssetService();
    }

    public string Version => GunsawApi.ApiVersion;
    public IGameStateService GameState { get; }
    public ICharacterService Characters { get; }
    public IMissionService Missions { get; }
    public IPlayerService Player { get; }
    public IWeaponService Weapons { get; }
    public IGameResourcesService GameResources { get; }
    public ISceneService Scenes { get; }
    public ITextLocalizationService Localization { get; }
    public IAssetService Assets { get; }

    public IModContext CreateContext(string modId)
    {
        return new ModContext(modId, _logger);
    }
}
