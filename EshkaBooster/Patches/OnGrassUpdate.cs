using EshkaBooster;
using HarmonyLib;
using System;

namespace EshkaBooster.Patches
{
    [HarmonyPatch(typeof(FoliageCell), "CalculateLOD")]
    public class OnGrassUpdate
    {
        public OnGrassUpdate()
        {
        }

        private static bool Prefix(ref float __result)
        {
            bool flag;
            if (!Globals.NoGrass)
            {
                flag = true;
            }
            else
            {
                __result = 1f;
                flag = false;
            }
            return flag;
        }
    }    
}