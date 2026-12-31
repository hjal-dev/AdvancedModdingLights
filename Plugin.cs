using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPT_AdvancedModdingLights.Utils;
using SPT_AdvancedModdingLights.Patches;

namespace SPT_AdvancedModdingLights
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BasePlugin
    {
        public const string PluginGuid = "moxopixel.advanced.modding.lights";
        public const string PluginName = "Advanced Modding Lights";
        public const string PluginVersion = "3.0.0";
        public const string PluginAuthors = "Hj, MoxoPixel";

        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            Settings.Init(Config);
            WeaponModdingPatch.Enable();
            LogSource.LogInfo($"{PluginName} {PluginVersion} by {PluginAuthors} loaded");
        }
    }
}
