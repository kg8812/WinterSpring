using System.Collections.Generic;
using UnityEngine;
using Apis.Actors.Players.States;
using Apis.Utilities;

namespace Apis.Actors.Players
{

    /// <summary>
    /// 플레이어 모션 재생기. Animator 상태를 CrossFade로 틀고, 끝 판정과 Idle 복귀를 맡는다.
    /// 무엇을 언제 틀지는 쓰는 쪽(공격: PlayerAttackMotion, 스킬)이 정한다.
    /// 쓰는 쪽마다 하나씩 가지므로 서로의 재생 상태가 섞이지 않는다.
    /// </summary>
    public class PlayerMotionPlayer
    {
        private static readonly int IdleHash = Animator.StringToHash("Base Layer.Idle");

        // 들어가면서 자기 트리거나 Play로 모션을 바꾸는 상태. 이쪽으로 끊길 때는 Idle로 넘기지 않는다.
        private static readonly HashSet<EPlayerState> SelfAnimatedStates = new()
        {
            EPlayerState.Jump, EPlayerState.Dash, EPlayerState.Heal, EPlayerState.Damaged, EPlayerState.Dead,
            EPlayerState.KnockBack, EPlayerState.Interact, EPlayerState.CutScene, EPlayerState.Skill,
            EPlayerState.Climb, EPlayerState.Charging, EPlayerState.Casting,
        };

        private readonly Player _player;
        private float _endTime;
        private bool _seenStart; // CrossFade가 반영된 뒤 진행도가 끝 판정값보다 작은 걸 한 번 봤는지

        /// <summary>지금 재생 중인 칸. 없으면 null.</summary>
        public PlayerMotionStep Current { get; private set; }
        public bool IsPlaying => Current != null;

        public PlayerMotionPlayer(Player player)
        {
            _player = player;
        }

        private Animator Animator => _player.animator;

        /// <summary>칸을 재생한다. Animator 화살표 없이 지금 모션에서 바로 넘어간다 (다음 Animator 업데이트에 반영).</summary>
        public void Play(PlayerMotionStep step, float blendIn, float endTime)
        {
            Animator.CrossFadeInFixedTime(step.Hash, blendIn, 0);
            Current = step;
            _endTime = endTime;
            _seenStart = false;
        }

        /// <summary>지금 칸을 처음부터 다시 (예전: 자기 자신으로 가는 Exit Time 화살표).</summary>
        public void Replay()
        {
            if (Current == null) return;
            Animator.Play(Current.Hash, 0, 0f);
            _seenStart = false;
        }

        /// <summary>지금 칸의 진행도가 끝 판정값에 도달했는지. 블렌드 중이거나 CrossFade가 아직 반영 안 됐으면 false.</summary>
        public bool Reached()
        {
            if (Current == null || !Animator.isActiveAndEnabled || Animator.IsInTransition(0)) return false;

            var info = Animator.GetCurrentAnimatorStateInfo(0);
            if (info.fullPathHash != Current.Hash) return false;

            // 이전 재생의 끝 프레임을 잘못 읽지 않도록, 시작 부분을 한 번 본 뒤부터 판정
            if (!_seenStart)
            {
                if (info.normalizedTime < _endTime) _seenStart = true;
                return false;
            }

            return info.normalizedTime >= _endTime;
        }

        /// <summary>
        /// 지금 칸이 한 번 제대로 재생된 뒤, Animator가 블렌드 없이 다른 상태에 있으면 true.
        /// 다른 쪽(공격 등)이 모션을 틀어서 이 재생이 밀려났다는 뜻이다.
        /// </summary>
        public bool LostControl()
        {
            if (Current == null || !_seenStart || !Animator.isActiveAndEnabled || Animator.IsInTransition(0)) return false;
            return Animator.GetCurrentAnimatorStateInfo(0).fullPathHash != Current.Hash;
        }

        /// <summary>Idle로 블렌드하며 돌아간다.</summary>
        public void ToIdle(float blend)
        {
            Current = null;
            Animator.CrossFadeInFixedTime(IdleHash, blend, 0);
        }

        /// <summary>다른 상태로 끊길 때. 다음 상태가 자기 모션을 직접 틀면 Idle을 덮어쓰지 않는다.</summary>
        public void ToIdleUnless(EPlayerState next, float blend)
        {
            if (PlaysOwnMotion(next)) Stop();
            else ToIdle(blend);
        }

        /// <summary>블렌드 없이 즉시 Idle.</summary>
        public void IdleNow()
        {
            Current = null;
            Animator.Play(IdleHash, 0, 0f);
        }

        /// <summary>재생 기록만 지우고 Animator는 건드리지 않는다.</summary>
        public void Stop() => Current = null;

        public static bool PlaysOwnMotion(EPlayerState state) => SelfAnimatedStates.Contains(state);

        public bool HasState(PlayerMotionStep step) => Animator.HasState(0, step.Hash);
    }
}
