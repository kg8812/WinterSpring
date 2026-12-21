using Sirenix.OdinInspector;
using UnityEngine;

namespace Apis.Items.AttackItems.Weapons
{
    public class Wand : ProjectileWeapon
    {
        private MagicAtk magic;
        public override IWeaponAttack IAttack => magic ??= new(this);
        public override AttackCategory Category => AttackCategory.Staff;

    }
}