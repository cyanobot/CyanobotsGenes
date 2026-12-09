using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using static System.Net.Mime.MediaTypeNames;

namespace CyanobotsGenes
{
    public class PawnRenderNode_TabbyHeadReplacement : PawnRenderNode_Head
    {
        protected override Shader DefaultShader => ShaderDatabase.CutoutComplex;
        public PawnRenderNode_TabbyHeadReplacement(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree) : base(pawn, props, tree)
        {
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            if (!pawn.health.hediffSet.HasHead)
            {
                return null;
            }
            if (pawn.Drawer.renderer.CurRotDrawMode == RotDrawMode.Dessicated)
            {
                return null;
            }

            string headGraphicPath = pawn.story?.headType.graphicPath;
            if (headGraphicPath.NullOrEmpty()) return null;

            return GraphicDatabase.Get<Graphic_Multi>(headGraphicPath, DefaultShader, Vector2.one,
                TabbyUtility.ColorOneFor(pawn), TabbyUtility.ColorTwoFor(pawn, true), null,
                maskPath: TexPathFor(pawn));
        }
    }
}
