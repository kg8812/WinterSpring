using Apis.Actors;
using Apis.Buffs.SubBuffs;
using Apis.Utilities;
using Apis.Utilities.Units;

namespace Apis.SpawnObjects.AttackObjects
{
    public class PinkElement : Projectile
    {
        protected override void AttackInvoke(EventParameters parameters)
        {
            base.AttackInvoke(parameters);
            if (parameters.target is Actor t)
            {
                t.AddSubBuff(_eventUser, SubBuffType.Debuff_Burn);
            }
        }
    }
}