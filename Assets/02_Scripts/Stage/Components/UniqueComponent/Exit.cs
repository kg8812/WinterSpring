using System;
using UnityEngine;
using Apis.Stages.Objects;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Stages.Components
{
    public class Exit : MonoBehaviour, IOnInteract
    {
        private void Awake()
        {
        }

        public Func<bool> InteractCheckEvent { get; set; }

        public void OnInteract()
        {
            GameManager.Scene.SceneLoad(Define.SceneNames.MainWorldSceneName);
        }
    }
}