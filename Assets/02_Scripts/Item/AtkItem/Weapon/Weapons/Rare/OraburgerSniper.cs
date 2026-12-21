namespace Apis.Items.AttackItems.Weapons
{
    public class OraburgerSniper : ProjectileWeapon
    {
        private IWeaponAttack iAttack;

        public override IWeaponAttack IAttack
        {
            get
            {
                iAttack ??= new ProjectileAttack(this);
                return iAttack;
            }
        }
    }
}