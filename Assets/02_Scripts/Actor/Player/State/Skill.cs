using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Skills;
using Apis.Utilities;
using Apis.Utilities.Units;
using EventType = Apis.Utilities.EventType;
using Skill = Apis.Actors.Players.States.Skill;

namespace Apis.Actors.Players.States {
    public class Skill : EventState , IInterruptable
    {
        //TODO: OnFinalAttack 임시 작업
        public override EPlayerState NextState { get => EPlayerState.Idle; set {} }
        private bool escape;
        public override void OnEnter(Player t)
        {
            base.OnEnter(t);

            _player.IsSkill = true;
            _player.Stop();

            if(_player.onAir) 
                _player.OnFinalSkill = true;

            escape = false;

            _player.curSkill?.OnAfterDuration.AddListener(Escape);

            _player.StateEvent.AddEvent(EventType.OnIdleMotion, Escape);

            _player.StateEvent.AddEvent(EventType.OnSkillEnd, Escape);
        }

        public override void OnExit()
        {
            base.OnExit();
            _player.OnFinalAttack = false;
            _player.IsSkill = false;

            // 대시·피격 등 다른 상태로 끊기면 무기 스킬 모션도 끊는다 (예전: IsDash 화살표).
            // 스킬이 끝나 Idle로 가는 경우는 남은 모션을 끝까지 재생한다 (예전에도 Animator가 클립 끝까지 틀었다).
            var next = _player.CurrentState;
            if (next != EPlayerState.Idle)
                _player.SkillMotion.Cancel(next);

            _player.curSkill?.EndMotion();
            _player.curSkill?.OnAfterDuration.RemoveListener(Escape);
            _player.StateEvent.RemoveEvent(EventType.OnIdleMotion, Escape);
            _player.StateEvent.RemoveEvent(EventType.OnSkillEnd, Escape);
        }

        public override bool EscapeCondition()
        {
            return escape;
        }

        private void Escape() => escape = true;
        private void Escape(EventParameters e) => Escape();

        public float InterruptTime { get; set; } = 0;

        private EPlayerState[] _interuptableStates;

        public EPlayerState[] InteruptableStates =>
            _interuptableStates ??= new[]
            {
                EPlayerState.Dash,
            };
    }

    /// <summary>
    /// 차징·캐스팅 공통. 자세 모션은 스킬 전략(ChargeSkill/CastingSkill)이 틀고, 여기서는 나갈 때 손을 뗀다.
    /// 차징·캐스팅이 끝났는데 스킬이 다른 상태로 넘기지 않았으면 Finish()로 Idle에 간다.
    /// </summary>
    public abstract class PrepState : EventState
    {
        public override EPlayerState NextState { get => EPlayerState.Idle; set {} }
        private bool escape;

        public override void OnEnter(Player t)
        {
            base.OnEnter(t);
            escape = false;
        }

        public override void OnExit()
        {
            base.OnExit();
            _player.ReleasePrepMotion(_player.CurrentState);
        }

        public void Finish() => escape = true;

        public override bool EscapeCondition()
        {
            return escape;
        }
    }

    public class Charging : PrepState , IInterruptable
    {
        private ActiveSkill skill;
        public override void OnEnter(Player t)
        {
            base.OnEnter(t);

            _player.IsSkill = true;

            _player.Stop();
            skill = _player.curSkill;
            _player.OnChargeStart.Invoke();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if(_player.PressingDir != 0) {
                if(!_player.PhysicTest)
                    _player.ActorMovement.Move(_player.Direction, (100 - skill.chargeMoveDebuff) / 100f);
                else
                    _player.MoveComponent.ForceActorMovement.Move(_player.Direction, (100 - skill.chargeMoveDebuff) / 100f, false, _player.MoveResistFactor, _player.PreattackMoveSpeed);
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            _player.Stop();
            _player.IsSkill = false;
            _player.OnFinalAttack = false;
            _player.OnChargeEnd.Invoke();
        }

        public float InterruptTime { get; set; } = 0;

        private EPlayerState[] _interuptableStates;

        public EPlayerState[] InteruptableStates =>
            _interuptableStates ??= new[]
            {
                EPlayerState.Dash,
            };
    }

    public class Casting : PrepState,IInterruptable
    {
        public override void OnEnter(Player t)
        {
            base.OnEnter(t);

            _player.Stop();
            _player.IsSkill = true;
        }

        public override void OnExit()
        {
            base.OnExit();
            _player.IsSkill = false;
            _player.OnFinalAttack = false;
        }

        public float InterruptTime { get; set; } = 0;

        private EPlayerState[] _interuptableStates;

        public EPlayerState[] InteruptableStates =>
            _interuptableStates ??= new[]
            {
                EPlayerState.Dash,
                EPlayerState.Jump
            };
    }
}
