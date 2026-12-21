using UnityEngine;
using Apis.Actors;
using Apis.Actors.Players;

namespace Apis.Commands
{
    public abstract class ActorCommand : ScriptableObject, IBufferCommand
    {
        public abstract void Invoke(Actor go);
        public abstract bool InvokeCondition(Actor actor);
    }
}