using System.Collections.Generic;
using UnityEngine;
using Apis.Actors.Players.States;
using Apis.Items.AttackItems;
using Apis.Items.AttackItems.Weapons;
using Apis.Utilities;
using Apis.Utilities.Units;
using EventType = Apis.Utilities.EventType;

namespace Apis.Actors.Players
{

    /// <summary>
    /// 플레이어 공격 모션을 코드에서 직접 지정한다.
    /// 예전에는 Animator가 화살표로 다음 모션을 고르고, 상태마다 붙은 Behaviour가 그 결과를 코드에 알려 줬다.
    /// 여기서는 공격 모션 표(PlayerAttackMotionTable)의 n번째 칸을 골라 재생기(PlayerMotionPlayer)로 틀고,
    /// 재생을 지시하는 그 자리에서 시작·종료 처리를 한다. 그래서 1타든 4타든 같은 함수를 지나간다.
    /// 이 클래스는 "몇 번째 칸을 틀지"와 공격 처리만 맡고, 재생·끝 판정·Idle 복귀는 재생기가 맡는다.
    ///  - 진입 조건, 콤보 화살표              → SelectSteps / PlayNext
    ///  - AnimAtkMotionBehaviour             → StartMotion / ExitMotion
    ///  - 무기 보이기/숨기기 CallEvent         → 첫 타 / End
    ///  - AnimAttackBehaviour                → End (AfterWeaponAtk, 콤보 초기화)
    ///  - 캔슬 화살표, Exit Time 화살표        → End, Tick
    /// </summary>
    public class PlayerAttackMotion
    {
        public enum EndKind
        {
            Finished, // 모션이 끝남
            Cancel,   // 다른 상태로 넘어감 (이동, 대시 등)
            Forced,   // 스킬 등에 의한 강제 캔슬
            Silent,   // 정리만 하고 모션은 건드리지 않음 (곧바로 다른 공격을 시작할 때)
        }

        private static readonly int MaxGroundAtkHash = Animator.StringToHash("MaxGroundAtk");
        private static readonly int MaxAirAtkHash = Animator.StringToHash("MaxAirAtk");
        private static readonly int AtkSpeedHash = Animator.StringToHash("AtkSpeed");
        private static readonly int AttackEndHash = Animator.StringToHash("AttackEnd");

        private readonly Player _player;
        private readonly PlayerMotionPlayer _motion;
        private PlayerAttackMotionTable _defaultTable;
        private bool _validated;

        // 지금 재생 중인 공격
        private AttackMotionGroup _group;
        private List<AttackMotionStep> _steps;
        private AttackMotionStep _step;
        private bool _isAir;
        private int _combo;       // 지금 타 번호 (1부터, 0 = 없음)
        private int _max;         // 이번 콤보의 최대 타수

        // 콤보 유예: 콤보가 끝난 직후 잠깐 동안은 다음 공격을 이어지는 타로 본다
        private float _graceUntil = -1f;
        private int _graceCombo;
        private AttackMotionGroup _graceGroup;
        private List<AttackMotionStep> _graceSteps;
        private IAttackItem _graceItem;

        public bool IsActive { get; private set; }

        public PlayerAttackMotion(Player player)
        {
            _player = player;
            _motion = new PlayerMotionPlayer(player);
        }

        private Animator Animator => _player.animator;

        private PlayerAttackMotionTable Table
        {
            get
            {
                var table = _player.AnimController.MotionTable;
                if (table != null) return table;
                if (_defaultTable == null)
                {
                    Debug.LogError("[공격 모션] PlayerAnimator에 공격 모션 표가 연결되지 않았습니다.");
                    _defaultTable = ScriptableObject.CreateInstance<PlayerAttackMotionTable>();
                }
                return _defaultTable;
            }
        }

