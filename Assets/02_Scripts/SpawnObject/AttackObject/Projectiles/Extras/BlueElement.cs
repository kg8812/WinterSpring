using Apis.Actors;
using Apis.Buffs.SubBuffs;
using Apis.Utilities;
using Apis.Utilities.Units;

namespace Apis.SpawnObjects.AttackObjects
{
    public class BlueElement : Projectile
    {
        protected override void AttackInvoke(EventParameters parameters)
        {
            if (parameters.target is Actor actor)
            {
                actor.AddSubBuff(actor, SubBuffType.Debuff_Chill);
            }
            base.AttackInvoke(parameters);
        }
    }
}