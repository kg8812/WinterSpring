using System.Collections.Generic;
using UI;
using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

namespace Apis
{
    public abstract class MagicSkill : ActiveSkill
    {
        public virtual bool isActive => true;
        
        public int Index => index;

        #region 모션 (값)

        // 예전: PlayerAnimator의 WeaponSkill 상태 머신에서 WeaponSkillIndex == index로 들어가던 묶음.
        // 이제 스킬이 자기 모션 칸 목록을 직접 들고 있다. 흐름(칸이 끝나면/끝 신호가 오면)은 아래 virtual 함수가 정한다.
        [ShowIf("isMotion")] [TabGroup("사용 관련/설정", "모션")]
        [LabelText("지상 모션"), Tooltip("위에서부터 1번 칸, 2번 칸, ... 기본 흐름: 칸이 끝나면 다음 칸, 마지막 칸이 끝나면 Idle.")]
        [ListDrawerSettings(ListElementLabelName = nameof(PlayerMotionStep.Label))]
        [SerializeField] protected List<PlayerMotionStep> groundMotion = new();

        [ShowIf("isMotion")] [TabGroup("사용 관련/설정", "모션")]
        [LabelText("공중 모션"), Tooltip("공중에서 쓸 때의 칸 목록. 비워 두면 공중에서도 지상 모션을 쓴다.")]
        [ListDrawerSettings(ListElementLabelName = nameof(PlayerMotionStep.Label))]
        [SerializeField] protected List<PlayerMotionStep> airMotion = new();

        [ShowIf("isMotion")] [TabGroup("사용 관련/설정", "모션")]
        [LabelText("시작할 때 무기 보이기"), Tooltip("스킬 모션을 시작할 때 무기를 손에 보이게 한다 (BoneFollower).")]
        [SerializeField] protected bool showWeaponOnStart;

        [ShowIf("isMotion")] [TabGroup("사용 관련/설정", "모션")]
        [LabelText("끝날 때 무기 숨기기"), Tooltip("스킬 모션이 끝나거나 대시 등으로 끊기면 무기를 숨긴다.")]
        [SerializeField] protected bool hideWeaponOnEnd;

        #endregion

        #region 모션 (흐름) - 스킬마다 재정의

        private PlayerSkillMotion Motion => (user as Player)?.SkillMotion;

        /// <summary>지금 몇 번째 칸인지 (0부터)</summary>
        protected int MotionStep => Motion?.Step ?? 0;
        /// <summary>공중 모션 목록으로 재생 중인지</summary>
        protected bool MotionInAir => Motion?.IsAir ?? false;
        /// <summary>이번 사용 중에 끝 신호(EndMotion)가 온 적 있는지</summary>
        protected bool MotionEndRequested => Motion?.EndRequested ?? false;
        /// <summary>지금 칸이 끝 판정에 도달했는지</summary>
        protected bool MotionStepFinished => Motion?.StepFinished ?? false;

        /// <summary>스킬 모션 시작. 기본: 지상/공중 목록의 1번 칸부터.</summary>
        protected override void PlayMotion()
        {
            if (user is not Player player)
            {
                base.PlayMotion();
                return;
            }

            bool isAir = mover != null && !mover.ActorMovement.IsStick;
            player.SkillMotion.Start(this, groundMotion, airMotion, isAir, showWeaponOnStart, hideWeaponOnEnd);
        }

        /// <summary>
        /// 칸이 끝 판정에 도달했을 때 (한 칸에 한 번). 기본: 다음 칸이 있으면 다음 칸, 없으면 Idle로.
        /// 재정의 예: 아무것도 안 하면 마지막 자세로 대기, PlayMotionStep(step)을 부르면 반복.
        /// </summary>
        protected virtual void OnMotionFinished(int step)
        {
            if (step + 1 < (Motion?.StepCount ?? 0)) PlayMotionStep(step + 1);
            else FinishMotion();
        }

        /// <summary>
        /// 스킬 코드가 EndMotion()으로 끝 신호를 보냈을 때 (모션 재생 중일 때만).
        /// 기본: 무시하고 모션을 끝까지 재생한다 (예전에도 WeaponSkillEnd 화살표가 없는 모션은 신호와 상관없이 끝까지 재생됐다).
        /// 재정의 예: FinishMotion()으로 바로 끝내기, PlayMotionStep(1)로 다음 동작.
        /// </summary>
        protected virtual void OnMotionEndSignal(int step) { }

        /// <summary>n번 칸(0부터)을 튼다.</summary>
        protected void PlayMotionStep(int step) => Motion?.PlayStep(step);
        /// <summary>지금 칸을 처음부터 다시 튼다.</summary>
        protected void ReplayMotionStep() => Motion?.Replay();
        /// <summary>스킬 모션을 끝내고 Idle로.</summary>
        protected void FinishMotion() => Motion?.Finish();

        // PlayerSkillMotion이 칸 끝을 알릴 때 부른다
        public void NotifyMotionFinished(int step) => OnMotionFinished(step);

        #endregion

        public override bool Use()
        {
            if (!base.Use()) return false;

            eventUser?.EventManager.ExecuteEvent(EventType.OnWeaponSkillUse,
                new EventParameters(GameManager.instance.Player)
                {
                    skillData = new() { usedSkill = this }
                });

            return true;
        }

        protected Weapon _weapon;

        public virtual void Init(Weapon weapon)
        {
            Init();
            _weapon = weapon;
            Item = weapon;
        }

        // 스킬 코드가 "끝"이라고 알릴 때. 예전에는 WeaponSkillEnd 트리거였다.
        public override void EndMotion()
        {
            base.EndMotion();
            if (!isMotion || Motion == null || !Motion.IsPlaying(this)) return;

            Motion.RequestEnd();
            OnMotionEndSignal(Motion.Step);
        }

        public override void Decorate()
        {
            base.Decorate();
            weaponSkillUser?.WeaponSkillAttachments?.ForEach(x => stats = new SkillDecorator(stats, x));
        }

        protected void SetAttackObject(AttackObject obj, ProjectileInfo info,float duration = 0)
        {
            obj.Init(attacker,new AtkItemCalculation(attacker as Actor, this,info.dmg ),duration);
            obj.Init(info);
            obj.Init((int)BaseGroggyPower);
        }
    }
}