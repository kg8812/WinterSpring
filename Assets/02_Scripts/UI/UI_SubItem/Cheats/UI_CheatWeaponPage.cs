using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Apis;
using chamwhy;
using Default;
using NewNewInvenSpace;
using UnityEngine;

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
