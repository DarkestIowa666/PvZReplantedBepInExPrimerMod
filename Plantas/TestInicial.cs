//using HarmonyLib;
//using Il2CppSystem.Diagnostics;
//using Reloaded.Data;
//using Reloaded.Gameplay;
//using Reloaded.TreeStateActivities;
//using System.Reflection;
//using UnityEngine.AddressableAssets;
//using UnityEngine.ResourceManagement.AsyncOperations;
//namespace MiPrimerMod.Patches
//{


//    internal static class TestInicial
//    {

//        // Example Harmony Patch that changes any planted seed to a Marigold
//        //[HarmonyPatch(typeof(Board), nameof(Board.AddPlant))]
//        //internal static class PlantPlacedPatch
//        //{
//        //    internal static void Prefix(Board __instance, ref SeedType theSeedType)
//        //    {
//        //        MiPrimerModPlugin.Logger.LogInfo($"Changing planted seed from {theSeedType} to Marigold.");
//        //        theSeedType = SeedType.Threepeater;
//        //    }
//        //}

//        [HarmonyPatch(typeof(Board), nameof(Board.AddSunMoney))]
//        internal static class PlantPlacedPatch
//        {
//            internal static void Prefix(Board __instance, ref int theAmount, int playerIndex)
//            {
//                // Log para confirmar que se ejecuta
//                MiPrimerModPlugin.Logger.LogInfo($"[SOLES] AddSunMoney llamado! Cantidad original: {theAmount}");

//                // Reducir los soles ganados a la mitad (para hacer el juego más difícil)
//                theAmount = 25;
//                NineCraters.cratersCreated = 0;
//                //__instance.AddAGraveStone(2, 2);
//                Random rnd = new Random();

//                int numero = rnd.Next(5);
//                ZombieType tipoZombi = ZombieType.Imp;
//                __instance.AddZombieInRow(tipoZombi, numero, 0, true);
//                MiPrimerModPlugin.Logger.LogInfo($"[SOLES] Cantidad modificada: {theAmount}");
//            }
//        }

//        //[HarmonyPatch(typeof(Board), "AddAGraveStone")]
//        //internal static class KeepOriginal
//        //{
//        //    static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
//        //    {
//        //        MiPrimerModPlugin.Logger.LogInfo($"=== te miro y te traspilo");
//        //        return instructions;
//        //    }
//        //}

//        [HarmonyPatch(typeof(Board), nameof(Board.AddAGraveStone))]
//        internal static class NineCraters
//        {
//            private static bool isCreating = false;
//            internal static int cratersCreated = 0;
//            private const int MAX_CRATERS = 25;
//            internal static void Prefix(Board __instance, int theGridX, int theGridY)
//            {
//                MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráter copia en ({theGridX}, {theGridY})");
//                if (!isCreating)
//                {
//                    MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráter original en ({theGridX}, {theGridY})");
//                    for (int i = -1; i <= 0; i++)
//                    {
//                        for (int j = -1; j <= 0; j++)
//                        {
//                            if (!(i == j && i == 0) && (theGridX + i >= 0 && theGridX + i <= 8) && (theGridY + j >= 0 && theGridY + j <= 4))
//                            {
//                                if(__instance.GetGridItemAt(GridItemType.Gravestone,theGridX+i,theGridY+j) == null)
//                                //if(__instance.CanAddGraveStoneAt(theGridX+i, theGridY+j) && (__instance.GetGridItemAt(GridItemType.Gravestone, theGridX + i, theGridY + j) == null))
                               
//                                //if (__instance.CanAddGraveStoneAt(theGridX + i, theGridY + j))
//                                {
//                                    MiPrimerModPlugin.Logger.LogInfo($"funcion: ({__instance.GetGridItemAt(GridItemType.Gravestone, theGridX + i, theGridY + j) == null})");
//                                    isCreating = true;
//                                    __instance.AddAGraveStone(theGridX + i, theGridY + j);
//                                    cratersCreated++;
//                                    MiPrimerModPlugin.Logger.LogInfo($"[NineCraters] Prefix: Cráteres ({cratersCreated})");
//                                }
                                
                                

//                            }

//                        }
//                    }
                    
//                }
//                isCreating = false;
//            }
//        }
             
//        //[HarmonyPatch(typeof(Board), nameof(Board.AddSunMoney))]
//        //[HarmonyPostfix]
//        //internal static void OnAddSunMoney(Board __instance, ref int theAmount, int playerIndex)
//        //{
//        //    MiPrimerModPlugin.Logger.LogInfo($"[SOLES] AddSunMoney llamado! Cantidad original: {theAmount}");
//        //    theAmount = theAmount / 2;
//        //    MiPrimerModPlugin.Logger.LogInfo($"[SOLES] Cantidad modificada: {theAmount}");
//        //}

//    }
//}


