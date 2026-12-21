using UnityEngine;
using Apis.Actors;
using Apis.Utilities.Units;

namespace Apis.SpawnObjects.AttackObjects
{
    public class Wave : Projectile
    {
        [HideInInspector] public float stunDuration;

        protected override void AttackInvoke(EventParameters parameters)
        {
            base.AttackInvoke(parameters);
            
            if (parameters.target is Actor act)
            {
                act.StartStun(_eventUser,stunDuration);
            }
        }
    }
}