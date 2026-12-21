using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Data;
using Apis.Save;
using Apis.Skills;
using Apis.Skills.Weapons;
using Apis.Utilities;
using Apis.Utilities.AssetLoading;
using Apis.Utilities.Managers;

namespace Apis.Items.AttackItems
{
    public class ActiveSkillItem: Item, IAttackItem
    {
        protected string _name;
        protected string flavourText;
        protected string description;

        public int itemId { get; set; }

        public override int ItemId => itemId;
        public override string Name => _name;
        
        public override string FlavourText => flavourText;
        
        public override string Description => description;
        
        [ReadOnly][ShowInInspector]public ActiveSkill ActiveSkill { get; set; }

        private ActiveSkillItemDataType _data;
        
        
        public override void Init()
        {
            base.Init();
            // 예전에는 itemId를 채우는 곳이 없어 항상 0이었다 → 아이콘 표를 못 찾고, 프리셋 등 ItemId도 0이었다.
            itemId = ActiveSkill.itemId;
            // 마법 36종이 한 풀을 같이 쓰므로, 이전 마법의 저장 데이터(번호)가 남지 않게 비운다. 다음 접근 때 지금 번호로 새로 만든다.
            SaveData = null;
            ActiveSkillItemDatas.activeSkillItems.TryGetValue(itemId, out _data);
            // 같은 아이템 객체를 풀에서 다른 마법에 재사용하므로, 이전 마법의 아이콘이 남지 않게 매번 다시 정한다.
            if (_data != null)
            {
                Image = ResourceUtil.Load<Sprite>(_data.iconPath);
            }
            ActiveSkill.Init();
            _name = LanguageManager.Str(ActiveSkill.SkillName);
            description = LanguageManager.Str(ActiveSkill.Desc);
            // 플레이버는 무기·악세서리와 같은 규칙 (20 + 아이템 번호). 예전에는 채우지 않아 항상 비어 있었다.
            flavourText = StrUtil.GetFlavorText(itemId, 1);
        }

        public override void Activate()
        {
        }

        public void BeforeAttack()
        {
            ActiveSkill.BeforeAttack();
        }

        public void UseAttack()
        {
            ActiveSkill.Use();
        }

        public bool TryAttack()
        {
            return ActiveSkill.TryUse();
        }

        public AttackCategory Category => AttackCategory.Magic;

        public void WhenIconIsSet(UI_AtkItemIcon icon)
        {
            if (icon == null) return;
            
            icon.Skill = ActiveSkill;
        }

        public void EndAttack()
        {
            ActiveSkill?.DeActive();
        }

        public void OnAttackItemChange()
        {
        }

        protected override void OnCollect()
        {
            base.OnCollect();
            // 무기와 같이 얻은 적 있는 마법으로 기록 → 보관함 칸이 비어도(장착 중) 회색 아이콘으로 남는다 (MagicSlot).
            DataAccess.Codex.UnLock(CodexData.CodexType.Item, ItemId);
        }

        protected override void OnEquip(IMonoBehaviour user)
        {
            base.OnEquip(user);
            ActiveSkill.Equip(user);
        }

        protected override void OnUnEquip()
        {
            base.OnUnEquip();
            ActiveSkill.UnEquip();
        }

        public override void Return()
        {
            base.Return();
            GameManager.Item.ActiveSkillItem.Return(this);
        }

        
        public UI_AtkItemIcon Icon { get; set; }
        public int AtkSlotIndex { get; set; }

        public int InvenSlotIndex => ActiveSkill.InvenIndex;
    }
}