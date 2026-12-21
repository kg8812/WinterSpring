using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Utilities;
using EventType = Apis.Utilities.EventType;

namespace Apis.Actors.Players.States
{

    public class BaseAttackWaiting : EventState
    {
        public override EPlayerState NextState { get => EPlayerState.Stop; set{} }
        private readonly EPlayerState[] afterState = new EPlayerState[] { EPlayerState.Move, EPlayerState.Jump, EPlayerState.Dash, EPlayerState.Heal, EPlayerState.Crouch };

        private bool escapeFlag = false;
        public override bool EscapeCondition()
        {
            return escapeFlag;
        }

        public override void OnEnter(Player t)
        {
            base.OnEnter(t);
            _player.OnAttack = true;

            escapeFlag = false;

            _player.Controller.SetCommandState(ECommandType.Attack);

            _player.CoolDown.StartCd(EPlayerCd.AttackComboDelay, 
                                        () => { 
                                            AddAbleState(EPlayerState.Attack); 
                                        });  

            _player.CoolDown.StartCd(EPlayerCd.AttackAfterDelay,
                                    () => {
                                        foreach(var state in afterState)
                                            AddAbleState(state);
                                    });

            _player.StateEvent.AddEvent(EventType.OnIdleMotion, (e) => escapeFlag = true);
        }

        public override void Update()
        {
            base.Update();

            // 지금 타가 끝났는지 코드가 직접 확인하고, 끝났으면 Idle로 보낸다.
            // 공격 대기 상태는 지금처럼 Idle 도착 신호(OnIdleMotion)를 받고 풀린다.
            _player.AttackMotion.Tick();
        }

        public override void OnExit()
        {
            // 다음 타로 넘어가는 게 아니면 공격 끝 (CurrentState는 이미 다음 상태)
            var next = _player.CurrentState;
            if (next != EPlayerState.Attack)
                _player.AttackMotion.End(PlayerAttackMotion.EndKind.Cancel, next);

            base.OnExit();
            _player.OnAttack = false;
            _player.ExecuteEvent(EventType.OnAttackStateExit,null);
            _player.StateEvent.ExecuteEventOnce(EventType.OnAttackStateExit, null);
            _player.Controller.SetCommandState(ECommandType.None);

            _player.CoolDown.StopCd(EPlayerCd.AttackAfterDelay);
            _player.CoolDown.StopCd(EPlayerCd.AttackComboDelay);
        }
    }
}
