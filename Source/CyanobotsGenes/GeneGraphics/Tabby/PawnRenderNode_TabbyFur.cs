using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace CyanobotsGenes
{
    public class PawnRenderNode_TabbyFur : PawnRenderNode
    {
        protected override Shader DefaultShader => ShaderDatabase.CutoutComplex;

        public PawnRenderNode_TabbyFur(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree) : base(pawn, props, tree)
        {
        }
        public override Graphic GraphicFor(Pawn pawn)
        {
            if (pawn.story?.furDef == null)
            {
                return null;
            }
           
            return GraphicDatabase.Get<Graphic_Multi>(pawn.story?.furDef.GetFurBodyGraphicPath(pawn), DefaultShader, Vector2.one, 
                TabbyUtility.ColorOneFor(pawn), TabbyUtility.ColorTwoFor(pawn,true));
        }

    }
}
