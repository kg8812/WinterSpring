using UnityEngine;

namespace Apis.Actors.Players
{

    public class AnimStepBehaviour : StateMachineBehaviour
    {
        Player _player;

        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            _player = animator.transform.parent.GetComponent<Player>();
        }

    }
}
