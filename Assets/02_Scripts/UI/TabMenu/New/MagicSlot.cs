using UnityEngine;
using Apis.Items;
using Apis.Items.AttackItems;
using Apis.Skills;
using Apis.Skills.Weapons;
using Apis.Utilities.AssetLoading;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{

    /// <summary>
    /// 마법 보관함 칸. 무기 칸과 같이 장착 중이면 회색 아이콘, 못 얻었으면 자물쇠를 보여준다.
    /// 마법은 스킬마다 보관함 칸 번호(InvenIndex)가 정해져 있어, 칸 데이터 에셋 없이 칸 위치로 마법을 찾는다.
    /// </summary>
    public class MagicSlot : WeaponSlot
    {
        private int _cachedIndex = -1;
        private int _itemId;
        private Sprite _image;

        protected override int SlotItemId
        {
            get
            {
                Refresh();
                return _itemId;
            }
        }

        protected override Sprite SlotItemImage
        {
            get
            {
                Refresh();
                return _image;
            }
        }

        // 칸 번호(index)는 인벤토리 창이 열릴 때 정해지므로, 바뀌었을 때만 다시 찾는다.
        private void Refresh()
        {
            if (_cachedIndex == index) return;
            _cachedIndex = index;
            _itemId = 0;
            _image = null;

            foreach (ActiveSkill skill in GameManager.Item.ActiveSkillItem.SkillItemDict.Values)
            {
                // 보관함 칸 번호는 InvenIndex - 1 (AtkItemInventoryList.AddItem과 같은 규칙)
                if (skill.InvenIndex - 1 != index) continue;
                _itemId = skill.itemId;
                break;
            }

            if (_itemId != 0 && ActiveSkillItemDatas.activeSkillItems.TryGetValue(_itemId, out var data))
            {
                _image = ResourceUtil.Load<Sprite>(data.iconPath);
            }
        }
    }
}
