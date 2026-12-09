using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary>
/// 플레이어 공격 모션 표. 그룹마다 "몇 번째 타에 어떤 Animator 상태를 틀지" 목록을 들고 있다.
/// 코드(PlayerAttackMotion)는 이 목록의 n번째 칸을 CrossFade로 재생할 뿐이라,
/// 칸을 추가·삭제·순서 변경해도 Animator 화살표를 연결할 필요가 없다. 플레이 중에 고쳐도 다음 타부터 반영된다.
/// </summary>
[CreateAssetMenu(fileName = "PlayerAttackMotionTable", menuName = "Player/Attack Motion Table")]
public class PlayerAttackMotionTable : ScriptableObject
{
    [Title("기본 블렌드 (초)", "칸에서 따로 정하지 않으면 이 값을 쓴다")]
    [LabelText("공격 시작 (1타)")] public float attackStart = 0f;
    [LabelText("다음 타로")] public float comboNext = 0f;
    [LabelText("끝나고 Idle로")] public float endToIdle = 0.1f;
    [LabelText("캔슬하고 Idle로"), Tooltip("이동 등 다른 상태로 넘어갈 때")] public float cancelToIdle = 0.1f;
    [LabelText("강제 캔슬"), Tooltip("스킬 등에 의한 CancelAttack")] public float forcedCancel = 0f;

    [Title("공격 끝 판정")]
    [LabelText("끝 판정 진행도"), Range(0f, 1f), Tooltip("모션 진행도가 이 값에 도달하면 끝으로 본다 (1 = 모션 끝). Exit Time에 해당")]
    public float endNormalizedTime = 1f;

    [Title("공격 그룹", "그룹 선택 순서: 비챤 야수 → 무기의 AttackType (1 일반, 2 반복, 3 특수)")]
    [ListDrawerSettings(ListElementLabelName = nameof(AttackMotionGroup.Label), ShowFoldout = true)]
    public List<AttackMotionGroup> groups = new();

    public AttackMotionGroup GetGroup(AttackMotionGroupId id) => groups.Find(g => g.id == id);

#if UNITY_EDITOR
    public const string ControllerPath = "Assets/07_Animations/Player/PlayerAnimators/PlayerAnimator.controller";

    // 칸의 상태 드롭다운: 플레이어 컨트롤러 Base Layer의 모든 상태 (표시는 '/'로 나눈 트리, 값은 '.'으로 이은 전체 경로)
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

public enum AttackMotionGroupId
{
    [LabelText("일반 무기 (AttackType 1)")] Weapon,
    [LabelText("반복 공격 (AttackType 2)")] Loop,
    [LabelText("특수 (AttackType 3)")] Special,
    [LabelText("비챤 야수")] Beast,
}

/// <summary>한 칸(한 타)이 끝났을 때 할 일</summary>
public enum AttackStepFinish
{
    [LabelText("Idle로")] End,
    [LabelText("반복 (AttackEnd 신호까지)")] Repeat,
    [LabelText("대기 (AttackEnd 신호까지)")] WaitEndSignal,
}

[Serializable]
public class AttackMotionGroup
{
    [LabelText("그룹"), Tooltip("이 목록을 언제 쓸지. 공격할 때 코드(PlayerAttackMotion.SelectSteps)가 " +
                                "비챤 야수 모드인지, 들고 있는 무기의 AttackType이 뭔지 보고 그룹을 고른다.")]
    public AttackMotionGroupId id;

    [LabelText("무기 데이터로 공격"), Tooltip("무기로 때리는 공격이면 켠다.\n" +
                                       "켜면 타마다 무기에 설정된 그 타의 데미지·그로기·넉백을 판정 콜라이더에 넣고, " +
                                       "무기 휘두름 이벤트(OnWeaponSlash)를 보낸다.\n" +
                                       "끄면 무기 데이터를 쓰지 않는다. 비챤 야수처럼 무기 대신 다른 수치로 때리는 공격용.")]
    public bool weaponAttack = true;

    [LabelText("무기 타수 제한 따르기"), Tooltip("몇 타까지 칠 수 있는지를 누가 정할지.\n" +
                                          "켜면 무기가 정한 최대 타수까지만 간다. 예: 칸이 4개여도 대검은 3타짜리라 3타까지.\n" +
                                          "끄면 칸 수가 곧 최대 타수. 칸을 추가하면 그만큼 타수가 늘어난다.")]
    public bool useWeaponMaxCombo = true;

