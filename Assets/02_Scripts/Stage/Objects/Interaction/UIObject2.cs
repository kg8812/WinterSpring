using System;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{

    public class UIObject2 : MonoBehaviour,IOnInteract
    {
        [SerializeField] string uiCanvasName;

        public Func<bool> InteractCheckEvent { get; set; }

        public void OnInteract()
        {
            GameManager.UI.CreateUI(uiCanvasName, UIType.Scene);
        }
    }
}