        /// <summary>다음 타를 재생한다. 지금 공격과 그룹이 다르면 새 공격으로 시작한다.</summary>
        public void PlayNext()
        {
            ValidateOnce();

            // 예전 방식용 신호가 남아 다른 화살표를 움직이지 않게 지운다
            _player.AnimController.ResetTrigger(EAnimationTrigger.Attack);
            _player.AnimController.ResetTrigger(EAnimationTrigger.AttackInit);

            if (!SelectSteps(out var group, out var steps, out bool isAir))
            {
                // 예전 Attackerror: 공격 모션이 없으면 바로 Idle로 (Idle 도착 신호로 공격 상태가 풀린다)
                Debug.LogWarning("[공격 모션] 지금 공격에 맞는 그룹이 표에 없습니다.");
                End(EndKind.Silent);
                _motion.IdleNow();
                return;
            }

            // 그룹이나 지상/공중이 바뀌었으면 이전 공격을 정리하고 새로 시작
            if (IsActive && (group != _group || steps != _steps))
                End(EndKind.Silent);

            if (_combo > 0) ExitMotion(_combo);

            // 콤보가 0이면 새 공격 (예전에는 Any State → MainAttack 진입)
            int prevCombo = _player.weaponAtkInfo.atkCombo;
            if (!IsActive && TakeGrace(group, steps, out int graceCombo)) prevCombo = graceCombo;
            ClearGrace();

            bool isFirst = !IsActive || _player.weaponAtkInfo.atkCombo == 0;
            if (isFirst)
            {
                Animator.ResetTrigger(AttackEndHash);
                if (group.toggleBoneFollower) _player.TurnOnBoneFollower();
            }
            IsActive = true;

            int max = MaxCombo(group, steps, isAir);

            int combo = prevCombo + 1;
            if (combo > max) combo = 1;

            var step = steps[combo - 1];

            Animator.SetFloat(AtkSpeedHash, 1 + _player.AtkSpeed / 100);
            _motion.Play(step,
                step.BlendIn(isFirst ? Table.attackStart : Table.comboNext),
                step.EndTime(Table.endNormalizedTime));

            _group = group;
            _steps = steps;
            _step = step;
            _isAir = isAir;
            _combo = combo;
            _max = max;

            StartMotion(combo, max);
        }

        /// <summary>공격 대기 상태에서 매 프레임 호출. 지금 타가 끝났으면 칸에 정해진 대로 처리한다.</summary>
        public void Tick()
        {
            if (!IsActive || _step == null || !_motion.Reached()) return;

            switch (_step.onFinish)
            {
                case AttackStepFinish.End:
                    End(EndKind.Finished);
                    break;

                case AttackStepFinish.Repeat:
                    if (ConsumeEndSignal()) End(EndKind.Finished);
                    else Replay();
                    break;

                case AttackStepFinish.WaitEndSignal:
                    if (ConsumeEndSignal()) End(EndKind.Finished);
                    break;
            }
        }

        /// <summary>공격을 끝낸다. 이미 끝났으면 아무것도 안 한다.</summary>
        public void End(EndKind kind, EPlayerState next = EPlayerState.Idle)
        {
            if (!IsActive) return;

            if (_combo > 0) ExitMotion(_combo);

            // 공중 콤보가 끝나면(다 쳤든 이동·스킬로 끊겼든) 이 무기는 착지 전까지 공중 공격 불가.
            // 예전에는 Idle 모션 도착 때만 걸어서, Idle을 거치지 않고 끊기면(공중 이동 등) 무한 공격이 됐다.
            // 대시·점프로 끊길 때는 그 상태가 들어오면서 AirAttackWaiting의 Reset이 다시 풀어 준다.
            if (_isAir && kind != EndKind.Silent && _player.onAir && AttackItemManager.CurrentItem != null)
                _player.CoolDown.SetAirAttackCd(AttackItemManager.CurrentItem.AtkSlotIndex, true);

            // 지상 콤보가 마지막 타 전에 끝났으면 잠깐 동안 이어 칠 수 있게 기억
            if (kind == EndKind.Finished && !_isAir && Table.comboGrace > 0 && _step != null && !_step.isFinal && _combo < _max)
            {
                _graceUntil = Time.time + Table.comboGrace;
                _graceCombo = _combo;
                _graceGroup = _group;
                _graceSteps = _steps;
                _graceItem = AttackItemManager.CurrentItem;
            }
            else ClearGrace();

            // 예전: WeaponAtk·LoopAtk 상태 머신 Exit의 CallEvent, MainAttack 상태 머신 Exit의 AnimAttackBehaviour
            if (_group != null && _group.toggleBoneFollower) _player.TurnOffBoneFollower();
            _player.AfterWeaponAtk();
            _player.weaponAtkInfo.atkCombo = 0;

            float endBlend = _step != null ? _step.EndBlend(Table.endToIdle) : Table.endToIdle;

            IsActive = false;
            _combo = 0;
            _step = null;
            _group = null;
            _steps = null;

            switch (kind)
            {
                case EndKind.Finished:
                    _motion.ToIdle(endBlend);
                    break;
                case EndKind.Cancel:
                    _motion.ToIdleUnless(next, Table.cancelToIdle);
                    break;
                case EndKind.Forced:
                    _motion.ToIdle(Table.forcedCancel);
                    break;
                default:
                    _motion.Stop();
                    break;
            }
        }

        /// <summary>공중에서 지금 콤보에 칠 타가 남았는지. 재생(PlayNext)과 같은 최대 타수로 판단한다.</summary>
        public bool HasNextAirHit()
        {
            int combo = _player.weaponAtkInfo.atkCombo;
            if (combo == 0) return true;
            if (!SelectSteps(out var group, out var steps, out bool isAir)) return true;

            // 그룹이나 지상/공중 목록이 바뀌면 새 콤보로 시작하므로 남은 타를 따지지 않는다
            if (IsActive && (group != _group || steps != _steps)) return true;
            return combo < MaxCombo(group, steps, isAir);
        }

