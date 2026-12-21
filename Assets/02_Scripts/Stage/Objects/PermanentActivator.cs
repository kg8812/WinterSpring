using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace Apis.Stages.Objects
{

    public class PermanentActivator : SerializedMonoBehaviour
    {
        public UnityEvent ActivateEvent;

        public Func<bool> CheckCondition;

        private void Start()
        {
            if (CheckCondition == null || CheckCondition())
            {
                ActivateEvent?.Invoke();
            }
        }
    }
}
