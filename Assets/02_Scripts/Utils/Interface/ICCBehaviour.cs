using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Utilities
{

    public interface ICCBehaviour
    {
        public void StartStun();
        public void EndStun();
        public void StartFreeze();
        public void EndFreeze();
    }
}
