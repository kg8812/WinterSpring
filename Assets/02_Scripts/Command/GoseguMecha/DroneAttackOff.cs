using UnityEngine;
using Apis.Skills.Players;

namespace Apis.Commands
{
    [CreateAssetMenu(fileName = "AttackOff", menuName = "ActorCommand/Drone/AttackOff", order = 1)]
    public class DroneAttackOff : DroneCommand
    {
        protected override void Invoke(SeguMecha drone)
        {
            drone.FireEnd();
        }

        protected override bool InvokeCondition(SeguMecha drone)
        {
            return true;
        }
    }
}