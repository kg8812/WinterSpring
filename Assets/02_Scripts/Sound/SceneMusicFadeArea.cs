using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Apis.Utilities.Managers;

namespace Apis.Sounds
{

    public class SceneMusicFadeArea : MonoBehaviour
    {
        public int number;
        public float fadeTime;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Sound.SwapSceneBGMWithIndex(number,fadeTime);
            }
        }
    }
}
