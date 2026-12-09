using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace CyanobotsGenes
{
    public class Gene_TabbyPlaceholder : Gene
    {
        public override bool Active {
            get
            {
                LogUtil.DebugLog("Gene_TabbyPlaceholder.Active");
                return base.Active;
            }
        }

        public override void PostAdd()
        {
            ReplaceSelf();
        }

        public void ReplaceSelf()
        {
            LogUtil.DebugLog("Gene_TabbyPlaceholder.ReplaceSelf");

            bool isXenogene = pawn.genes.Xenogenes.Contains(this);
            pawn.genes.AddGene(CG_DefOf.CYB_TigerTabby, isXenogene);

            pawn.genes.RemoveGene(this);
        }
    }
}
