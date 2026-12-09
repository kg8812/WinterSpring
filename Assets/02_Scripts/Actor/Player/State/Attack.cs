using System.Collections;
using System.Collections.Generic;
using Apis;
using UnityEngine;

namespace PlayerState {
    public class Attack : EventState, IAnimate
    {
        public override EPlayerState NextState { get => _player.onAir ? EPlayerState.AirAttackWaiting : EPlayerState.AttackWaiting; set {} }

        private bool escapeFlag;    
        public override void OnEnter(Player t)
        {
            escapeFlag = false;

            base.OnEnter(t);

            _player.OnAttack = true;

            _player.SetGravity(0);

            _player.Stop();

            // TODO: AttackEvent 작업 완료 후 삭제
            // if(_player.PressingDir != 0)
            //     _player.Step(_player.Direction);
            
            _player.ExecuteEvent(EventType.OnAttackStateEnter,null);

            _player.Attack();

            _player.StateEvent.ExecuteEventOnce(EventType.OnAttackStateEnter, null);

            _player.StateEvent.AddEvent(EventType.OnAttackSuccess, Escape);

            _player.StateEvent.AddEvent(EventType.OnIdleMotion, Cancel);

            _player.StateEvent.AddEvent(EventType.OnEventState, Cancel);

            _player.Controller.SetCommandState(Command.ECommandType.Attack);

        }

        public override void OnExit()
        {
            base.OnExit();

            // 공격 대기로 넘어가는 게 아니면 공격 끝 (CurrentState는 이미 다음 상태)
            var next = _player.CurrentState;
            if (next is not (EPlayerState.AttackWaiting or EPlayerState.AirAttackWaiting or EPlayerState.Attack))
                _player.AttackMotion.End(PlayerAttackMotion.EndKind.Cancel, next);

            _player.StateEvent.RemoveEvent(EventType.OnAttackSuccess, Escape);

            _player.StateEvent.RemoveEvent(EventType.OnIdleMotion, Cancel);

            _player.StateEvent.RemoveEvent(EventType.OnEventState, Cancel);

            _player.OnAttack = false;

            _player.Controller.SetCommandState(Command.ECommandType.None);
        }
        public override bool EscapeCondition()
        {
            return escapeFlag;
        }

        private void Escape(EventParameters e) => escapeFlag = true;

        private void Cancel(EventParameters e){
            var currentState  =_player.GetState();
            Debug.Log("Cancel");
            if(currentState == EPlayerState.AirAttackWaiting || currentState == EPlayerState.AttackWaiting) return;

            _player.SetState(EPlayerState.Stop);

            _player.ResetGravity();
        } 

        public void OnEnterAnimate()
        {
            if(_player.PressingDir != 0)
            {
                _player.AnimController.ActivateLeg();
            }
            else
            {
                _player.AnimController.DeactivateLeg();
            }

            // 공격 모션 표의 다음 칸을 재생 (예전: AttackInit 신호 → Animator 진입 조건·화살표)
            _player.AttackMotion.PlayNext();
        }

        public void OnExitAnimate()
        {
        }
    }
}
