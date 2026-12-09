using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace CyanobotsGenes
{
    [HarmonyPatch(typeof(HeadTypeDef),nameof(HeadTypeDef.GetGraphic))]
    public static class HeadTypeDef_GetGraphic_Patch
    {
        public static bool Prefix(Pawn pawn, Color color, HeadTypeDef __instance, ref Graphic_Multi __result)
        {
            if (__instance is HeadTypeDef_Tabby tabbyDef)
            {
                __result = tabbyDef.GetGraphic(pawn, color);

                return false;
            }
            else return true;
        }
    }
}
