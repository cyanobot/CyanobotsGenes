using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace CyanobotsGenes
{
    public class PawnRenderNode_TabbyAttachmentHead : PawnRenderNode
    {        
        protected override Shader DefaultShader => ShaderDatabase.CutoutComplex;

        public PawnRenderNode_TabbyAttachmentHead(Pawn pawn, PawnRenderNodeProperties props, PawnRenderTree tree) : base(pawn, props, tree)
        {
        }

        //from PawnRenderNode_AttachmentHead
        public override GraphicMeshSet MeshSetFor(Pawn pawn)
        {
            return HumanlikeMeshPoolUtility.GetHumanlikeHairSetForPawn(pawn);
        }

        public override Graphic GraphicFor(Pawn pawn)
        {
            string text = TexPathFor(pawn);
            if (text.NullOrEmpty())
            {
                return null;
            }

            return GraphicDatabase.Get<Graphic_Multi>(text, DefaultShader, Vector2.one,
                TabbyUtility.ColorOneFor(pawn), TabbyUtility.ColorTwoFor(pawn, true));
        }
    }
}
