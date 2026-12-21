using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Stages.Components
{

    public class FootPrintTrigger : MonoBehaviour
    {
        public enum GroundType
        {
            Water,Grass,Snow,Rock
        }

        public GroundType groundType;
        public int priority;
    }
}
