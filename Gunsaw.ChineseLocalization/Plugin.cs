using BepInEx;
using System;
using System.Collections;
using Gunsaw.ModApi;
using UnityEngine;

[BepInPlugin(
    "com.github.zgteam233.gunsaw.chineselocalization",
    "Gunsaw Chinese Localization",
    "1.0.0"
)]
[BepInDependency(GunsawApi.PluginGuid, GunsawApi.ApiVersion)]
public class Plugin : BaseUnityPlugin
{
    private IDisposable translator;
    private IDisposable tmpTextProcessor;
    private IDisposable legacyTextProcessor;
    private ISceneService scenes;
    private ITextLocalizationService localization;

    private void Awake()
    {
        IGunsawApi api = GunsawApi.Current;
        IModContext context = api.CreateContext("Gunsaw Chinese Localization");
        scenes = api.Scenes;
        localization = api.Localization;

        TextLocalization.Initialize(context);
        translator = localization.RegisterTranslator(
            "com.github.zgteam233.gunsaw.chineselocalization",
            TextLocalization.Translate);
        tmpTextProcessor = localization.RegisterTmpTextProcessor(
            "com.github.zgteam233.gunsaw.chineselocalization",
            TextLocalization.ProcessTmpText);
        legacyTextProcessor = localization.RegisterLegacyTextProcessor(
            "com.github.zgteam233.gunsaw.chineselocalization",
            TextLocalization.ProcessLegacyText);

        scenes.SceneLoaded += OnSceneLoaded;
        localization.RefreshLoadedTexts();
        context.LogInfo("Gunsaw Chinese Localization loaded.");
    }

    private void OnDestroy()
    {
        if (scenes != null)
            scenes.SceneLoaded -= OnSceneLoaded;

        translator?.Dispose();
        tmpTextProcessor?.Dispose();
        legacyTextProcessor?.Dispose();
    }

    private void OnSceneLoaded(string sceneName)
    {
        TextLocalization.RefreshFontAssets();
        StartCoroutine(LocalizeAfterLoad());
    }

    private IEnumerator LocalizeAfterLoad()
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        localization.RefreshLoadedTexts();
    }
}