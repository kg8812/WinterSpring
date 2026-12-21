using UnityEngine;
using Apis.Actors.Players;
using Apis.Skills;

namespace Apis.Commands
{

    [CreateAssetMenu(fileName = "EndActiveSkill", menuName = "ActorCommand/Player/EndActiveSkill")]

    public class EndPlayerSkill : PlayerCommand
    {
        protected override void Invoke(Player go)
        {
            go?.ActiveSkill?.DeActive();
        }

        public override bool InvokeCondition(Player go)
        {
            return true;
        }
    }
}
