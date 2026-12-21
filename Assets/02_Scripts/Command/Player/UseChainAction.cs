using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Actors.Players;

namespace Apis.Commands
{
    [CreateAssetMenu(fileName = "ChainAction",menuName = "ActorCommand/Player/ChainAction")]
    public class UseChainAction : PlayerCommand
    { 
        protected override void Invoke(Player go)
        {
            go.ActionController.DoChainAction();
        }

        public override bool InvokeCondition(Player go)
        {
            return go.ActionController.enteredChainObjects.Count > 0;
        }
    }
}