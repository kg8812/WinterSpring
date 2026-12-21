using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Utilities;


namespace Apis.Actors.Players.States {
    public interface IAutoEscape
    {
        public bool EscapeCondition();
        public EPlayerState NextState { get; set; }
    }
}
