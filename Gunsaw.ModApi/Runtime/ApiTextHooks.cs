using TMPro;
using UnityEngine.UI;

namespace Gunsaw.ModApi.Runtime;

internal static class ApiTextHooks
{
    internal static TextLocalizationService Current { get; set; }

    public static void TranslateTmpText(TMP_Text __instance, ref string value)
    {
        value = Current.TranslateForSetter(value);
    }

    public static void ProcessTmpText(TMP_Text __instance)
    {
        Current.Process(__instance);
    }

    public static void TranslateLegacyText(Text __instance, ref string value)
    {
        value = Current.TranslateForSetter(value);
    }

    public static void ProcessLegacyText(Text __instance)
    {
        Current.Process(__instance);
    }
}
