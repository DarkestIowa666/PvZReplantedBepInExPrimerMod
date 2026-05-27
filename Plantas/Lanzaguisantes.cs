using HarmonyLib;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Reloaded.Binders;
using Reloaded.Data;
using Reloaded.DataModels;
using Reloaded.Gameplay;
using Reloaded.Input;
using Reloaded.Services;
using Reloaded.TreeStateActivities;
using Source.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tekly.DataModels.Binders;
using Tekly.DataModels.Models;
namespace MiPrimerMod.Plantas
{
    internal class Lanzaguisantes
    {
        [HarmonyPatch(typeof(SeedChooserEntryModel), nameof(SeedChooserEntryModel.UpdateModelData))]
        internal static class SeedChooserEntryModelPatch
        {
            internal static void Prefix(SeedChooserEntryModel __instance)
            {
                //MiPrimerModPlugin.Logger.LogInfo($"=== UpdateModelData llamado para {__instance.m_defData?.m_plantName} ===");
                //MiPrimerModPlugin.Logger.LogInfo($"Stack trace: {Environment.StackTrace}");
                if (__instance.m_defData != null)
                {
                    if (__instance.m_defData.m_seedType == SeedType.Peashooter)
                    {
                        __instance.m_defData.m_seedCost = 100;
                        //__instance.m_defData.m_plantToolTip = "¡Un clásico! Dispara guisantes a los zombis.";
                        //__instance.m_defData.m_plantName = "Pupu";
                        
                    }
                    //MiPrimerModPlugin.Logger.LogInfo($"SeedChooserEntryModel: Coste modificado para {__instance.m_defData.m_plantName}: {__instance.m_defData.m_seedCost}");
                }
            }
        }

        [HarmonyPatch(typeof(FormattedLocalizationIdBinder), nameof(FormattedLocalizationIdBinder.Bind))]
        internal static class LocalizationPatch
        {
            internal static void Postfix(FormattedLocalizationIdBinder __instance, BinderContainer container)
            {
                MiPrimerModPlugin.Logger.LogInfo($"=== FormattedLocalizationIdBinder.FormatText llamado para {__instance.m_localizationId} ===");
                //Si la clave es "Peashooter", forzar el texto mostrado
                if (__instance.m_localizationId == "$PEASHOOTER")
                {
                    MiPrimerModPlugin.Logger.LogInfo($"=== FormattedLocalizationIdBinder.FormatText texto antes {__instance.m_text.text} ===");
                    __instance.m_text.text = "Pupu";
            
                    MiPrimerModPlugin.Logger.LogInfo($"=== FormattedLocalizationIdBinder.FormatText texto cambiado a {__instance.m_text.text} ===");
                }

                // Para el tooltip (descripción)
                if (__instance.m_localizationId == "$PEASHOOTER_TOOLTIP" && __instance.m_text != null)
                {
                    __instance.m_text.text = "Hace pupita a los zombies";
                }
            }
        }

        [HarmonyPatch(typeof(AlmanacEntryModel), nameof(AlmanacEntryModel.UpdateModelData))]
        internal static class AlmanacEntryModelPatch
        {
            internal static void Postfix(AlmanacEntryModel __instance)
            {
                MiPrimerModPlugin.Logger.LogInfo($"=== AlmanacEntryModel.UpdateModelData llamado para {__instance.m_entryData.m_entryName} ===");          
                MiPrimerModPlugin.Logger.LogInfo($"=== AlmanacEntryModel.UpdateModelData llamado para {__instance.m_entryData.m_zombieType} ===");
                MiPrimerModPlugin.Logger.LogInfo($"=== AlmanacEntryModel.UpdateModelData llamado para {__instance.m_entryData.m_entryDescription} ===");
                if (__instance.m_entryData.m_entryName == "$PEASHOOTER")
                {


                    __instance.m_entryData.m_entryName = "Pupu"; //Clave para la descripción, si la modificas, el texto del almanaque se vuelve el mismo que el nombre.
                    //__instance.m_entryData.m_entryDescription = ""; No asignable aquí, se machaca desde otra clase.
                    //__instance.m_entryData.m_entryPortrait = "Peashooter_Portrait"; Tendrías que cargar una imagen con un 
                                                                 //un objeto AssetReferenceSprite y usar tus propias imágenes desde un AssetBundle.
                    //__instance.m_entryData.m_entryPrefab = "Peashooter_Prefab"; //Tendría que ser el nombre de tu prefab personalizado,
                                                                 //que también cargarías desde un AssetBundle y usa como objeto AssetReferenceGameObject.
                    __instance.m_entryData.m_entryRecharge = "3"; //Tiempo de recarga en el almanaque, no afecta al juego
                    __instance.m_entryData.m_entryType = AlmanacEntryType.Plant; //si es planta o zombi, para que se muestre en la sección correcta del almanaque
                    __instance.m_entryData.m_seedType = SeedType.Peashooter; //Asociar la entrada del almanaque con el tipo de semilla, para que se muestre el icono correcto
                                                                             //__instance.m_entryData.m_zombieType = null; //No es un zombi, así que lo dejamos en None
                    __instance.m_entryData.m_entrySunCost = 100; //Coste en soles que se muestra en el almanaque, no afecta al juego
                    //__instance.m_entryData.m_entryThumbnail = "Peashooter_Thumbnail"; //Nombre de tu imagen personalizada para la miniatura en el almanaque
                                                               //usando el objeto AssetReferenceSprite
                    //__instance.m_entryData.m_entryThumbnailBackground = "Peashooter_ThumbnailBackground"; //Nombre de tu imagen personalizada para el fondo de la miniatura en el almanaque
                                                               //usando el objeto AssetReferenceSprite
                }
            }
        }

        [HarmonyPatch(typeof(AlmanacDescriptionBinder), nameof(AlmanacDescriptionBinder.BindString))]
        internal static class AlmanacDescriptionBindStringPatch
        {
            internal static void Postfix(AlmanacDescriptionBinder __instance, ref string value)
            {
                if(value == "Pupu")
                {
                    MiPrimerModPlugin.Logger.LogInfo($"BindString recibió: {value}");

                    __instance.m_text.text = "<color=#12590e> Pupu hace pupita a los zombies</color>\n\n" +
                        "<color=#268ed4>Daño: 20</color>\n";
                    MiPrimerModPlugin.Logger.LogInfo("Descripción cambiada");
                }
                

            }
        }


    }
}