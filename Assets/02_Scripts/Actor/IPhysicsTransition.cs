using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Actors
{

    public interface IPhysicsTransition
    {
        public ActorPhysicsTransitionHandler PhysicsTransitionHandler { get;} 
    }
}
