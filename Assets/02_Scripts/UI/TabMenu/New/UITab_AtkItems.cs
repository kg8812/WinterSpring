using System.Collections.Generic;
using UnityEngine;
using Apis.Items.Inventories;

namespace Apis.UI.TabMenu
{
    public class UITab_AtkItems: UITab_Inventory
    {
        protected override InventoryGroup invenGroupManager => InvenManager.instance.AttackItem;

        protected override string itemSlotAddress => "MagicSlot";
    }
}