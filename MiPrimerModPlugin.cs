using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Reloaded.Gameplay;

namespace MiPrimerMod;

[BepInPlugin(Name, Name, Version)]
[BepInProcess("Replanted.exe")]
public class MiPrimerModPlugin : BasePlugin
{
    public const string Name = "MiPrimerMod";
    public const string Version = "1.0.0";
    public const string Id = "com.replantedplugin";

    public Harmony Harmony { get; } = new Harmony(Id);

    public static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;
        Logger.LogInfo($"\"{Name}\" Plugin has been loaded.");

        Harmony.PatchAll();
    }
}

//// Example Harmony Patch that changes any planted seed to a Marigold
//[HarmonyPatch(typeof(Board), nameof(Board.AddPlant))]
//internal static class PlantPlacedPatch
//{
//    internal static void Prefix(Board __instance, ref SeedType theSeedType)
//    {
//        MiPrimerModPlugin.Logger.LogInfo($"Changing planted seed from {theSeedType} to Marigold.");
//        theSeedType = SeedType.Threepeater;
//    }
//}