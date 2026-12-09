using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;

namespace CyanobotsGenes
{

    public class PawnRenderNodeProperties_OffsetByBodyType : PawnRenderNodeProperties
    {
        public List<BodyTypeOffset> bodyTypeOffsetsEast = new List<BodyTypeOffset>();
        public List<BodyTypeOffset> bodyTypeOffsetsWest = new List<BodyTypeOffset>();
        public List<BodyTypeOffset> bodyTypeOffsetsNorth = new List<BodyTypeOffset>();
        public List<BodyTypeOffset> bodyTypeOffsetsSouth = new List<BodyTypeOffset>();

        public PawnRenderNodeProperties_OffsetByBodyType()
        {
            if (nodeClass == null
                || nodeClass == typeof(PawnRenderNode)) nodeClass = typeof(PawnRenderNode_OffsetByBodyType);
            subworkerClasses = new List<Type>() { typeof(PawnRenderSubWorker_OffsetByBodyType) };
        }
    }
}
