using UnityEngine;

namespace Apis.Actors.Monsters
{
    public abstract class MonsterMovementStrategy: ScriptableObject
    {
        public abstract void Movement(Monster monster);
    }
}