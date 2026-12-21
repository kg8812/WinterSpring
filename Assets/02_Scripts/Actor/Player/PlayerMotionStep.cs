using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Apis.Actors.Players
{

    /// <summary>
    /// 모션 한 칸: 어떤 Animator 상태를 어떤 블렌드로 틀고, 언제 끝난 것으로 볼지.
    /// 값만 들고 있고, 끝났을 때 무엇을 할지는 쓰는 쪽(공격, 스킬)이 정한다.
    /// 공격은 이걸 확장한 AttackMotionStep을, 무기 스킬(MagicSkill)은 이걸 그대로 쓴다.
    /// </summary>
    [Serializable]
    public class PlayerMotionStep
    {
        [LabelText("상태"), ValueDropdown(nameof(StateDropdown))]
        [Tooltip("이 칸에 재생할 Animator 상태. 목록은 플레이어 Animator의 상태들이다.\n" +
                 "실제로 나오는 클립은 그 상태에 들어 있는 클립이고, 무기·캐릭터 Override가 있으면 바뀐 클립이 나온다.\n" +
                 "상태를 다른 서브 스테이트 머신으로 옮기거나 이름을 바꾸면 여기서 다시 골라야 한다.")]
        public string state;

        [LabelText("들어올 때 블렌드"), Tooltip("이전 모션에서 이 칸으로 넘어오며 두 모션을 섞는 시간(초). 0이면 바로 바뀐다.\n" +
                                           "음수(-1)면 기본값을 쓴다. 공격은 공격 모션 표 맨 위의 '공격 시작'(1타) / '다음 타로'(2타부터), 무기 스킬은 0.")]
        public float blendIn = -1f;

        [LabelText("끝 판정 진행도"), Tooltip("모션이 얼마나 재생되면 이 칸이 끝난 것으로 볼지. 0~1 (1 = 모션 끝까지). Animator의 Exit Time과 같다.\n" +
                                          "음수(-1)면 기본값을 쓴다. 공격은 공격 모션 표 맨 위의 값, 무기 스킬은 1.")]
        public float endTime = -1f;

        [LabelText("끝나고 Idle 블렌드"), Tooltip("끝나고 Idle로 돌아갈 때 두 모션을 섞는 시간(초). 0이면 바로 Idle이 된다.\n" +
                                            "이동·대시 등으로 끊길 때는 이 값이 아니라 캔슬용 기본값을 쓴다.\n" +
                                            "음수(-1)면 기본값을 쓴다. 공격은 공격 모션 표 맨 위의 '끝나고 Idle로', 무기 스킬은 0.")]
        public float endBlend = -1f;

        public int Hash => Animator.StringToHash(state);

        public float BlendIn(float fallback) => blendIn >= 0 ? blendIn : fallback;
        public float EndTime(float fallback) => endTime >= 0 ? endTime : fallback;
        public float EndBlend(float fallback) => endBlend >= 0 ? endBlend : fallback;

        public string Label
        {
            get
            {
                if (string.IsNullOrEmpty(state)) return "(상태 없음)";
                int dot = state.LastIndexOf('.');
                return dot >= 0 ? state.Substring(dot + 1) : state;
            }
        }

        private static IEnumerable<ValueDropdownItem<string>> StateDropdown()
        {
    #if UNITY_EDITOR
            return EditorStateDropdown();
    #else
            return Array.Empty<ValueDropdownItem<string>>();
    #endif
        }

    #if UNITY_EDITOR
        public const string ControllerPath = "Assets/07_Animations/Player/PlayerAnimators/PlayerAnimator.controller";

        // 상태 드롭다운: 플레이어 컨트롤러 Base Layer의 모든 상태 (표시는 '/'로 나눈 트리, 값은 '.'으로 이은 전체 경로)
        public static IEnumerable<ValueDropdownItem<string>> EditorStateDropdown()
        {
            var controller = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(ControllerPath);
            if (controller == null || controller.layers.Length == 0) yield break;

            var root = controller.layers[0].stateMachine;
            foreach (var item in Collect(root, root.name, ""))
                yield return item;
        }

        private static IEnumerable<ValueDropdownItem<string>> Collect(UnityEditor.Animations.AnimatorStateMachine sm, string fullPath, string display)
        {
            foreach (var child in sm.states)
                yield return new ValueDropdownItem<string>(display + child.state.name, fullPath + "." + child.state.name);

            foreach (var child in sm.stateMachines)
            {
                var name = child.stateMachine.name;
                foreach (var item in Collect(child.stateMachine, fullPath + "." + name, display + name + "/"))
                    yield return item;
            }
        }
    #endif
    }
}
