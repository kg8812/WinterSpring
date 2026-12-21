using Apis.Utilities;
namespace Apis.Buffs.SubBuffs
{
    public class StarEye : Debuff_base
    {
        public StarEye(Buff buff) : base(buff)
        {
        }

        public override SubBuffType Type => SubBuffType.StarEye;
    }
}