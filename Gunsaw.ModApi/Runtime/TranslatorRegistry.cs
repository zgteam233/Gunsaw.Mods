using System;
using System.Collections.Generic;

namespace Gunsaw.ModApi.Runtime;

internal sealed class TranslatorRegistry
{
    private readonly object _sync = new object();
    private readonly List<TranslatorEntry> _entries = new List<TranslatorEntry>();

    internal IDisposable Register(string id, Func<string, string> translator)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("A translator ID is required.", nameof(id));
        }

        if (translator == null)
        {
            throw new ArgumentNullException(nameof(translator));
        }

        TranslatorEntry entry = new TranslatorEntry(id, translator);
        lock (_sync)
        {
            if (_entries.Exists(existing => existing.Id == id))
            {
                throw new InvalidOperationException("A translator with ID '" + id + "' is already registered.");
            }

            _entries.Add(entry);
        }

        return new Registration(() =>
        {
            lock (_sync)
            {
                _entries.Remove(entry);
            }
        });
    }

    internal string Translate(string value)
    {
        if (value == null)
        {
            return null;
        }

        TranslatorEntry[] entries;
        lock (_sync)
        {
            entries = _entries.ToArray();
        }

        string translated = value;
        foreach (TranslatorEntry entry in entries)
        {
            translated = entry.Translator(translated);
            if (translated == null)
            {
                throw new InvalidOperationException("Translator '" + entry.Id + "' returned null.");
            }
        }

        return translated;
    }

    private sealed class TranslatorEntry
    {
        internal TranslatorEntry(string id, Func<string, string> translator)
        {
            Id = id;
            Translator = translator;
        }

        internal string Id { get; }
        internal Func<string, string> Translator { get; }
    }

    private sealed class Registration : IDisposable
    {
        private Action _dispose;

        internal Registration(Action dispose)
        {
            _dispose = dispose;
        }

        public void Dispose()
        {
            Action dispose = _dispose;
            _dispose = null;
            dispose?.Invoke();
        }
    }
}
