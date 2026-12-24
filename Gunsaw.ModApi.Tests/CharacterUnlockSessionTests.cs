using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Gunsaw.ModApi.Runtime;
using Xunit;

namespace Gunsaw.ModApi.Tests;

[ExcludeFromCodeCoverage]
public sealed class CharacterUnlockSessionTests
{
    [Fact]
    public void SessionUnlocksThenRestoresOriginalValues()
    {
        FakePreferenceStore preferences = new FakePreferenceStore();
        preferences.Values["charUnlocked0"] = 0;
        preferences.Values["charUnlocked1"] = 7;

        TemporaryCharacterUnlockSession session =
            new TemporaryCharacterUnlockSession(preferences, new[] { 0, 1 });

        Assert.Equal(1, preferences.Values["charUnlocked0"]);
        Assert.Equal(1, preferences.Values["charUnlocked1"]);
        Assert.Equal(1, preferences.SaveCount);

        session.Dispose();

        Assert.Equal(0, preferences.Values["charUnlocked0"]);
        Assert.Equal(7, preferences.Values["charUnlocked1"]);
        Assert.Equal(2, preferences.SaveCount);

        session.Dispose();
        Assert.Equal(2, preferences.SaveCount);
    }

    [Fact]
    public void SessionDoesNotMutatePreferencesForNegativeIndex()
    {
        FakePreferenceStore preferences = new FakePreferenceStore();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => new TemporaryCharacterUnlockSession(preferences, new[] { 0, -1 }));

        Assert.Empty(preferences.Values);
        Assert.Equal(0, preferences.SaveCount);
    }

    [Fact]
    public void SessionRejectsNullArguments()
    {
        FakePreferenceStore preferences = new FakePreferenceStore();

        Assert.Throws<ArgumentNullException>(
            () => new TemporaryCharacterUnlockSession(null, Array.Empty<int>()));
        Assert.Throws<ArgumentNullException>(
            () => new TemporaryCharacterUnlockSession(preferences, null));
    }

    private sealed class FakePreferenceStore : ICharacterPreferenceStore
    {
        public Dictionary<string, int> Values { get; } = new Dictionary<string, int>();
        public int SaveCount { get; private set; }

        public int GetInt(string key, int defaultValue)
        {
            return Values.TryGetValue(key, out int value) ? value : defaultValue;
        }

        public void SetInt(string key, int value)
        {
            Values[key] = value;
        }

        public void Save()
        {
            SaveCount++;
        }
    }
}
