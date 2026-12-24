using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gunsaw.ModApi;

public static class GunsawApi
{
    public const string PluginGuid = "com.github.zgteam233.gunsaw.modapi";
    public const string ApiVersion = "1.0.0";

    private static IGunsawApi _current;

    public static bool IsAvailable => _current != null;

    public static IGunsawApi Current
    {
        get
        {
            if (_current == null)
            {
                throw new InvalidOperationException("The Gunsaw Mod API plugin is not loaded.");
            }

            return _current;
        }
    }

    internal static void Register(IGunsawApi api)
    {
        if (api == null)
        {
            throw new ArgumentNullException(nameof(api));
        }

        if (_current != null)
        {
            throw new InvalidOperationException("A Gunsaw Mod API provider is already registered.");
        }

        _current = api;
    }

    internal static void Unregister(IGunsawApi api)
    {
        if (ReferenceEquals(_current, api))
        {
            _current = null;
        }
    }
}

public interface IGunsawApi
{
    string Version { get; }
    IGameStateService GameState { get; }
    ICharacterService Characters { get; }
    IMissionService Missions { get; }
    IPlayerService Player { get; }
    IWeaponService Weapons { get; }
    IGameResourcesService GameResources { get; }
    ISceneService Scenes { get; }
    ITextLocalizationService Localization { get; }
    IAssetService Assets { get; }
    IModContext CreateContext(string modId);
}

public interface IModContext
{
    string ModId { get; }
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message);
}

public interface IGameStateService
{
    bool IsReady { get; }
    bool TryGetPaused(out bool paused);
    bool TrySetPaused(bool paused);
    bool TryRestart();
    bool TryReturnToMainMenu();
}

public interface ICharacterService
{
    bool TryGetCharacters(out IReadOnlyList<CharacterInfo> characters);
    bool IsUnlocked(int index);
    void SetUnlocked(int index, bool unlocked);
    bool TryUnlockAllTemporarily(out IDisposable unlockSession);
}

public interface IMissionService
{
    int Progress { get; }
    bool TryGetMissions(out IReadOnlyList<MissionInfo> missions);
    bool TryLoadMission(int index);
}

public interface IPlayerService
{
    bool TryGetPlayer(out PlayerSnapshot player);
}

public interface IWeaponService
{
    bool TryGetAvailableWeapons(out IReadOnlyList<WeaponInfo> weapons);
}

public interface IGameResourcesService
{
    bool TryGetFootstepSound(SurfaceType surface, out AudioClip sound);
    bool TryGetSplashSound(int splashType, out AudioClip sound);
}

public interface ISceneService
{
    event Action<string> SceneLoaded;
    string ActiveScene { get; }
    bool TryLoadScene(string sceneName);
}

public interface ITextLocalizationService
{
    string Translate(string value);
    IDisposable RegisterTranslator(string id, Func<string, string> translator);
    IDisposable RegisterTmpTextProcessor(string id, Action<TMP_Text> processor);
    IDisposable RegisterLegacyTextProcessor(string id, Action<Text> processor);
    void RefreshLoadedTexts();
}

public interface IAssetService
{
    bool TryLoad<T>(string resourcePath, out T asset) where T : UnityEngine.Object;
}

public enum SurfaceType
{
    Pavement,
    Gravel,
    Wood,
    Metal,
    Body,
    Snow,
    Chainlink,
    Ice
}

public sealed class CharacterInfo
{
    public CharacterInfo(int index, string name, string prefabPath, string loreDescription, string gameplayDescription)
    {
        Index = index;
        Name = name;
        PrefabPath = prefabPath;
        LoreDescription = loreDescription;
        GameplayDescription = gameplayDescription;
    }

    public int Index { get; }
    public string Name { get; }
    public string PrefabPath { get; }
    public string LoreDescription { get; }
    public string GameplayDescription { get; }
}

public sealed class MissionInfo
{
    public MissionInfo(string name, string description, string sceneName, int requiredProgress)
    {
        Name = name;
        Description = description;
        SceneName = sceneName;
        RequiredProgress = requiredProgress;
    }

    public string Name { get; }
    public string Description { get; }
    public string SceneName { get; }
    public int RequiredProgress { get; }
}

public sealed class PlayerSnapshot
{
    public PlayerSnapshot(string characterName, string speciesName, bool isAlive, float health, int weaponSlot, string weaponName)
    {
        CharacterName = characterName;
        SpeciesName = speciesName;
        IsAlive = isAlive;
        Health = health;
        WeaponSlot = weaponSlot;
        WeaponName = weaponName;
    }

    public string CharacterName { get; }
    public string SpeciesName { get; }
    public bool IsAlive { get; }
    public float Health { get; }
    public int WeaponSlot { get; }
    public string WeaponName { get; }
}

public sealed class WeaponInfo
{
    public WeaponInfo(string name, float damage, float range, float fireDelay, int magazineSize, int ammoType)
    {
        Name = name;
        Damage = damage;
        Range = range;
        FireDelay = fireDelay;
        MagazineSize = magazineSize;
        AmmoType = ammoType;
    }

    public string Name { get; }
    public float Damage { get; }
    public float Range { get; }
    public float FireDelay { get; }
    public int MagazineSize { get; }
    public int AmmoType { get; }
}
