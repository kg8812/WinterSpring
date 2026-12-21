using UnityEngine;
using Apis.Skills;

namespace Apis.Items.AttackItems.Weapons

{
    public class DoorLockKey : Weapon
    {
        public override AttackCategory Category => AttackCategory.Orb;

        public override void UseAttack()
        {
            Skill.Use();
        }
    }
}