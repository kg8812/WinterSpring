using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Stages.Components;
using Apis.Utilities.Managers;

namespace Apis.Sounds
{

    public class TA_SceneMusicFading : ITriggerActivate
    {
    
        readonly int number;
        readonly float fadeTime;

        public TA_SceneMusicFading(int number, float fadeTime)
        {
            this.number = number;
            this.fadeTime = fadeTime;
        }
        public void Activate()
        {
            GameManager.Sound.SwapSceneBGMWithIndex(number,fadeTime);
        }
    }
}