        // 이 콤보의 최대 타수: 칸 수, 또는 무기 타수와 칸 수 중 작은 값
        private int MaxCombo(AttackMotionGroup group, List<AttackMotionStep> steps, bool isAir)
        {
            if (!group.useWeaponMaxCombo) return steps.Count;
            return Mathf.Clamp(Animator.GetInteger(isAir ? MaxAirAtkHash : MaxGroundAtkHash), 1, steps.Count);
        }

        private bool TakeGrace(AttackMotionGroup group, List<AttackMotionStep> steps, out int combo)
        {
            combo = _graceCombo;
            return _graceUntil >= 0 && Time.time <= _graceUntil
                   && group == _graceGroup && steps == _graceSteps
                   && AttackItemManager.CurrentItem == _graceItem;
        }

        private void ClearGrace()
        {
            _graceUntil = -1f;
            _graceGroup = null;
            _graceSteps = null;
            _graceItem = null;
        }

        // 예전 MainAttack 진입 조건. 비챤 야수 모드면 야수, 아니면 무기의 AttackType으로 고른다.
        private bool SelectSteps(out AttackMotionGroup group, out List<AttackMotionStep> steps, out bool isAir)
        {
            group = null;
            steps = null;
            isAir = _player.onAir;

            AttackMotionGroupId id;
            if (_player.attackStrategy is Player.ViichanBeastAttack)
                id = AttackMotionGroupId.Beast;
            else if (AttackItemManager.CurrentItem is Weapon weapon)
            {
                switch (weapon.AtkMotionType)
                {
                    case 1: id = AttackMotionGroupId.Weapon; break;
                    case 2: id = AttackMotionGroupId.Loop; break;
                    case 3: id = AttackMotionGroupId.Special; break;
                    default: return false;
                }
            }
            else return false;

            group = Table.GetGroup(id);
            if (group == null) return false;

            steps = group.GetSteps(isAir);
            return steps.Count > 0;
        }

        private bool ConsumeEndSignal()
        {
            if (!Animator.GetBool(AttackEndHash)) return false;
            Animator.ResetTrigger(AttackEndHash);
            return true;
        }

        // 같은 타를 처음부터 다시 (예전: 자기 자신으로 가는 Exit Time 화살표)
        private void Replay()
        {
            ExitMotion(_combo);
            _motion.Replay();
            StartMotion(_combo, _combo);
        }

        // 예전 AnimAtkMotionBehaviour.OnStateEnter
        private void StartMotion(int combo, int max)
        {
            _player.weaponAtkInfo.atkCombo = combo;
            _player.weaponAtkInfo.airOrGround = _isAir ? AnimAtkMotionBehaviour.AirOrGround.Air : AnimAtkMotionBehaviour.AirOrGround.Ground;

            if (_group.weaponAttack)
            {
                if (AttackItemManager.CurrentItem is Weapon weapon)
                {
                    weapon.OnAnimEnter(combo);
                    _player.Slash();

                    if (weapon.attackType == Weapon.AttackType.Collider)
                    {
                        if (_isAir) weapon.SetAirCollider(combo - 1, _player.attackColliders);
                        else weapon.SetGroundCollider(combo - 1, _player.attackColliders);
                    }
                }
                else
                {
                    Debug.LogError("[공격 모션] 무기 공격 그룹인데 무기가 없습니다.");
                }
            }

            if (combo == max || _step.isFinal) _player.OnFinalAttack = true;

            _player.StateEvent.ExecuteEventOnce(EventType.OnAttackSuccess, null);
        }

        // 예전 AnimAtkMotionBehaviour.OnStateExit
        private void ExitMotion(int combo)
        {
            _player.ExecuteEvent(EventType.OnAttackEnd, new EventParameters(_player));

            if (AttackItemManager.CurrentItem is Weapon weapon)
                weapon.OnAnimExit(combo);
        }

        // 표의 모든 칸이 Animator에 있는 상태인지 처음 한 번 확인
        private void ValidateOnce()
        {
            if (_validated) return;
            _validated = true;

            foreach (var group in Table.groups)
            {
                Check(group, group.ground, "지상");
                Check(group, group.air, "공중");
            }

            void Check(AttackMotionGroup group, List<AttackMotionStep> steps, string where)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    if (!_motion.HasState(steps[i]))
                        Debug.LogError($"[공격 모션 표] {group.id} {where} {i + 1}번 칸: 상태 '{steps[i].state}'가 Animator에 없습니다.");
                }
            }
        }
    }
}
