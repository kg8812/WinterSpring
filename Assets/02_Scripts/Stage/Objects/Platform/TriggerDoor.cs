using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Stages.Objects
{

    public class TriggerDoor : Door,TriggeredObj
    { 
        public void ChangeTrigger(int value)
        {
            MoveDoor(value == 1);
        }
    }
}
