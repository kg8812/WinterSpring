using UnityEngine;
using Apis.Skills.Players;
using Apis.Utilities.Units;

namespace Apis.Commands
{
    [CreateAssetMenu(fileName = "Jump", menuName = "ActorCommand/Drone/Jump", order = 1)]
    public class DroneJump : DroneCommand
    {
        protected override void Invoke(SeguMecha drone)
        {
            drone.ChangeState(SeguMecha.States.Jump);
        }

        protected override bool InvokeCondition(SeguMecha drone)
        {
            return drone.ActorMovement.IsStick;
        }
    }
}