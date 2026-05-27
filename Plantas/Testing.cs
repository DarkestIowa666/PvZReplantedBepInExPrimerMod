using HarmonyLib;
using Il2CppSystem.Diagnostics;
using Reloaded.Data;
using Reloaded.Gameplay;
using Reloaded.TreeStateActivities;
using System.Reflection;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace MiPrimerMod.Patches
{


    internal static class Testing
    {

        // Example Harmony Patch that changes any planted seed to a Marigold
        //[HarmonyPatch(typeof(Board), nameof(Board.AddPlant))]
        //internal static class PlantPlacedPatch
        //{
        //    internal static void Prefix(Board __instance, ref SeedType theSeedType)
        //    {
        //        MiPrimerModPlugin.Logger.LogInfo($"Changing planted seed from {theSeedType} to Marigold.");
        //        theSeedType = SeedType.Threepeater;
        //    }
        //}

        //[HarmonyPatch(typeof(Board), nameof(Board.AddSunMoney))]
        //internal static class SunCollectedPatch
        //{
        //    internal static void Prefix(Board __instance, ref int theAmount, ref int playerIndex)
        //    {
        //        var graveField = typeof(Board).GetField("mEnableGraveStones", BindingFlags.NonPublic | BindingFlags.Instance);
        //        if (graveField != null) graveField.SetValue(__instance, true);
        //        MiPrimerModPlugin.Logger.LogInfo($"Changing planted seed from {graveField} to Marigold.");
        //        __instance.AddAGraveStone(2, 2);
        //        Sprite graveSprite = new Sprite();
        //        if (graveSprite == null)
        //        {
        //            Debug.LogError("No se pudo cargar el sprite de la tumba");
        //            return;
        //        }
        //    }
        //}


        //[HarmonyPatch(typeof(Board), nameof(Board.GetCurrentPlantCost))]
        //internal static class CheaperPlants
        //{
        //    // IMPORTANTE: usar ref para poder modificar __resulte
        //    internal static void Prefix(SeedType theSeedType, ref int __result)
        //    {
        //        // Si el coste original era 50, ahora será 252
        //        __result = __result * 2;

        //        MiPrimerModPlugin.Logger.LogInfo($"Coste de {theSeedType}: {__result} soles");
        //    }
        //}

        //[HarmonyPatch(typeof(Board), nameof(Board.AddAGraveStone))]
        //internal static class Testi
        //{
        //    internal static void Postfix(Board __instance, int theGridX, int theGridY, ref GridItem __result)
        //    {
        //        MiPrimerModPlugin.Logger.LogInfo($"AddACrater Postfix ejecutado para ({theGridX}, {theGridY}). __result is null? {__result == null}");

        //       // __instance.AddSunMoney(8, 0);
        //    }
        //}

        //[HarmonyPatch(typeof(Board), "AddAGraveStone")]
        //internal static class KeepOriginal
        //{
        //    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        //    {
        //        MiPrimerModPlugin.Logger.LogInfo($"=== te miro y te traspilo");
        //        return instructions;
        //    }
        //}

        //[HarmonyPatch(typeof(Board), nameof(Board.AddAGraveStone))]
        //internal static class NineCraters
        //{
        //    private static bool isCreating = false;
        //    internal static int cratersCreated = 0;
        //    private const int MAX_CRATERS = 25;
        //    internal static void Prefix(Board __instance, int theGridX, int theGridY)
        //    {
        //        MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráter copia en ({theGridX}, {theGridY})");
        //        if (!isCreating)
        //        {
        //            MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráter original en ({theGridX}, {theGridY})");
        //            for (int i = -1; i <= 0; i++)
        //            {
        //                for (int j = -1; j <= 0; j++)
        //                {
        //                    if (!(i == j && i == 0) && (theGridX + i >= 0 && theGridX + i <= 8) && (theGridY + j >= 0 && theGridY + j <= 4))
        //                    {
        //                        if(__instance.GetGridItemAt(GridItemType.Gravestone,theGridX+i,theGridY+j) == null)
        //                        //if(__instance.CanAddGraveStoneAt(theGridX+i, theGridY+j) && (__instance.GetGridItemAt(GridItemType.Gravestone, theGridX + i, theGridY + j) == null))

        //                        //if (__instance.CanAddGraveStoneAt(theGridX + i, theGridY + j))
        //                        {
        //                            MiPrimerModPlugin.Logger.LogInfo($"funcion: ({__instance.GetGridItemAt(GridItemType.Gravestone, theGridX + i, theGridY + j) == null})");
        //                            isCreating = true;
        //                            __instance.AddAGraveStone(theGridX + i, theGridY + j);
        //                            cratersCreated++;
        //                            MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráteres ({cratersCreated})");
        //                        }



        //                    }

        //                }
        //            }

        //        }
        //        isCreating = false;
        //    }
        //}

        //[HarmonyPatch(typeof(Board), nameof(Board.AddSunMoney))]
        //[HarmonyPostfix]
        //internal static void OnAddSunMoney(Board __instance, ref int theAmount, int playerIndex)
        //{
        //    MiPrimerModPlugin.Logger.LogInfo($"[SOLES] AddSunMoney llamado! Cantidad original: {theAmount}");
        //    theAmount = theAmount / 2;
        //    MiPrimerModPlugin.Logger.LogInfo($"[SOLES] Cantidad modificada: {theAmount}");
        //}

    }
}


