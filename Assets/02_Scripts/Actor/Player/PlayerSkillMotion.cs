using System.Collections.Generic;
using UnityEngine;
using Apis.Skills;

namespace Apis.Actors.Players
{

    /// <summary>
    /// 스킬 모션 재생 (무기 스킬·캐릭터 스킬 공용). 예전에는 WeaponSkillIndex / PlayerType·ActiveSkillType 진입 조건과 화살표, 끝 트리거로 Animator가 흐름을 정했다.
    /// 여기서는 스킬 에셋에 들어 있는 칸 목록을 재생기(PlayerMotionPlayer)로 틀기만 하고,
    /// "칸이 끝나면 / 끝 신호가 오면 무엇을 할지"는 스킬 클래스(Skill과 그 재정의)가 정한다.
    /// 플레이어마다 하나. 매 프레임 Player.Update에서 Tick한다 (Skill 상태에 들어가지 않는 스킬도 있으므로).
    /// </summary>
    public class PlayerSkillMotion
    {
        // 칸에서 따로 정하지 않았을 때 쓰는 값. 예전 무기 스킬 화살표가 전부 블렌드 0, Exit Time 1이었다.
        public const float DefaultBlendIn = 0f;
        public const float DefaultEndTime = 1f;
        public const float DefaultEndBlend = 0f;
        public const float DefaultCancelBlend = 0.1f;

        private readonly Player _player;
        private readonly PlayerMotionPlayer _motion;

        private Skill _skill;
        private List<PlayerMotionStep> _steps;
        private bool _hideWeapon;
        private bool _finishedReported; // 지금 칸의 "끝남"을 스킬에 이미 알렸는지 (한 칸에 한 번만)

        /// <summary>지금 몇 번째 칸인지 (0부터)</summary>
        public int Step { get; private set; }
        /// <summary>공중 목록으로 재생 중인지</summary>
        public bool IsAir { get; private set; }
        /// <summary>스킬이 끝 신호(EndMotion)를 보낸 적 있는지. 새 스킬을 시작하면 지워진다.</summary>
        public bool EndRequested { get; private set; }
        /// <summary>지금 칸이 끝 판정에 도달했는지</summary>
        public bool StepFinished => _finishedReported;

        public PlayerSkillMotion(Player player)
        {
            _player = player;
            _motion = new PlayerMotionPlayer(player);
        }

        public bool IsPlaying(Skill skill) => _skill != null && _skill == skill && _motion.IsPlaying;
        public int StepCount => _steps?.Count ?? 0;

        /// <summary>스킬 모션을 처음부터 시작한다. 지상/공중 목록 중 하나를 고르고 0번 칸을 튼다.</summary>
        public bool Start(Skill skill, List<PlayerMotionStep> ground, List<PlayerMotionStep> air, bool isAir,
                          bool showWeapon, bool hideWeapon)
        {
            Stop();

            var steps = isAir && air != null && air.Count > 0 ? air : ground;
            if (steps == null || steps.Count == 0)
            {
                Debug.LogWarning($"[스킬 모션] {skill.name}: 모션 칸이 비어 있습니다.");
                return false;
            }

            _skill = skill;
            _steps = steps;
            _hideWeapon = hideWeapon;
            IsAir = isAir && air != null && air.Count > 0;
            EndRequested = false;

            if (showWeapon) _player.TurnOnBoneFollower();

            PlayStep(0);
            return true;
        }

        /// <summary>n번 칸을 튼다.</summary>
        public void PlayStep(int index)
        {
            if (_skill == null || index < 0 || index >= _steps.Count) return;

            var step = _steps[index];
            if (!_motion.HasState(step))
                Debug.LogError($"[스킬 모션] {_skill.name} {index + 1}번 칸: 상태 '{step.state}'가 Animator에 없습니다.");

            Step = index;
            _finishedReported = false;
            _motion.Play(step, step.BlendIn(DefaultBlendIn), step.EndTime(DefaultEndTime));
        }

        /// <summary>지금 칸을 처음부터 다시 (반복 모션).</summary>
        public void Replay()
        {
            if (_skill == null) return;
            _finishedReported = false;
            _motion.Replay();
        }

        /// <summary>스킬 모션을 끝내고 Idle로 돌아간다.</summary>
        public void Finish()
        {
            if (_skill == null) return;
            float blend = _steps[Step].EndBlend(DefaultEndBlend);
            Clear(true);
            _motion.ToIdle(blend);
        }

        /// <summary>다른 상태로 끊길 때. 다음 상태가 자기 모션을 틀면 Idle을 덮지 않는다.</summary>
        public void Cancel(EPlayerState next)
        {
            if (_skill == null) return;
            Clear(true);
            _motion.ToIdleUnless(next, DefaultCancelBlend);
        }

        /// <summary>스킬이 끝 신호를 보냈다고 기록한다. 무엇을 할지는 스킬이 정한다.</summary>
        public void RequestEnd() => EndRequested = true;

        /// <summary>재생 기록만 지운다. Animator와 무기 표시는 건드리지 않는다.</summary>
        public void Stop() => Clear(false);

        /// <summary>매 프레임. 지금 칸이 끝났으면 스킬에 한 번 알리고, 다른 모션이 끼어들었으면 손을 뗀다.</summary>
        public void Tick()
        {
            if (_skill == null) return;

            // 공격 등 다른 쪽이 모션을 틀었으면 더 이상 관여하지 않는다 (무기 표시는 그쪽이 정한다)
            if (_motion.LostControl())
            {
                Stop();
                return;
            }

            if (_finishedReported || !_motion.Reached()) return;

            _finishedReported = true;
            _skill.NotifyMotionFinished(Step);
        }

        private void Clear(bool hideWeapon)
        {
            if (_skill != null && hideWeapon && _hideWeapon) _player.TurnOffBoneFollower();
            _skill = null;
            _steps = null;
            _finishedReported = false;
            _motion.Stop();
        }
    }
}
