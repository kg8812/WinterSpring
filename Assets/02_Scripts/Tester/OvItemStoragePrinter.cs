using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Items.Inventories;

namespace Apis.Testing
{
    public class OvItemStoragePrinter: MonoBehaviour
    {
        [Button]
        public void ItemPrint()
        {
            InvenManager.instance.Storage.Print();
        }

        [Button]
        public void OvItemPrint()
        {
            InvenManager.instance.PresetManager.OverrideItems.OverrideItemStorage.Print();
        }
    }
}