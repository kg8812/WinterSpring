using System;
using System.Collections.Generic;
using UnityEngine;
using Apis.Items;
using Apis.Items.Accessories;
using Apis.Items.AttackItems;
using Apis.Items.AttackItems.Weapons;
using Apis.Items.Inventories;
using Apis.Utilities.Managers;

namespace Apis.Save
{
    [Serializable]
    public class InvenSaveData : ISaveData
    {
        public Queue<EquipmentSaveData> WeaponsEquip = new();
        public Queue<EquipmentSaveData> WeaponsInven = new();
        public Queue<EquipmentSaveData> AccEquip = new();
        public Queue<EquipmentSaveData> AccInven = new();
        public void BeforeSave()
        {
            WeaponsEquip.Clear();
            foreach (Item item in InvenManager.instance.AttackItem.Invens[InvenType.Equipment].Slots)
            {
                if (item == null) continue;
                WeaponsEquip.Enqueue(item.SaveData);
                item.SaveData.OnItemSave();
            }
            
            WeaponsInven.Clear();
            foreach (Item item in InvenManager.instance.AttackItem.Invens[InvenType.Storage].Slots)
            {
                if (item == null) continue;
                WeaponsInven.Enqueue(item.SaveData);
                item.SaveData.OnItemSave();
            }
            
            AccEquip.Clear();
            foreach (Item item in InvenManager.instance.Acc.Invens[InvenType.Equipment].Slots)
            {
                if (item == null) continue;
                AccEquip.Enqueue(item.SaveData);
                item.SaveData.OnItemSave();
            }
            
            AccInven.Clear();
            foreach (Item item in InvenManager.instance.Acc.Invens[InvenType.Storage].Slots)
            {
                if (item == null) continue;
                AccInven.Enqueue(item.SaveData);
                item.SaveData.OnItemSave();
            }
            
            // TODO: attack item hidden inven save?
        }

        public void OnLoaded()
        {
            InvenManager.instance.HardReset();

            while (WeaponsEquip.Count > 0)
            {
                EquipmentSaveData data = WeaponsEquip.Dequeue();
                Item item = CreateAttackItem(data.ItemId);
                if (item == null)
                {
                    Debug.LogError($"{data.ItemId}이 존재하지않음");
                    continue;
                }
                item.SaveData = data;
                InvenManager.instance.AttackItem.Add(item.SaveData.slotIndex,item, InvenType.Equipment);
            }
            
            while (WeaponsInven.Count > 0)
            {
                EquipmentSaveData data = WeaponsInven.Dequeue();
                Item item = CreateAttackItem(data.ItemId);
                if (item == null)
                {
                    Debug.LogError($"{data.ItemId}이 존재하지않음");
                    continue;
                }
                item.SaveData = data;
                InvenManager.instance.AttackItem.Add(item.SaveData.slotIndex,item, InvenType.Storage);
            }

            while (AccEquip.Count > 0)
            {
                EquipmentSaveData data = AccEquip.Dequeue();
                Accessory item = GameManager.Item.Acc.CreateNew(data.ItemId);
                if (item == null)
                {
                    Debug.LogError($"{data.ItemId}이 존재하지않음");
                    continue;
                }
                item.SaveData = data;
                InvenManager.instance.Acc.Add(item.SaveData.slotIndex,item, InvenType.Equipment);
            }
           
            while (AccInven.Count > 0)
            {
                EquipmentSaveData data = AccInven.Dequeue();
                Accessory item = GameManager.Item.Acc.CreateNew(data.ItemId);
                if (item == null)
                {
                    Debug.LogError($"{data.ItemId}이 존재하지않음");
                    continue;
                }
                item.SaveData = data;
                InvenManager.instance.Acc.Add(item.SaveData.slotIndex,item, InvenType.Storage);
            }
        }
        
        /// <summary>
        /// 공격 아이템 칸에는 무기와 마법이 같이 저장된다. 무기 목록에 없는 번호는 마법으로 만든다.
        /// (예전에는 무기로만 만들어 마법은 불러올 때 빠졌다.)
        /// </summary>
        private static Item CreateAttackItem(int itemId)
        {
            Weapon weapon = GameManager.Item.Weapon.CreateNew(itemId);
            if (weapon != null) return weapon;
            return GameManager.Item.ActiveSkillItem.CreateNew(itemId);
        }

        public void Initialize()
        {
            WeaponsEquip.Clear();
            WeaponsInven.Clear();
            AccEquip.Clear();
            AccInven.Clear();
            InvenManager.instance.HardReset();

        }
    }
}