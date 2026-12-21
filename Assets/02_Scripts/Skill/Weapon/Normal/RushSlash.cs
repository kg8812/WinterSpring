using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using Apis.Actors.Players;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;

namespace Apis.Skills.Weapons
{
    public class RushSlash : MagicSkill
    {
        // 모션: 1번 칸(돌진)은 끝 신호(EndMotion)까지 유지, 신호가 오면 2번 칸(마무리)을 재생하고 Idle로 (예전: WeaponSkillEnd → 다음 상태)
        protected override void OnMotionFinished(int step) { if (step > 0) base.OnMotionFinished(step); }
        protected override void OnMotionEndSignal(int step) { if (step == 0) PlayMotionStep(1); }

        [TitleGroup("스탯값")] [LabelText("돌진 거리")]
        public float distance;
        [TitleGroup("스탯값")][LabelText("돌진 시간")] public float time;
        [TitleGroup("돌진 공격설정")] public ProjectileInfo rushInfo;
        private ICdActive _cd;
        public override ICdActive CDActive => _cd ??= new StackCd(this);
        protected override CDEnums _cdType => CDEnums.Stack;

        public override bool TryUse()
        {
            return base.TryUse() && !tweener.IsActive();
        }

        protected override ActiveEnums _activeType => ActiveEnums.Instant;

        protected Tween tweener;
        
        public override void Active()
        {
            base.Active();
            foreach (var x in GameManager.instance.Player.attackColliders)
            {
                SetAttackObject(x,rushInfo);
            }

            mover?.ActorMovement.SetGravityToZero();
            tweener = mover?.ActorMovement.DashTemp(time, distance, false).SetAutoKill(true);

            if (tweener != null && hit != null)
            {
                Guid guid = hit.AddInvincibility();

                tweener.onKill += () =>
                {
                    hit?.RemoveInvincibility(guid);
                    EndMotion();
                    mover.ActorMovement.ResetGravity();
                };
            }
        }

        public override void Cancel()
        {
            base.Cancel();
            tweener?.Kill();
        }
    }
}