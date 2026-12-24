using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gunsaw.ModApi.Runtime;

internal sealed class GameStateService : IGameStateService
{
    public bool IsReady => GameManager.main != null;

    public bool TryGetPaused(out bool paused)
    {
        GameManager manager = GameManager.main;
        if (manager == null)
        {
            paused = false;
            return false;
        }

        paused = manager.paused;
        return true;
    }

    public bool TrySetPaused(bool paused)
    {
        GameManager manager = GameManager.main;
        if (manager == null)
        {
            return false;
        }

        if (paused)
        {
            manager.Pause();
        }
        else
        {
            manager.UnPause();
        }

        return manager.paused == paused;
    }

    public bool TryRestart()
    {
        GameManager manager = GameManager.main;
        if (manager == null || SceneLoader.main == null)
        {
            return false;
        }

        manager.Restart();
        return true;
    }

    public bool TryReturnToMainMenu()
    {
        GameManager manager = GameManager.main;
        if (manager == null || SceneLoader.main == null)
        {
            return false;
        }

        manager.MainMenu();
        return true;
    }
}

internal sealed class MissionService : IMissionService
{
    public int Progress => PlayerPrefs.GetInt("progress");

    public bool TryGetMissions(out IReadOnlyList<MissionInfo> missions)
    {
        MissionSelect manager = MissionSelect.main;
        if (manager == null || manager.missions == null)
        {
            missions = Array.Empty<MissionInfo>();
            return false;
        }

        missions = manager.missions
            .Where(mission => mission != null)
            .Select(mission => new MissionInfo(
                mission.name,
                mission.description,
                mission.sceneName,
                mission.progressReq))
            .ToArray();
        return true;
    }

    public bool TryLoadMission(int index)
    {
        MissionSelect manager = MissionSelect.main;
        if (manager == null
            || manager.missions == null
            || index < 0
            || index >= manager.missions.Count
            || manager.missions[index] == null
            || manager.missions[index].progressReq > Progress
            || SceneLoader.main == null)
        {
            return false;
        }

        manager.TryLoadMission(index);
        return true;
    }
}

internal sealed class PlayerService : IPlayerService
{
    public bool TryGetPlayer(out PlayerSnapshot player)
    {
        PlayerScript playerScript = PlayerScript.player;
        BodyScript body = playerScript == null ? null : playerScript.bodyScript;
        if (body == null)
        {
            player = null;
            return false;
        }

        string weaponName = null;
        int slot = body.currentWeapon;
        if (body.weapons != null && slot >= 0 && slot < body.weapons.Count && body.weapons[slot] != null)
        {
            weaponName = body.weapons[slot].name;
        }

        player = new PlayerSnapshot(
            body.characterName,
            body.speciesName,
            body.isAlive,
            body.health,
            slot,
            weaponName);
        return true;
    }
}

internal sealed class WeaponService : IWeaponService
{
    public bool TryGetAvailableWeapons(out IReadOnlyList<WeaponInfo> weapons)
    {
        GameManager manager = GameManager.main;
        if (manager == null || manager.allWeapons == null)
        {
            weapons = Array.Empty<WeaponInfo>();
            return false;
        }

        weapons = manager.allWeapons
            .Where(weapon => weapon != null)
            .Select(weapon => new WeaponInfo(
                weapon.name,
                weapon.damage,
                weapon.range,
                weapon.fireDelay,
                weapon.magSize,
                weapon.ammoType))
            .ToArray();
        return true;
    }
}

internal sealed class GameResourcesService : IGameResourcesService
{
    public bool TryGetFootstepSound(SurfaceType surface, out AudioClip sound)
    {
        ResourceManager manager = ResourceManager.main;
        if (manager == null
            || !TryMapSurface(surface, out SType gameSurface)
            || manager.footStepSounds == null
            || !manager.footStepSounds.TryGetValue(gameSurface, out AudioClip[] sounds)
            || sounds == null
            || sounds.Length == 0)
        {
            sound = null;
            return false;
        }

        sound = manager.FootSound(gameSurface);
        return sound != null;
    }

    public bool TryGetSplashSound(int splashType, out AudioClip sound)
    {
        ResourceManager manager = ResourceManager.main;
        if (manager == null
            || manager.splashSounds == null
            || !manager.splashSounds.TryGetValue(splashType, out AudioClip[] sounds)
            || sounds == null
            || sounds.Length == 0)
        {
            sound = null;
            return false;
        }

        sound = manager.SplashSound(splashType);
        return sound != null;
    }

    private static bool TryMapSurface(SurfaceType surface, out SType gameSurface)
    {
        switch (surface)
        {
            case SurfaceType.Pavement:
                gameSurface = SType.Pavement;
                return true;
            case SurfaceType.Gravel:
                gameSurface = SType.Gravel;
                return true;
            case SurfaceType.Wood:
                gameSurface = SType.Wood;
                return true;
            case SurfaceType.Metal:
                gameSurface = SType.Metal;
                return true;
            case SurfaceType.Body:
                gameSurface = SType.Body;
                return true;
            case SurfaceType.Snow:
                gameSurface = SType.Snow;
                return true;
            case SurfaceType.Chainlink:
                gameSurface = SType.Chainlink;
                return true;
            case SurfaceType.Ice:
                gameSurface = SType.Ice;
                return true;
            default:
                gameSurface = default(SType);
                return false;
        }
    }
}

internal sealed class AssetService : IAssetService
{
    public bool TryLoad<T>(string resourcePath, out T asset) where T : UnityEngine.Object
    {
        if (string.IsNullOrWhiteSpace(resourcePath))
        {
            throw new ArgumentException("A resource path is required.", nameof(resourcePath));
        }

        asset = Resources.Load<T>(resourcePath);
        return asset != null;
    }
}
