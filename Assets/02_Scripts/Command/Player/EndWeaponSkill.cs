using UnityEngine;
using Apis.Actors;
using Apis.Items.AttackItems;

namespace Apis.Commands
{
    [CreateAssetMenu(fileName = "EndWeaponSkill", menuName = "ActorCommand/Player/EndWeaponSkill")]
    public class EndWeaponSkill : ActorCommand
    {
        public int index;

        public override void Invoke(Actor go)
        {
            IAttackItem item = AttackItemManager.AtkInven.AtkItemInven[index] as IAttackItem;
            item?.EndAttack();
        }

        public override bool InvokeCondition(Actor actor)
        {
            return true;
        }
    }
}