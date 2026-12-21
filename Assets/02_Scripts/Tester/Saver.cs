using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Testing
{
    public class Saver: MonoBehaviour
    {
        [Button(50)]
        public void SaveSlot()
        {
            GameManager.instance.SaveSlot();
        }
    }
}