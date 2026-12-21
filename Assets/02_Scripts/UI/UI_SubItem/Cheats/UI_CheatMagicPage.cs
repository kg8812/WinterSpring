using System.Collections.Generic;
using System.Linq;
using Apis.Items;
using Apis.Items.AttackItems;
using Apis.Items.Inventories;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.SubItems
{

    /// <summary>
    /// F10 치트 창의 마법(스킬 아이템) 목록. 예전에는 마법을 줍기 아이템(ActiveSkill_PickUp)으로만 얻을 수 있었다.
    /// 보관함 칸 번호(InvenIndex) 순서로 보여 주고, 0(보관함 제외)은 뺀다. 무기 목록과 같은 규칙이다.
    /// </summary>
    public class UI_CheatMagicPage : UI_CheatItemPage
    {
        protected override List<Entry> GetEntries()
        {
            return GameManager.Item.ActiveSkillItem.SkillItemDict.Values
                .Where(x => x.InvenIndex > 0)
                .OrderBy(x => x.InvenIndex)
                .Select(x => new Entry(x.itemId, StrUtil.GetEquipmentName(x.itemId))) // 마법 이름도 무기처럼 11 + 아이템 번호
                .ToList();
        }

        protected override void AddItem(int itemId)
        {
            if (InvenManager.instance.AttackItem.IsFull(InvenType.Storage))
            {
                var pickUp = GameManager.Item.ActiveSkillPickUp.CreateNew(itemId);
                pickUp.transform.position = GameManager.instance.ControllingEntity.transform.position;
            }
            else
            {
                var item = GameManager.Item.GetActiveSkill(itemId);
                InvenManager.instance.AttackItem.Add(item, InvenType.Storage);
            }
        }
    }
}
