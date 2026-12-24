using System;
using System.Collections.Generic;
using System.Linq;

namespace Gunsaw.ModApi.Runtime;

internal sealed class TemporaryCharacterUnlockSession : IDisposable
{
    private readonly ICharacterPreferenceStore _preferences;
    private readonly KeyValuePair<string, int>[] _originalValues;
    private bool _disposed;

    internal TemporaryCharacterUnlockSession(ICharacterPreferenceStore preferences, IReadOnlyList<int> indices)
    {
        _preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
        if (indices == null)
        {
            throw new ArgumentNullException(nameof(indices));
        }

        _originalValues = indices
            .Select(index =>
            {
                if (index < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(indices), "Character indices cannot be negative.");
                }

                string key = "charUnlocked" + index;
                return new KeyValuePair<string, int>(key, _preferences.GetInt(key, 0));
            })
            .ToArray();

        foreach (KeyValuePair<string, int> originalValue in _originalValues)
        {
            _preferences.SetInt(originalValue.Key, 1);
        }

        _preferences.Save();
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        foreach (KeyValuePair<string, int> originalValue in _originalValues)
        {
            _preferences.SetInt(originalValue.Key, originalValue.Value);
        }

        _preferences.Save();
        _disposed = true;
    }
}
