using System.IO;
using HarmonyLib;
using Il2CppSystem.IO;
using Rust.Platform.Steam;
using Rust.Workshop;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

namespace EshkaBooster.Patches
{
    public class Skins
    {
        [HarmonyPatch(typeof(LoadingScreen), "UpdateFromServer")]
        internal static class UpdateFromServerPatch
        {
            [HarmonyPrefix]
            internal static void Prefix()
            {
                SetupWorkshop();
            }

            private static void SetupWorkshop()
            {
                Rust.Workshop.WorkshopSkin.DownloadTimeout = 1f;
                string dataPath = Application.dataPath;
                dataPath = dataPath.Remove(Application.dataPath.Length - 16);
                dataPath += "\\workshop";
                if (!System.IO.Directory.Exists(dataPath))
                {
                    System.IO.Directory.CreateDirectory(dataPath);
                }
                string[] directories = System.IO.Directory.GetDirectories(dataPath);
                foreach (string path in directories)
                {
                    try
                    {
                        Rust.Workshop.WorkshopSkin.LoadFromWorkshop(ulong.Parse(new Il2CppSystem.IO.DirectoryInfo(path).Name));
                    }
                    catch
                    {
                    }
                }
            }
        }

        [HarmonyPatch(typeof(ItemBlueprint), "get_NeedsSteamDLC")]
        internal static class SteamDlcPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                __result = false;
                return false;
            }
        }

        [HarmonyPatch(typeof(SteamDLCItem), "IsInstalled")]
        internal static class InstalledPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(ref bool __result)
            {
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(ISteamUGC), "GetItemInstallInfo")]
        internal static class WorkshopGetItemPatch
        {
            [HarmonyPostfix]
            public static void Postfix(PublishedFileId nPublishedFileID, ref ulong punSizeOnDisk, ref string pchFolder, ref uint punTimeStamp, ref bool __result)
            {
                Patch(nPublishedFileID, ref punSizeOnDisk, ref pchFolder, ref punTimeStamp, ref __result);
            }

            private static void Patch(PublishedFileId nPublishedFileID, ref ulong punSizeOnDisk, ref string pchFolder, ref uint punTimeStamp, ref bool __result)
            {
                pchFolder = string.Empty;
                string dataPath = Application.dataPath;
                dataPath = dataPath.Remove(Application.dataPath.Length - 16);
                dataPath = dataPath + "\\workshop\\" + nPublishedFileID.Value;
                if (System.IO.Directory.Exists(dataPath))
                {
                    pchFolder = dataPath;
                    __result = true;
                }
            }
        }

        [HarmonyPatch(typeof(ISteamUGC), "DownloadItem")]
        internal static class WorkshopDownloadItemPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(PublishedFileId nPublishedFileID, bool bHighPriority, ref bool __result)
            {
                if (System.IO.Directory.Exists(Application.dataPath.Remove(Application.dataPath.Length - 16) + "\\workshop\\" + nPublishedFileID.Value))
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(SteamWorkshopContent), "Download")]
        internal static class WorkshopDownloadExItemPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(SteamWorkshopContent __instance, ref bool __result)
            {
                string path = Application.dataPath.Remove(Application.dataPath.Length - 16) + "\\workshop\\" + __instance.WorkshopId;
                if (System.IO.Directory.Exists(path))
                {
                    __result = true;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(ISteamUGC), "GetItemState")]
        internal static class ItemStatePatch
        {
            [HarmonyPrefix]
            public static bool Prefix(PublishedFileId nPublishedFileID, ref uint __result)
            {
                if (System.IO.Directory.Exists(Application.dataPath.Remove(Application.dataPath.Length - 16) + "\\workshop\\" + nPublishedFileID.Value))
                {
                    __result = 4u;
                    return false;
                }
                return true;
            }
        }

        [HarmonyPatch(typeof(Skin), "LoadIcon")]
        internal static class WorkshopLoadIconPatch
        {
            [HarmonyPrefix]
            public static void Prefix(Skin __instance, ulong workshopId, ref string directory, AssetBundle bundle = null)
            {
                string dataPath = Application.dataPath;
                dataPath = dataPath.Remove(Application.dataPath.Length - 16);
                dataPath = dataPath + "\\workshop\\" + workshopId;
                directory = dataPath;
            }
        }

        [HarmonyPatch(typeof(Skin), "LoadAssets")]
        internal static class WorkshopLoadAssetsnPatch
        {
            [HarmonyPrefix]
            public static void Prefix(Skin __instance, ulong workshopId, ref string directory, AssetBundle bundle = null)
            {
                string dataPath = Application.dataPath;
                dataPath = dataPath.Remove(Application.dataPath.Length - 16);
                dataPath = dataPath + "\\workshop\\" + workshopId;
                directory = dataPath;
            }
        }
    }
}
