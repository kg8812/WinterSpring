using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Items.Inventories;

namespace Apis.UI.TabMenu
{
    public class UITab_Accessory : UITab_Inventory
    {
        protected override InventoryGroup invenGroupManager => InvenManager.instance.Acc;
    }
}