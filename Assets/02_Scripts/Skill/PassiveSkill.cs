using UnityEngine;

namespace Apis.Skills
{
    public abstract class PassiveSkill : Skill
    {
        public override bool TryUse()
        {
            return CDActive.CheckActive();
        }

        public override bool Use()
        {
            if (!base.Use()) return false;
            
            Active();

            return true;
        }
    }
}