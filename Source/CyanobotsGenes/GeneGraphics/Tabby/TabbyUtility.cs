using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace CyanobotsGenes
{

    public static class TabbyUtility
    {
        public static TabbyType TabbyTypeFor(Pawn pawn)
        {
            if (pawn.genes == null) return TabbyType.None;

            if (pawn.genes.HasActiveGene(CG_DefOf.CYB_ColorTabby))
            {
                return TabbyType.Color;
            }
            if (pawn.genes.HasActiveGene(CG_DefOf.CYB_TigerTabby))
            {
                return TabbyType.Tiger;
            }
            return TabbyType.None;
        }

        public static Color ColorOneFor(Pawn pawn)
        {
            return pawn.story.HairColor;
        }

        public static Color ColorTwoFor(Pawn pawn, bool adjustForMultiply)
        {
            TabbyType tabbyType = TabbyTypeFor(pawn);
            if (tabbyType == TabbyType.Tiger) return Color.black;

            Color colorOne = ColorOneFor(pawn);
            if (tabbyType == TabbyType.None) 
            {
                if (adjustForMultiply) return Color.white;
                else return colorOne; 
            }

            Color colorTwo;
            if (tabbyType == TabbyType.Color)
            {
                colorTwo = ColorTwo_Color(colorOne);
            }

            //fall-through
            else
            {
                if (adjustForMultiply) return Color.white;
                else return colorOne;
            }

            if (adjustForMultiply)
            {
                //adjustForMultiply indicates that
                //colorTwo will be multiplied with colorOne (to avoid masking boundary issues)
                //so divide through now to account for that
                if (colorOne.r != 0f)
                {
                    colorTwo.r /= colorOne.r;
                }
                if (colorOne.g != 0f)
                {
                    colorTwo.g /= colorOne.g;
                }
                if (colorOne.b != 0f)
                {
                    colorTwo.b /= colorOne.b;
                }
            }

            return colorTwo;
        }

        public static Color ColorTwo_Color(Color colorOne)
        {
            Color.RGBToHSV(colorOne, out float h, out float s, out float v);

            //if colorOne is sufficiently dark, stripe color just needs to be black
            if (v <= 0.15f) return Color.black;

            v -= 0.525f * v;
            v = Mathf.Clamp01(v);

            //only increase saturation if it's not too low  (grey goes to darker grey, not a brighter color)
            if (s > 0.15f)
            {
                s += 0.3f;
                s = Mathf.Clamp01(s);
            }

            return Color.HSVToRGB(h, s, v);
        }
    }
}
