using System.Linq;
using UnityEngine;
using VoodooChild._Source.Craft.AbstractClasses;
using VoodooChild._Source.Craft.Dolls;

namespace VoodooChild._Source.Craft.CraftAffects.MaterialEffects
{
    [CreateAssetMenu(menuName = "VoodooChild/Craft/Category/Material/Inverse",  fileName = "Inverse")]
    public class InverseMaterialEffect : MaterialAffectScriptableObject
    {
        public override void Affect(CraftBuff ctx)
        {
        }

        public override void Implement(DollContext ctx)
        {
            for (int i = 0; i < ctx.VectorResult.SnapshotVector.Length; i++)
            {
                ctx.VectorResult.SetSnapshot(i,
                    ctx.VectorResult.SnapshotVector[i].Value * -1);
            }
        }
    }
}