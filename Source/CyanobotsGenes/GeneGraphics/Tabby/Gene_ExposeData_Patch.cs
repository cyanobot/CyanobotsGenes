using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;


using RimWorld;
using Verse;

namespace CyanobotsGenes
{
    [HarmonyPatch(typeof(Gene), nameof(Gene.ExposeData))]
    public static class Gene_ExposeData_Patch 
    {
        public static void Postfix(Gene __instance)
        {
            if (Scribe.mode == LoadSaveMode.PostLoadInit
                && __instance.def == CG_DefOf.CYB_Tabby)
            {
                bool isXenogene = __instance.pawn.genes.Xenogenes.Contains(__instance);
                __instance.pawn.genes.AddGene(CG_DefOf.CYB_TigerTabby, isXenogene);

                __instance.pawn.genes.RemoveGene(__instance);
            }
        }
    }
}
