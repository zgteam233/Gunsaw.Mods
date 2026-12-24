using System;
using Gunsaw.ModApi;

namespace Gunsaw.CharacterUnlocker;

public sealed class CharacterUnlocker : IDisposable
{
    private readonly ICharacterService _characters;
    private readonly ISceneService _scenes;
    private readonly IModContext _context;
    private IDisposable _unlockSession;
    private bool _waitingForCharacters;

    public CharacterUnlocker(ICharacterService characters, ISceneService scenes, IModContext context)
    {
        _characters = characters ?? throw new ArgumentNullException(nameof(characters));
        _scenes = scenes ?? throw new ArgumentNullException(nameof(scenes));
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void UnlockAll()
    {
        if (_unlockSession != null)
            return;

        if (_characters.TryUnlockAllTemporarily(out _unlockSession))
        {
            _waitingForCharacters = false;
            _scenes.SceneLoaded -= OnSceneLoaded;
            _context.LogInfo("Temporarily unlocked all characters.");
            return;
        }

        if (!_waitingForCharacters)
        {
            _scenes.SceneLoaded += OnSceneLoaded;
            _waitingForCharacters = true;
            _context.LogInfo("Waiting for the character roster to become available.");
        }
    }

    public void RestoreAll()
    {
        _scenes.SceneLoaded -= OnSceneLoaded;
        _waitingForCharacters = false;
        if (_unlockSession != null)
        {
            _unlockSession.Dispose();
            _unlockSession = null;
            _context.LogInfo("Original character unlock states restored.");
        }
    }

    public void Dispose()
    {
        RestoreAll();
    }

    private void OnSceneLoaded(string sceneName)
    {
        UnlockAll();
    }
}