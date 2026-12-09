using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Apis;
using chamwhy;
using Default;
using NewNewInvenSpace;
using UnityEngine;

public class UI_CheatAccessoryPage : UI_CheatItemPage
{
    protected override List<Entry> GetEntries()
    {
        return GameManager.Item.Accessories.OrderBy(x => x.ItemId)
            .Select(x => new Entry(x.ItemId, StrUtil.GetEquipmentName(x.ItemId))).ToList();
    }

    protected override void AddItem(int itemId)
    {
        if (InvenManager.instance.Acc.IsFull(InvenType.Storage))
        {
            var pickUp = GameManager.Item.AccPickUp.CreateNew(itemId);
            pickUp.transform.position = GameManager.instance.ControllingEntity.transform.position;
        }
        else
        {
            var acc = GameManager.Item.GetAcc(itemId);
            InvenManager.instance.Acc.Add(acc, InvenType.Storage);
        }
    }
}
