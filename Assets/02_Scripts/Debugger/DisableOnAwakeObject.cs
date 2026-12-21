using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.Debugging
{

    public class DisableOnAwakeObject : MonoBehaviour
    {
        public void Awake()
        {
            gameObject.SetActive(false);
        }
    }
}
