using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;

namespace Music_Manager_Search.Patches
{
    [HarmonyPatch]
    internal static class Window_MusicManager_DrawTitle_Patch
    {
        private static MethodBase TargetMethod()
        {
            Type windowType = AccessTools.TypeByName("MusicManager.Window_MusicManager");
            if (windowType == null)
            {
                return null;
            }

            return AccessTools.Method(windowType, "DrawTitle", new Type[] { typeof(Rect) });
        }

        private static void Postfix(Rect canvas)
        {
            MusicManagerSearchState.Draw(canvas);
        }
    }
}
