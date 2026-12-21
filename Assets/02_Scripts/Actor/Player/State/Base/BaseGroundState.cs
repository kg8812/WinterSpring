using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Actors.Players.States{
    public class BaseGroundState : BaseState
    {
        public override void OnEnter(Player t)
        {
            base.OnEnter(t);
            // _player.GravityOff();
        }
        public override void Update()
        {
        }
    }
}
