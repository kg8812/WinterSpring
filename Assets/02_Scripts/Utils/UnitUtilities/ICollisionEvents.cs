using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Utilities.Units
{

    public interface ICollisionEvents
    {
        public void OnCollide(GameObject other);
        public void OnCollideExit(GameObject other);
    }
}
