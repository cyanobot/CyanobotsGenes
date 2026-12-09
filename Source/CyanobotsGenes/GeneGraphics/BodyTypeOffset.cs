using System.Xml;
using Verse;
using UnityEngine;
using RimWorld;

namespace CyanobotsGenes
{
    public class BodyTypeOffset
    {
        public BodyTypeDef bodyType;
        public Vector3 offset;

        public override string ToString()
        {
            return bodyType + ": (" + offset.x + "," + offset.y + "," + offset.z + ")";
        }

        public BodyTypeOffset Flip()
        {
            BodyTypeOffset newOffset = new BodyTypeOffset
            {
                bodyType = this.bodyType,
                offset = new Vector3(-1f * this.offset.x, this.offset.y, this.offset.z)
            };
            return newOffset;
        }
        public void LoadDataFromXmlCustom(XmlNode xmlRoot)
        {
            DirectXmlCrossRefLoader.RegisterObjectWantsCrossRef(this, "bodyType", xmlRoot.Name);
            offset = ParseHelper.FromString<Vector3>(xmlRoot.FirstChild.Value);
        }
    }
}
