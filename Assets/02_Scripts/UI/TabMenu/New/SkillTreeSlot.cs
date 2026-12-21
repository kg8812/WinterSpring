using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Apis.Actors.Players;
using Apis.Save;
using Apis.Skills.Players.SkillTrees;
using Apis.UI.Elements;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{

    public class SkillTreeSlot : UIAsset_Toggle
    {
        public enum SlotType
        {
            Low,High,Inven
        }
    
        public static bool IsDragging;
        public static UI_DragItem DragImg;
        public static SkillTreeSlot ToChangeSlot;
        private SkillTree _skillTree;
        public SkillTree CurSkillTree => _skillTree;
        public SlotType slotType;
        private TextMeshProUGUI _text;
        public Image skillIcon;
        public int index;
        public bool useDrag;
    
        public GameObject lockImage;
        [ShowIf("slotType",SlotType.Inven)]
        public GameObject levelTwo;
        [ShowIf("slotType",SlotType.Inven)]
        public GameObject lowLevel;
        [ShowIf("slotType",SlotType.Inven)]
        public Image[] highLevel;
        [ShowIf("slotType",SlotType.Inven)]
        public GameObject levelOne;
        [ShowIf("slotType",SlotType.Inven)]
        public Sprite[] playerHighIcons;
        public bool isLocked;

        public int skillTreeIndex => ((int)GameManager.instance.Player.playerType + 1) * 100 + index + 1;
        private static bool TryDrag(SkillTree item)
        {
            if (IsDragging || item == null) return false;
            DragImg.DragImg.sprite = item.icon;
            IsDragging = true;
            DragImg.DragOn();
            return true;
        }

        public override void Init()
        {
            base.Init();

            if (slotType == SlotType.Inven)
            {
                var skillTree = SkillTreeDatas.GetSkillTree(skillTreeIndex);
                if (skillTree != null)
                {
                    skillIcon.sprite = skillTree.icon;
                }
                SetLevelIcon(skillTree);
            }
        }
    
        public override void OnBeginDrag(PointerEventData eventData)
        {
            if (!useDrag) return;

            base.OnBeginDrag(eventData);
        
            if (TryDrag(_skillTree))
            {
                IsDragging = true;
                ToChangeSlot = this;
                skillIcon.color = Color.grey;
                SelectOn();
            }
        }

        public override void OnEndDrag(PointerEventData eventData)
        {
            if (!useDrag || !IsDragging) return;

            base.OnEndDrag(eventData);
            IsDragging = false;
            DragImg.DragOff();
            if (ToChangeSlot != null)
            {
                if (_skillTree == null) return;
            
                if (ToChangeSlot._skillTree != null)
                {
                    SystemManager.SystemAlert("이미 장착중인 슬롯입니다",null);
                    skillIcon.color = Color.white;
                    return;
                }

                if (!_skillTree.CheckEquipable(ToChangeSlot))
                {
                    SystemManager.SystemAlert("등급이 맞지 않습니다",null);
                    skillIcon.color = Color.white;
                
                    return;
                }

                if (!_skillTree.CheckSlotIndex(ToChangeSlot))
                {
                    SystemManager.SystemAlert("원래 위치에 넣어주세요",null);
                    skillIcon.color = Color.white;

                    return;
                }

                // 잠긴 장착 슬롯에는 놓지 않는다 (예전에는 놓으면 장착은 안 되고 원래 칸에서만 사라졌음)
                if (ToChangeSlot.slotType != SlotType.Inven && ToChangeSlot.isLocked)
                {
                    skillIcon.color = Color.white;
                    return;
                }

                // 장착·해제는 게임 로직(SkillTreeDatas)이 하고, 슬롯은 결과만 그린다
                var tree = _skillTree;
                if (ToChangeSlot.slotType == SlotType.Inven)
                {
                    SkillTreeDatas.Unequip(tree.Index);
                }
                else
                {
                    SkillTreeDatas.Equip(tree, ToChangeSlot.slotType, ToChangeSlot.index);
                }
                ToChangeSlot.Show(tree);
                ToChangeSlot.SelectOn();
                Show(null);
            }
            else
            {
                Debug.Log("No Slot");
                skillIcon.color = Color.white;
            }
        }

        void Lock()
        {
            lockImage.SetActive(true);
            skillIcon.gameObject.SetActive(false);
        }

        bool IsSkillTreeOpened()
        {
            return SkillTreeDatas.activatedIndex.Contains(skillTreeIndex);
        }
        // 슬롯에 스킬트리를 그린다. 화면만 바꾸고 장착 효과·저장 데이터는 건드리지 않는다.
        public void Show(SkillTree skillTree)
        {
            skillIcon.gameObject.SetActive(true);
            lockImage.SetActive(false);

            _skillTree = skillTree;
            skillIcon.color = Color.white;
        
            if (skillTree == null)
            {
                if (slotType == SlotType.Inven)
                {
                    if (IsSkillTreeOpened())
                    { 
                        skillIcon.color = Color.grey;
                    }
                    else
                    {
                        Lock();
                    }
                }
                else
                {
                    skillIcon.gameObject.SetActive(false);
                }
                return;
            }

            if (slotType == SlotType.Inven)
            {
                SetLevelIcon(skillTree);
            }
            else if (isLocked)
            {
                Lock();
                return;
            }

            skillIcon.sprite = skillTree.icon;
        }

        void SetLevelIcon(SkillTree tree)
        {
            switch (tree.SlotType)
            {
                case SkillTree.SlotTypeEnum.Low:
                    levelTwo.SetActive(false);
                    levelOne.SetActive(true);
                    lowLevel.SetActive(true);
                    highLevel.ForEach(x => x.gameObject.SetActive(false));
                    break;
                case SkillTree.SlotTypeEnum.High:
                    levelTwo.SetActive(false);
                    levelOne.SetActive(true);
                    lowLevel.SetActive(true);
                    highLevel.ForEach(x => x.gameObject.SetActive(true));
                    break;
                case SkillTree.SlotTypeEnum.Medium:
                    levelTwo.SetActive(true);
                    levelOne.SetActive(false);
                    highLevel.ForEach(x => x.gameObject.SetActive(true));
                    break;
            }
            highLevel.ForEach( x => x.sprite = playerHighIcons[(int)GameManager.instance.Player.playerType]);
        }
        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            if (!useDrag) return;

            if (IsDragging)
            {
                ToChangeSlot = this;
            }
        }
        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            if (!useDrag) return;

            if (IsDragging && ReferenceEquals(this, ToChangeSlot))
            {
                ToChangeSlot = null;
            }
        }
    }
}
