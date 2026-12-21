using UnityEngine;
using Apis.Utilities;

namespace Apis.Actors.Summons
{

    public class DroneController : ActorController
    {
        private float dashAngle;

        public enum InputDirection
        {
            Up,Right,Down,Left,
            RightUp,LeftUp,RightDown,LeftDown
        }

        private InputDirection inputDir;
        public InputDirection InputDir => inputDir;
    
        public override void Control()
        {
            base.Control();
        
        
            #region 입력 방향 설정

            if (IsHolding(Define.GameKey.RightMove) && IsHolding(Define.GameKey.Up))
            {
                inputDir = InputDirection.RightUp;
            }
            else if (IsHolding(Define.GameKey.RightMove) && IsHolding(Define.GameKey.Down))
            {
                inputDir = InputDirection.RightDown;
            }
            else if (IsHolding(Define.GameKey.LeftMove) && IsHolding(Define.GameKey.Up))
            {
                inputDir = InputDirection.LeftUp;
            }
            else if (IsHolding(Define.GameKey.LeftMove) && IsHolding(Define.GameKey.Down))
            {
                inputDir = InputDirection.LeftDown;
            }
            else if (IsHolding(Define.GameKey.RightMove))
            {
                inputDir = InputDirection.Right;
            }
            else if (IsHolding(Define.GameKey.LeftMove))
            {
                inputDir = InputDirection.Left;
            }
            else if (IsHolding(Define.GameKey.Up))
            {
                inputDir = InputDirection.Up;
            }
            else if (IsHolding(Define.GameKey.Down))
            {
                inputDir = InputDirection.Down;
            }

            #endregion
        }

    }
}
