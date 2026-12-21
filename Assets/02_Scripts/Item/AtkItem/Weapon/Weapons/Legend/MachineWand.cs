namespace Apis.Items.AttackItems.Weapons
{
    public class MachineWand : Wand
    {
        private IWeaponAttack iattack;
        public override AttackCategory Category => AttackCategory.Staff;
    }
}