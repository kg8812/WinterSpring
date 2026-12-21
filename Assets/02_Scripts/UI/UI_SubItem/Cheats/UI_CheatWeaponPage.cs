using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Apis.Items;
using Apis.Items.Inventories;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.SubItems
{

    public class UI_CheatWeaponPage : UI_CheatItemPage
    {
        protected override List<Entry> GetEntries()
        {
            return GameManager.Item.WeaponList.Where(x => x.InvenSlotIndex > 0).OrderBy(x => x.Index)
                .Select(x => new Entry(x.ItemId, StrUtil.GetEquipmentName(x.ItemId))).ToList();
        }

        protected override void AddItem(int itemId)
        {
            if (InvenManager.instance.AttackItem.IsFull(InvenType.Storage))
            {
                var pickUp = GameManager.Item.WeaponPickUp.CreateNew(itemId);
                pickUp.transform.position = GameManager.instance.ControllingEntity.transform.position;
            }
            else
            {
                var wp = GameManager.Item.GetWeapon(itemId);
                InvenManager.instance.AttackItem.Add(wp, InvenType.Storage);
            }
        }
    }
}
