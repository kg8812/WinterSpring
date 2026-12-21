using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Apis.Items;
using Apis.Items.AttackItems.Weapons;
using Apis.Items.Inventories;
using Apis.Save;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{

    /// <summary>
    /// 보관함에서 정해진 아이템 하나의 자리인 칸. 비어 있으면(장착 중이거나 아직 못 얻음)
    /// 얻은 적 있는 아이템은 회색 아이콘, 못 얻은 아이템은 자물쇠로 표시한다.
    /// 어떤 아이템의 칸인지는 SlotItemId / SlotItemImage를 재정의해서 바꾼다 (마법: MagicSlot).
    /// </summary>
    public class WeaponSlot : ItemSlot
    {
        [SerializeField] private WeaponSlotData _weaponSlotData;
        [SerializeField] private Image lockedImg;

        /// <summary>이 칸의 아이템 번호. 0이면 정해진 아이템 없음.</summary>
        protected virtual int SlotItemId => _weaponSlotData != null ? _weaponSlotData.WeaponId : 0;

        /// <summary>이 칸의 아이템 아이콘 (비었을 때 회색으로 그릴 그림).</summary>
        protected virtual Sprite SlotItemImage =>
            GameManager.Item.Weapon.WpDict.TryGetValue(SlotItemId, out var weapon) ? weapon.Image : null;

        public override void OnSlotChanged(int ind, Item item)
        {
            base.OnSlotChanged(ind, item);
        
            if (ind != index) return;
            Sprite slotImage = SlotItemImage;
            if (slotImage != null)
            {
                itemImg.sprite = slotImage;
            }
        
            lockedImg.enabled = false;
            itemImg.color = Color.white;
            if (item == null && invenType == InvenType.Storage)
            {
                if (IsWeaponUnlocked())
                {
                    itemImg.enabled = true;
                    itemImg.color = Color.grey;
                }
                else
                {
                    lockedImg.enabled = true;
                    itemImg.enabled = false;
                }
            }
        }

        public bool IsWeaponUnlocked()
        {
            int id = SlotItemId;
            return id != 0 && DataAccess.Codex.IsOpen(CodexData.CodexType.Item, id);
        }
    
    }
}
