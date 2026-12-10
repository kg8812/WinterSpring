using UnityEngine;

namespace GameStateSpace
{
    public class NonBattleState: GameState
    {
        public override void OnEnterState()
        {
            
        }

        public override void OnExitState()
        {
            
        }
        public override void Controlling()
        {
            //Debug.Log("non battle state controlling");
            GameManager.PlayerController?.Control();
            GameManager.DefaultController?.Control();
        }
    }
}