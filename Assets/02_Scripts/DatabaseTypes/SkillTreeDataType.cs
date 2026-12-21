using System;
using Apis.Save;
using Apis.Skills.Players.SkillTrees;
using Apis.Utilities.Managers;

namespace Apis.Data
{
    [Serializable]
    public class SkillTreeDataType
    {
        public int index;
        public PlayerType playerType;
        public TagManager.SkillTreeTag[] tags;
        public SkillTree.TreeTypeEnum treeType;
        public SkillTree.SlotTypeEnum slotType;
        public int name;
        public int lowDescription;
        public int highDescription;
        public int[] tagNames;
        
    }
}
