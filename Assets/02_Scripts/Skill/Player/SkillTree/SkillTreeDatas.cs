using System.Collections.Generic;
using System.Linq;
using Sirenix.Utilities;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Data;
using Apis.Save;
using Apis.UI.TabMenu;
using Apis.Utilities;
using Apis.Utilities.AssetLoading;
using Apis.Utilities.Managers;

namespace Apis.Skills.Players.SkillTrees
{
    public class SkillTreeDatas : Database
    {
        static Dictionary<int, SkillTree> skillTrees;

        static Dictionary<int, SkillTreeDataType> dataDict;

        private static HashSet<int> _equippedIndex = new();
        public static HashSet<int> equippedIndex => _equippedIndex ??= new();

        private static HashSet<int> _activatedIndex = new();
        public static HashSet<int> activatedIndex => _activatedIndex ??= new();

        // 스킬트리별로 효과를 마지막으로 적용한 스킬 인스턴스.
        // 스킬트리 Activate는 이벤트 구독·스탯 추가가 많아 같은 인스턴스에 두 번 적용하면 효과가 겹친다.
        // 플레이어가 새로 생성되거나 스킬이 바뀌면 인스턴스가 달라지므로 그때만 다시 적용한다.
        private static readonly Dictionary<int, (PlayerActiveSkill active, PlayerPassiveSkill passive)> _appliedTo = new();

        // 현재 슬롯의 장착 정보(저장 데이터). 장착 상태의 원본은 이것 하나다.
        private static Dictionary<int, SkillTreeSaveData.SkillTreeSlotData> EquippedSlots =>
            GameManager.Save.currentSlotData.TempSaveData.SkillTreeData.equippedSkillTrees;

        private static int LevelOf(SkillTreeSlot.SlotType slotType) => slotType == SkillTreeSlot.SlotType.High ? 2 : 1;

        // 스킬트리를 슬롯에 장착한다: 저장 데이터에 기록하고 효과를 적용한다. (UI는 이 함수만 부른다)
        public static void Equip(SkillTree tree, SkillTreeSlot.SlotType slotType, int slotIndex)
        {
            int level = LevelOf(slotType);
            if (EquippedSlots.TryGetValue(tree.Index, out var prev) && LevelOf(prev.slotType) != level)
            {
                // 다른 단계 슬롯으로 옮기면 이전 단계 효과를 해제하고 새 단계로 적용한다
                DeApplySkillTree(tree.Index);
            }

            EquippedSlots[tree.Index] = new SkillTreeSaveData.SkillTreeSlotData
            {
                slotIndex = slotIndex,
                slotType = slotType,
            };
            ApplySkillTree(tree.Index, level);
        }

        // 스킬트리 장착을 해제한다: 효과를 해제하고 저장 데이터에서 지운다.
        public static void Unequip(int index)
        {
            DeApplySkillTree(index);
            EquippedSlots.Remove(index);
        }

        // 플레이어가 시작할 때 한 번 부른다. 저장된 장착 스킬트리를 새 스킬에 적용하고,
        // 이후 스킬이 바뀔 때(아이템 스킬 교체·원래 스킬로 복귀)도 다시 적용되게 연결한다.
        public static void OnPlayerStart(Player player)
        {
            player.OnActiveSkillChange += OnActiveSkillChanged;
            player.OnPassiveSkillChange += OnPassiveSkillChanged;
            ApplyEquipped();
        }

        private static void OnActiveSkillChanged(ActiveSkill _) => ApplyEquipped();
        private static void OnPassiveSkillChanged(PassiveSkill _) => ApplyEquipped();

        // 저장된 장착 스킬트리를 현재 스킬에 적용한다. 이미 적용한 스킬 인스턴스는 건너뛴다.
        public static void ApplyEquipped()
        {
            if (GameManager.instance.Player == null || GameManager.Save.currentSlotData == null) return;

            foreach (var pair in EquippedSlots.ToList())
            {
                ApplySkillTree(pair.Key, LevelOf(pair.Value.slotType));
            }
        }

        // 저장을 불러오기 전에 부른다. 이전 슬롯의 장착 효과·해금 목록이 다음 슬롯으로 넘어가지 않게 비운다.
        public static void ResetRuntime()
        {
            DeActiveAll();
            activatedIndex.Clear();
            _appliedTo.Clear();
        }

        private static void ApplySkillTree(int index,int level)
        {
            if (skillTrees.TryGetValue(index, out var tree))
            {
                var player = GameManager.instance.Player;
                if (player == null || tree.PlayerType != player.playerType) return;

                if (!equippedIndex.Contains(index))
                {
                    foreach (var skillTreeTag in tree.Tags)
                    {
                        GameManager.Tag.AddTag(skillTreeTag);
                    }
                }

                _appliedTo.TryGetValue(index, out var applied);
                if (player.ActiveSkill is PlayerActiveSkill active && !ReferenceEquals(applied.active, active))
                {
                    active.Accept(tree,level);
                    applied.active = active;
                }
                if (player.PassiveSkill is PlayerPassiveSkill passive && !ReferenceEquals(applied.passive, passive))
                {
                    passive.Accept(tree,level);
                    applied.passive = passive;
                }
                _appliedTo[index] = applied;

                equippedIndex.Add(index);
            }
        }

        private static void DeApplySkillTree(int index)
        {
            if (skillTrees.TryGetValue(index, out var tree) && equippedIndex.Contains(index))
            {
                foreach (var skillTreeTag in tree.Tags)
                {
                    GameManager.Tag.MinusTag(skillTreeTag);
                }

                tree.DeActivate();

                equippedIndex.Remove(index);
                _appliedTo.Remove(index);
            }
        }

        public static void DeActiveAll()
        {
            var list = equippedIndex.ToList();
            list.ForEach(DeApplySkillTree);
        }

        public static bool TryGetSkillTreeData(int index, out SkillTreeDataType data)
        {
            return dataDict.TryGetValue(index, out data);
        }

        public override void ProcessDataLoad()
        {
            dataDict = GameManager.Data.GetDataTable<SkillTreeDataType>(DataTableType.SkillTree)
                .ToDictionary(x => int.Parse(x.Key), x => x.Value);
            skillTrees = ResourceUtil.LoadAll<SkillTree>("SkillTrees").ToDictionary(x => x.Index, x => x);

            skillTrees.Values.ForEach(x => { x.Init(); });
        }

        public static List<SkillTree> GetAvailableSkillTrees()
        {
            return skillTrees.Values.Where(x =>
                    !equippedIndex.Contains(x.Index) && activatedIndex.Contains(x.Index) && GameManager.instance.Player.playerType == x.PlayerType)
                .OrderBy(x => x.Index).ToList();
        }

        public static List<SkillTree> GetActivatedSkillTrees()
        {
            return equippedIndex.Select(x => skillTrees[x]).OrderBy(x => x.Index).ToList();
        }


        public static List<SkillTree> GetSkillTreeList(PlayerType playerType)
        {
            return skillTrees.Values.Where(x => x.PlayerType == playerType).OrderBy(x => x.Index).ToList();
        }

        public static List<SkillTree> GetSkillTreeList()
        {
            return skillTrees.Values.OrderBy(x => x.Index).ToList();
        }

        public static SkillTree GetSkillTree(int index)
        {
            return skillTrees[index];
        }
    }
}