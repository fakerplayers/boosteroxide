using BepInEx;
using BepInEx.Unity.IL2CPP;

using EshkaBooster.Utils;
using Facepunch.Models;
using HarmonyLib;
using System;



namespace EshkaBooster
{
    [BepInPlugin("org.refa124.eshka", "E-Class Booster", "0.1")]
    public class EshkaPlugin : BasePlugin
    {
        internal static Manifest manifest;

        internal static ServerBrowserList browserList;

        internal static string validAddress;

        public EshkaPlugin()
        {
        }

        private void InitializeHarmony()
        {
            (new Harmony("org.refa124.eshka")).PatchAll();
            
        }
        internal static bool IsOfficialServer(string address)
        {
            string[] array = address.Split(':');
            if (array.Length != 2)
            {
                return false;
            }
            foreach (Manifest.ServerDesc item in manifest.Servers.Official)
            {
                if (item.Address == array[0])
                {
                    return true;
                }
            }
            return false;
        }
        public override void Load()
        {
            
            try
            {
                this.InitializeHarmony();
            }
            catch (Exception exception)
            {
                Logger.Output(exception.ToString(), "Failed to InitializeHarmony()");
            }
            UnityEngine.Object.DontDestroyOnLoad(base.AddComponent<Manager>().gameObject);
        }
    }
}