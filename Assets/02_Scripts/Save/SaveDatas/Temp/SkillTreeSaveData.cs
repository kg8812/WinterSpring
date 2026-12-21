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
            // 같은 실행에서 다른 슬롯을 불러올 때 이전 슬롯의 장착 효과·해금 목록이 남지 않게 먼저 비운다.
            // 장착 효과는 플레이어가 시작할 때 SkillTreeDatas.OnPlayerStart에서 다시 적용된다.
            SkillTreeDatas.ResetRuntime();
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