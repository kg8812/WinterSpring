using System;
using UnityEngine;
using UnityEngine.Events;
using Apis.UI;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{

    public class UIObject1 : MonoBehaviour,IOnInteract
    {
        protected UI_Base ui;
        [SerializeField] string uiName;
        [SerializeField] UIType uiType;

        public bool isOnceUse = false;

        private bool isUsed;

        bool Check()
        {
            return !isOnceUse || (isOnceUse && !isUsed);
        }
        private void Start()
        {
            InteractCheckEvent += Check;
        }

        public Func<bool> InteractCheckEvent { get; set; }

        public virtual void OnInteract()
        {
            ui = GameManager.UI.CreateUI(uiName, uiType);
            isUsed = true;
        }
    }
}