    [LabelText("무기 보이기/숨기기"), Tooltip("공격하는 동안에만 무기를 손에 보이게 할지.\n" +
                                       "켜면 첫 타에 무기가 나타나 손을 따라다니고, 공격이 끝나거나 끊기면 사라진다.\n" +
                                       "무기를 휘두르지 않는 공격(야수, 특수 돌진 등)은 끈다.")]
    public bool toggleBoneFollower = true;

    [LabelText("지상"), Tooltip("땅에서 공격할 때 쓰는 칸 목록. 위에서부터 1타, 2타, ...")]
    [ListDrawerSettings(ListElementLabelName = nameof(AttackMotionStep.Label))]
    public List<AttackMotionStep> ground = new();

    [LabelText("공중"), Tooltip("공중에서 공격할 때 쓰는 칸 목록. 위에서부터 1타, 2타, ...\n" +
                               "비워 두면 공중에서도 지상 목록을 그대로 쓴다.")]
    [ListDrawerSettings(ListElementLabelName = nameof(AttackMotionStep.Label))]
    public List<AttackMotionStep> air = new();

    public string Label => id.ToString();

    public List<AttackMotionStep> GetSteps(bool isAir) => isAir && air.Count > 0 ? air : ground;
}

[Serializable]
public class AttackMotionStep
{
    [LabelText("상태"), ValueDropdown(nameof(StateDropdown))]
    [Tooltip("이 타에 재생할 Animator 상태. 목록은 플레이어 Animator의 상태들이다.\n" +
             "실제로 나오는 클립은 그 상태에 들어 있는 클립이고, 무기·캐릭터 Override가 있으면 바뀐 클립이 나온다.\n" +
             "상태를 다른 서브 스테이트 머신으로 옮기거나 이름을 바꾸면 여기서 다시 골라야 한다.")]
    public string state;

    [LabelText("들어올 때 블렌드"), Tooltip("이전 모션에서 이 타로 넘어오며 두 모션을 섞는 시간(초). 0이면 바로 바뀐다.\n" +
                                       "음수(-1)면 표 맨 위 기본값을 쓴다. 1타는 '공격 시작', 2타부터는 '다음 타로' 값.")]
    public float blendIn = -1f;

    [LabelText("끝 판정 진행도"), Tooltip("모션이 얼마나 재생되면 이 타가 끝난 것으로 볼지. 0~1 (1 = 모션 끝까지). Animator의 Exit Time과 같다.\n" +
                                      "음수(-1)면 표 맨 위 기본값을 쓴다.")]
    public float endTime = -1f;

    [LabelText("끝나고 Idle 블렌드"), Tooltip("끝나고 Idle로 돌아갈 때 두 모션을 섞는 시간(초). 0이면 바로 Idle이 된다.\n" +
                                        "이동·대시 등으로 끊길 때는 이 값이 아니라 표 맨 위 '캔슬하고 Idle로' 값을 쓴다.\n" +
                                        "음수(-1)면 표 맨 위 '끝나고 Idle로' 값을 쓴다.")]
    public float endBlend = -1f;

    [LabelText("끝나면"), Tooltip("이 타가 끝났을 때(끝 판정 진행도에 도달했을 때) 할 일.\n" +
                                 "Idle로: 공격을 끝내고 Idle로 돌아간다. 대부분의 타.\n" +
                                 "반복: 같은 모션을 처음부터 다시 튼다. AttackEnd 신호가 오면 그때 끝낸다.\n" +
                                 "대기: 마지막 자세로 멈춰 있다가 AttackEnd 신호가 오면 끝낸다. 예: 릴파 검 돌진은 돌진이 끝날 때 코드가 신호를 보낸다.\n" +
                                 "끝나기 전에 다음 타를 입력하면 이 설정과 상관없이 다음 타로 넘어간다.")]
    public AttackStepFinish onFinish = AttackStepFinish.End;

    [LabelText("마지막 타"), Tooltip("켜면 콤보가 이 타에서 끝난다. 아래에 칸이 더 있어도 다음 공격은 1타부터 다시 시작한다.\n" +
                                   "목록의 마지막 칸(또는 무기 최대 타수에 해당하는 칸)은 켜지 않아도 자동으로 마지막 타다.")]
    public bool isFinal;

    public int Hash => Animator.StringToHash(state);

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
        return PlayerAttackMotionTable.EditorStateDropdown();
#else
        return Array.Empty<ValueDropdownItem<string>>();
#endif
    }
}
