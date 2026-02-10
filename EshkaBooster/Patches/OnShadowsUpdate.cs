using EshkaBooster;
using HarmonyLib;
using System;
using UnityEngine;

namespace EshkaBooster.Patches
{
    [HarmonyPatch(typeof(SunSettings), "Update")]
    public class OnShadowsUpdate
    {
        public OnShadowsUpdate()
        {
        }

        private static bool Prefix(SunSettings __instance)
        {
            bool flag;
            if ((!Globals.NoShadows ? false : !MainMenuSystem.isOpen))
            {
                __instance.light.shadows = LightShadows.None;
                flag = false;
            }
            else
            {
                flag = true;
            }
            return flag;
        }
    }
}