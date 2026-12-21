using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Items;
using Apis.Items.Inventories;
using Apis.Utilities.Managers;

namespace Apis.Testing
{
    public class GuitarInvenTester: MonoBehaviour
    {
        public int id;
        public GuitarInvenType type;

        [Button]
        public void Set()
        {
            InvenManager.instance.GuitarInven.Add(GameManager.Item.RandAcc, type);
        }
    }
}