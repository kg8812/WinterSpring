using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Items.AttackItems.Weapons;

namespace Apis.Actors.Players
{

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

        [LabelText("콤보 유예 (초)"), Min(0f)]
        [Tooltip("지상 콤보 모션이 끝나 Idle로 돌아간 뒤에도 이 시간 안에 공격하면 1타가 아니라 다음 타로 이어진다.\n" +
                 "모션이 끝날 때까지 못 누른 늦은 입력을 받아 준다. 0이면 사용 안 함.\n" +
                 "마지막 타 뒤, 무기를 바꾼 경우, 이동·대시 등으로 끊긴 경우에는 이어지지 않는다. 공중은 착지 전까지 다시 칠 수 없으므로 해당 없음.")]
        public float comboGrace = 0f;

        [Title("공격 그룹", "그룹 선택 순서: 비챤 야수 → 무기의 AttackType (1 일반, 2 반복, 3 특수)")]
        [ListDrawerSettings(ListElementLabelName = nameof(AttackMotionGroup.Label), ShowFoldout = true)]
        public List<AttackMotionGroup> groups = new();

        public AttackMotionGroup GetGroup(AttackMotionGroupId id) => groups.Find(g => g.id == id);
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

    /// <summary>공격 한 칸 (한 타). 공통 칸(상태, 블렌드, 끝 판정)에 공격 전용 설정을 더한다.</summary>
    [Serializable]
    public class AttackMotionStep : PlayerMotionStep
    {
        [LabelText("끝나면"), Tooltip("이 타가 끝났을 때(끝 판정 진행도에 도달했을 때) 할 일.\n" +
                                     "Idle로: 공격을 끝내고 Idle로 돌아간다. 대부분의 타.\n" +
                                     "반복: 같은 모션을 처음부터 다시 튼다. AttackEnd 신호가 오면 그때 끝낸다.\n" +
                                     "대기: 마지막 자세로 멈춰 있다가 AttackEnd 신호가 오면 끝낸다. 예: 릴파 검 돌진은 돌진이 끝날 때 코드가 신호를 보낸다.\n" +
                                     "끝나기 전에 다음 타를 입력하면 이 설정과 상관없이 다음 타로 넘어간다.")]
        public AttackStepFinish onFinish = AttackStepFinish.End;

        [LabelText("마지막 타"), Tooltip("켜면 콤보가 이 타에서 끝난다. 아래에 칸이 더 있어도 다음 공격은 1타부터 다시 시작한다.\n" +
                                       "목록의 마지막 칸(또는 무기 최대 타수에 해당하는 칸)은 켜지 않아도 자동으로 마지막 타다.")]
        public bool isFinal;
    }
}
