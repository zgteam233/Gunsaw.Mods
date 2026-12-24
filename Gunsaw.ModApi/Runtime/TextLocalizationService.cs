using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gunsaw.ModApi.Runtime;

internal sealed class TextLocalizationService : ITextLocalizationService
{
    private readonly TranslatorRegistry _translators = new TranslatorRegistry();
    private readonly object _sync = new object();
    private readonly List<ProcessorEntry<TMP_Text>> _tmpProcessors = new List<ProcessorEntry<TMP_Text>>();
    private readonly List<ProcessorEntry<Text>> _legacyProcessors = new List<ProcessorEntry<Text>>();
    private bool _bypassTranslation;

    public string Translate(string value)
    {
        return _translators.Translate(value);
    }

    public IDisposable RegisterTranslator(string id, Func<string, string> translator)
    {
        return _translators.Register(id, translator);
    }

    public IDisposable RegisterTmpTextProcessor(string id, Action<TMP_Text> processor)
    {
        return RegisterProcessor(_tmpProcessors, id, processor);
    }

    public IDisposable RegisterLegacyTextProcessor(string id, Action<Text> processor)
    {
        return RegisterProcessor(_legacyProcessors, id, processor);
    }

    public void RefreshLoadedTexts()
    {
        foreach (TMP_Text text in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (text != null && text.gameObject.scene.IsValid())
            {
                string original = text.text;
                string translated = Translate(original);
                if (translated != original)
                {
                    SetTranslatedText(() => text.text = translated);
                }
                else
                {
                    Process(text);
                }
            }
        }

        foreach (Text text in Resources.FindObjectsOfTypeAll<Text>())
        {
            if (text != null && text.gameObject.scene.IsValid())
            {
                string original = text.text;
                string translated = Translate(original);
                if (translated != original)
                {
                    SetTranslatedText(() => text.text = translated);
                }
                else
                {
                    Process(text);
                }
            }
        }
    }

    internal string TranslateForSetter(string value)
    {
        return _bypassTranslation ? value : Translate(value);
    }

    internal void Process(TMP_Text text)
    {
        foreach (Action<TMP_Text> processor in Snapshot(_tmpProcessors))
        {
            processor(text);
        }
    }

    internal void Process(Text text)
    {
        foreach (Action<Text> processor in Snapshot(_legacyProcessors))
        {
            processor(text);
        }
    }

    private IDisposable RegisterProcessor<T>(List<ProcessorEntry<T>> processors, string id, Action<T> processor)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("A text processor ID is required.", nameof(id));
        }

        if (processor == null)
        {
            throw new ArgumentNullException(nameof(processor));
        }

        ProcessorEntry<T> entry = new ProcessorEntry<T>(id, processor);
        lock (_sync)
        {
            if (processors.Any(existing => existing.Id == id))
            {
                throw new InvalidOperationException("A text processor with ID '" + id + "' is already registered.");
            }

            processors.Add(entry);
        }

        return new ProcessorRegistration(() =>
        {
            lock (_sync)
            {
                processors.Remove(entry);
            }
        });
    }

    private Action<T>[] Snapshot<T>(List<ProcessorEntry<T>> processors)
    {
        lock (_sync)
        {
            return processors.Select(entry => entry.Processor).ToArray();
        }
    }

    private void SetTranslatedText(Action setText)
    {
        _bypassTranslation = true;
        try
        {
            setText();
        }
        finally
        {
            _bypassTranslation = false;
        }
    }

    private sealed class ProcessorEntry<T>
    {
        internal ProcessorEntry(string id, Action<T> processor)
        {
            Id = id;
            Processor = processor;
        }

        internal string Id { get; }
        internal Action<T> Processor { get; }
    }

    private sealed class ProcessorRegistration : IDisposable
    {
        private Action _dispose;

        internal ProcessorRegistration(Action dispose)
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
