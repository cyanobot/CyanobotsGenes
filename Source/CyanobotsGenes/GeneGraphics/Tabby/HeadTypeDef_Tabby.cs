using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace CyanobotsGenes
{
    public class HeadTypeDef_Tabby : HeadTypeDef
    {
        public string maskPath;

        [Unsaved(false)]
        private List<KeyValuePair<Color, Graphic_Multi>> graphics = new List<KeyValuePair<Color, Graphic_Multi>>();

        public new Graphic_Multi GetGraphic(Pawn pawn, Color color)
        {
            Shader shader = ShaderDatabase.CutoutComplex;
            for (int i = 0; i < graphics.Count; i++)
            {
                if (color.IndistinguishableFrom(graphics[i].Key) && graphics[i].Value.Shader == shader)
                {
                    return graphics[i].Value;
                }
            }
            Graphic_Multi graphic_Multi = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(graphicPath, shader, Vector2.one, 
                TabbyUtility.ColorOneFor(pawn), TabbyUtility.ColorTwoFor(pawn,true), null, maskPath: maskPath);

            graphics.Add(new KeyValuePair<Color, Graphic_Multi>(color, graphic_Multi));
            return graphic_Multi;
        }
    }
}
