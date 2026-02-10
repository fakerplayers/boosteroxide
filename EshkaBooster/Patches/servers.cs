using System;
using HarmonyLib;

namespace EshkaBooster.Patches
{
    [HarmonyPatch(typeof(ServerBrowserList), "ServerResponded")]
    public class ServerBrowserList_ServerResponded_Patch
    {
        private static bool Prefix(ServerInfo server)
        {
            return server.Name.Contains("MONSTER RUST");
        }
    }
}