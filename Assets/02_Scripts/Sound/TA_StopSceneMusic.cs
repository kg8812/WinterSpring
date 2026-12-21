using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Stages.Components;
using Apis.Utilities.Managers;

namespace Apis.Sounds
{

    public class TA_StopSceneMusic : ITriggerActivate
    {
        public void Activate()
        {
            GameManager.Sound.StopSceneBGM();
        }
    }
}
