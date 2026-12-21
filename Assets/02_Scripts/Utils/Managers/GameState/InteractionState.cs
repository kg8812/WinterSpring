using UnityEngine;

namespace Apis.Utilities.Managers
{
    public class InteractionState: GameState
    {
        public override void OnEnterState()
        {
            
        }

        public override void OnExitState()
        {
            
        }
        public override void Controlling()
        {
            GameManager.UiController?.Control();
            GameManager.DefaultController?.Control();
        }

        // public void ToNonBattleState()
        // {
        //     if (GameManager.instance.CurGameStateType != GameStateType.InteractionState) return;
        //     GameManager.instance.Resume();
        //     GameManager.instance.ChangeGameState(GameStateType.NonBattleState);
        // }
    }
}