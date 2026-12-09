using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using UnityEngine;
using RimWorld;

namespace CyanobotsGenes
{
    public class PawnRenderNode_TabbyTail : PawnRenderNode_OffsetByBodyType
    {
        protected override Shader DefaultShader => ShaderDatabase.CutoutComplex;

        public PawnRenderNode_TabbyTail(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree)
            : base(pawn, props, tree)
        {
        }

        public override Graphic GraphicFor(Pawn pawn)
        {

            string text = TexPathFor(pawn);
            LogUtil.DebugLog($"Tabby tail GraphicFor - pawn {pawn}, texPath: {text}");
            if (text.NullOrEmpty())
            {
                return null;
            }

            return GraphicDatabase.Get<Graphic_Multi>(text, DefaultShader, Vector2.one,
                TabbyUtility.ColorOneFor(pawn), TabbyUtility.ColorTwoFor(pawn, true));
        }
    }
}
