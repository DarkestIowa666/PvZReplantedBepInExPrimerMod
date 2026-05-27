using HarmonyLib;
using Reloaded.Data;
using Reloaded.DataModels;
using Reloaded.Gameplay;
using System.Reflection;
using Tekly.DataModels.Models;

namespace MiPrimerMod.Plantas
{
    internal class Test2
    {
        //[HarmonyPatch(typeof(SeedBankEntryModel), nameof(SeedBankEntryModel.UpdateModelData))]
        //internal static class SeedBankEntryModelPatch
        //{
        //    internal static void Prefix(SeedBankEntryModel __instance)
        //    {
        //        if (__instance.m_defData != null)
        //        {
        //            __instance.m_defData.m_seedCost *= 2;
        //            MiPrimerModPlugin.Logger.LogInfo($"SeedBankEntryModel: Coste modificado para {__instance.m_defData.m_plantName}: {__instance.m_defData.m_seedCost}");
        //        }
        //    }
        //}

        //[HarmonyPatch(typeof(SeedPacket), "GetCost")]
        //internal static class SeedPacketCostPatch
        //{
        //    internal static void Postfix(SeedPacket __instance, ref int __result)
        //    {
        //        __result *= 1;
        //        MiPrimerModPlugin.Logger.LogInfo($"GetCost: Con");
        //    }
        //}



        
            
        //// Parche para modificar costes en la pantalla de selección
        //[HarmonyPatch(typeof(SeedChooserScreen), nameof(SeedChooserScreen.AddChosenSeedToBank))]
        //internal static class AddChosenSeedPatch
        //{
        //    internal static void Prefix(SeedChooserScreen __instance, ChosenSeed chosenSeed, int playerIndex)
        //    {
        //        if (chosenSeed == null) return;

        //        // Buscar la PlantDefinition correspondiente al SeedType
        //        // Necesitas una forma de obtener todas las PlantDefinition o tener un diccionario
        //        var plantDef = GetPlantDefinitionBySeedType(chosenSeed.mSeedType);
        //        if (plantDef != null)
        //        {
        //            plantDef.m_seedCost *= 3;
        //            MiPrimerModPlugin.Logger.LogInfo($"SeedChooserScreen: Coste modificado para {plantDef.m_plantName} ({chosenSeed.mSeedType})");
        //        }
        //    }

        //    private static PlantDefinition GetPlantDefinitionBySeedType(SeedType seedType)
        //    {
        //        // Buscar en todos los PlantDefinition cargados
        //        var allPlants = UnityEngine.Resources.FindObjectsOfTypeAll<PlantDefinition>();
        //        return allPlants.FirstOrDefault(p => p.m_seedType == seedType);
        //    }
        //}


    }
}