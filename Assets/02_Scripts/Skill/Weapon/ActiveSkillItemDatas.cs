using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;
using Apis.Data;
using Apis.Items.AttackItems;
using Apis.Utilities.Managers;

namespace Apis.Skills.Weapons
{
    public class ActiveSkillItemDatas: Database
    {
        public static Dictionary<int, ActiveSkillItemDataType> activeSkillItems;
        public override void ProcessDataLoad()
        {
            var dict = GameManager.Data.GetDataTable<ActiveSkillItemDataType>(DataTableType.ActiveSkillItem);
            activeSkillItems = dict.ToDictionary(x => int.Parse(x.Key), x => x.Value);
        }
    }
}