using System;
using Sirenix.OdinInspector;
using UnityEngine;
using DG.Tweening;
using Apis.Actors;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.Skills.Weapons
{
    public class CounterAttackSkill : MagicSkill
    {
        // 모션: 1번 칸(반격 자세)은 끝 신호(EndMotion)까지 유지. 반격에 성공하면 2번 칸(반격), 시간이 다 되면 Idle로
        // (예전: CounterAtk → Motion 2, WeaponSkillEnd → Exit)
        protected override void OnMotionFinished(int step) { if (step > 0) base.OnMotionFinished(step); }
        protected override void OnMotionEndSignal(int step) { if (step == 0) FinishMotion(); }

        // 지속시간 = 반격 자세 유지 시간이라 대시로 끊으면 반격 판정도 같이 끝나야 한다
        protected override bool CancelableDuringDuration => true;

        protected override ActiveEnums _activeType => ActiveEnums.Instant;
        protected override bool UseAtkRatio => false;

        [InfoBox("플레이어보다 크기를 크게 설정해주세요. (플레이어 크기 0.75,1.5)")]
        [TitleGroup("스탯값")][LabelText("반격 범위 (플레이어 기준 사각형)")] public Vector2 size; 
        [TitleGroup("스탯값")] [LabelText("무적 지속시간")]
        public float invincibilityDuration;

        [TitleGroup("스탯값")] [LabelText("검기 설정")]
        public ProjectileInfo atkInfo;

        [TitleGroup("스탯값")] [LabelText("검기 크기")]
        public float radius;

        [TitleGroup("스탯값")] [LabelText("반사 투사체 정보")]
        public ProjectileInfo projInfo;

        private TriggerEvent counterCollider;
        Guid invincibleGuid1;
        Guid invincibleGuid2;
        
        public override void Init()
        {
            base.Init();

            actionList.Clear();
            actionList.Add(SpawnSlash);
        }

        private Guid guid;
        public override void Active()
        {
            base.Active();
            invincibleGuid1 = hit.AddInvincibility();

            counterCollider = GameManager.Factory.Get<TriggerEvent>(FactoryManager.FactoryType.Normal,
                Define.CommonObjects.TriggerEventCollider, user.Position);
            counterCollider.triggerEnterEvent.RemoveListener(CounterAtk);
            counterCollider.triggerEnterEvent.AddListener(CounterAtk);
            counterCollider.transform.localScale = size;
            if (hit != null)
            {
                guid = hit.AddHitImmunity();
            }
        }

        public override void AfterDuration()
        {
            base.AfterDuration();
            hit.RemoveInvincibility(invincibleGuid1);
            counterCollider.triggerEnterEvent.RemoveListener(CounterAtk);
            GameManager.Factory.Return(counterCollider.gameObject);
            if (hit != null)
            {
                Utils.ActionAfterFrame(() => { hit.RemoveHitImmunity(guid); });
            }

            EndMotion();
        }

        void CounterAtk(Collider2D other)
        {
            if (other.gameObject.CompareTag("EnemyEffect"))
            {
                PlayMotionStep(1); // 반격 모션 (예전: CounterAtk 트리거)
                Cancel();
                invincibleGuid2 = hit.AddInvincibility();
                
                Sequence seq = DOTween.Sequence();
                seq.SetDelay(invincibilityDuration);
                seq.AppendCallback(() =>
                {
                    hit.RemoveInvincibility(invincibleGuid2);
                });
                
                if (other.TryGetComponent(out Projectile proj))
                {
                    Reflect(proj);
                }
            }
        }

        void SpawnSlash()
        {
            AttackObject obj = GameManager.Factory.Get<AttackObject>(FactoryManager.FactoryType.Effect,
                Define.WeaponEffects.MagicSlash, user.Position);
            obj.transform.localScale = Vector3.one * (radius * 2 * (direction != null ? (int)direction.Direction : 1));
            obj.Init(attacker, new AtkBase(attacker, atkInfo.dmg), 1);
            obj.Init(atkInfo);
            obj.Init((int)BaseGroggyPower);
        }

        void Reflect(Projectile proj)
        {
            var target = proj;
            if (target == null)
            {
                Debug.LogWarning("target is null");
                return;
            }

            if (target.gameObject.CompareTag("EnemyEffect"))
            {
                proj.Init(attacker, new AtkItemCalculation(attacker as Actor ,this,projInfo.dmg));
                proj.Init(projInfo);
                proj.Fire();
            }
        }
    }
}