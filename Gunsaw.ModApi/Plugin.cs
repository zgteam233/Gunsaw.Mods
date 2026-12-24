using System;
using BepInEx;
using Gunsaw.ModApi.Runtime;
using HarmonyLib;
using TMPro;
using UnityEngine.UI;

namespace Gunsaw.ModApi;

[BepInPlugin(GunsawApi.PluginGuid, "Gunsaw Mod API", GunsawApi.ApiVersion)]
public sealed class Plugin : BaseUnityPlugin
{
    private GunsawApiService _api;
    private Harmony _harmony;

    private void Awake()
    {
        _api = new GunsawApiService(Logger);
        _harmony = new Harmony(GunsawApi.PluginGuid);
        ApiTextHooks.Current = (TextLocalizationService)_api.Localization;

        PatchTextSetter(typeof(TMP_Text), nameof(ApiTextHooks.TranslateTmpText), nameof(ApiTextHooks.ProcessTmpText));
        PatchTextSetter(typeof(Text), nameof(ApiTextHooks.TranslateLegacyText), nameof(ApiTextHooks.ProcessLegacyText));

        ((SceneService)_api.Scenes).Attach();
        GunsawApi.Register(_api);
        Logger.LogInfo("Gunsaw Mod API loaded.");
    }

    private void OnDestroy()
    {
        if (_api != null)
        {
            ((SceneService)_api.Scenes).Detach();
            GunsawApi.Unregister(_api);
        }

        ApiTextHooks.Current = null;
        if (_harmony != null)
        {
            _harmony.UnpatchSelf();
        }
    }

    private void PatchTextSetter(Type textType, string prefixName, string postfixName)
    {
        var setter = AccessTools.PropertySetter(textType, "text");
        if (setter == null)
        {
            throw new MissingMethodException(textType.FullName, "set_text");
        }

        _harmony.Patch(
            setter,
            prefix: new HarmonyMethod(typeof(ApiTextHooks), prefixName),
            postfix: new HarmonyMethod(typeof(ApiTextHooks), postfixName));
    }
}
