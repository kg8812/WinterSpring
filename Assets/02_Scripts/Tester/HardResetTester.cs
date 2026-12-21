using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Items.Inventories;

namespace Apis.Testing
{
    public class HardResetTester: MonoBehaviour
    {
        [Button]
        public void HardReset()
        {
            InvenManager.instance.HardReset();
        }
    }
}