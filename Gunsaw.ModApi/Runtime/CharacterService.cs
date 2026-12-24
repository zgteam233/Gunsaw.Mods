using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gunsaw.ModApi.Runtime;

internal sealed class CharacterService : ICharacterService
{
    private readonly ICharacterPreferenceStore _preferences;

    internal CharacterService(ICharacterPreferenceStore preferences)
    {
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
    }

    public bool TryGetCharacters(out IReadOnlyList<CharacterInfo> characters)
    {
        MainMenuManager manager = UnityEngine.Object.FindObjectOfType<MainMenuManager>();
        if (manager == null || manager.characters == null)
        {
            characters = Array.Empty<CharacterInfo>();
            return false;
        }

        characters = manager.characters
            .Select((character, index) => new CharacterInfo(
                index,
                character == null ? null : character.name,
                character == null ? null : character.prefabPath,
                character == null ? null : character.loreDescription,
                character == null ? null : character.gameplayDescription))
            .ToArray();
        return true;
    }

    public bool IsUnlocked(int index)
    {
        ValidateIndex(index);
        return _preferences.GetInt(KeyFor(index), 0) > 0;
    }

    public void SetUnlocked(int index, bool unlocked)
    {
        ValidateIndex(index);
        _preferences.SetInt(KeyFor(index), unlocked ? 1 : 0);
        _preferences.Save();
    }

    public bool TryUnlockAllTemporarily(out IDisposable unlockSession)
    {
        if (!TryGetCharacters(out IReadOnlyList<CharacterInfo> characters))
        {
            unlockSession = null;
            return false;
        }

        unlockSession = new TemporaryCharacterUnlockSession(
            _preferences,
            characters.Select(character => character.Index).ToArray());
        return true;
    }

    private static string KeyFor(int index)
    {
        return "charUnlocked" + index;
    }

    private static void ValidateIndex(int index)
    {
        if (index < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}

internal sealed class UnityCharacterPreferenceStore : ICharacterPreferenceStore
{
    public int GetInt(string key, int defaultValue)
    {
        return PlayerPrefs.GetInt(key, defaultValue);
    }

    public void SetInt(string key, int value)
    {
        PlayerPrefs.SetInt(key, value);
    }

    public void Save()
    {
        PlayerPrefs.Save();
    }
}
