using BepInEx;
using Gunsaw.ModApi;
namespace Gunsaw.CharacterUnlocker;

[BepInPlugin(
    "com.github.zgteam233.gunsaw.characterunlocker",
    "Gunsaw Character Unlocker",
    "1.0.0"
)]
[BepInDependency(GunsawApi.PluginGuid, GunsawApi.ApiVersion)]
public class CharacterUnlockerPlugin : BaseUnityPlugin
{
    private CharacterUnlocker _unlocker;

    private void Awake()
    {
        IGunsawApi api = GunsawApi.Current;
        _unlocker = new CharacterUnlocker(
            api.Characters,
            api.Scenes,
            api.CreateContext("Gunsaw Character Unlocker"));

        _unlocker.UnlockAll();
    }

    private void OnApplicationQuit()
    {
        _unlocker?.RestoreAll();
    }

    private void OnDestroy()
    {
        _unlocker?.RestoreAll();
    }
}