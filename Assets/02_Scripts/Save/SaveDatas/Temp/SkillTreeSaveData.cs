using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.Utilities;
using UnityEngine;
using Apis.Skills.Players.SkillTrees;
using Apis.UI.TabMenu;
using Apis.Utilities;

namespace Apis.Save
{
    [Serializable]
    public class SkillTreeSaveData : ISaveData
    {
        [Serializable]
        public struct SkillTreeSlotData
        {
            public int slotIndex;
            public SkillTreeSlot.SlotType slotType;
        }
        public Dictionary<int,SkillTreeSlotData> equippedSkillTrees = new();
        public HashSet<int> activatedSkillTrees = new();

        public void BeforeSave()
        {
            activatedSkillTrees = Utils.DeepCopyHashSet(SkillTreeDatas.activatedIndex);
        }

        public void OnLoaded()
        {
            activatedSkillTrees.ForEach(x =>
            {
                SkillTreeDatas.activatedIndex.Add(x);
            });
        }

        public void Initialize()
        {
            equippedSkillTrees.Clear();
            activatedSkillTrees.Clear();
            SkillTreeDatas.activatedIndex.Clear();
        }
    }
}