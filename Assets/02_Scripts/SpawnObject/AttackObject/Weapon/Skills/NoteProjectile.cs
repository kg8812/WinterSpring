using Apis.Actors;
using Apis.Buffs.SubBuffs;
using Apis.Utilities;
using Apis.Utilities.Units;
namespace Apis.SpawnObjects.AttackObjects
{
    public class NoteProjectile : Boomerang
    {
        protected override void FirstAttackInvoke(EventParameters parameters)
        {
            base.FirstAttackInvoke(parameters);

            if (parameters?.target is Actor actor)
            {
                actor.AddSubBuff(_eventUser,SubBuffType.Debuff_Burn);
            }
        }

        protected override void ReturnAttackInvoke(EventParameters parameters)
        {
            base.ReturnAttackInvoke(parameters);
            if (parameters?.target is Actor actor)
            {
                actor.AddSubBuff(_eventUser,SubBuffType.Debuff_Burn);
            }
        }
    }
}