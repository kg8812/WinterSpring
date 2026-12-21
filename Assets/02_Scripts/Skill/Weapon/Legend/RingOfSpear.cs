using System;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors;
using Apis.Buffs;
using Apis.Buffs.SubBuffs;
using Apis.Data;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;
using ValueType = Apis.Utilities.ValueType;

namespace Apis.Skills.Weapons
{
    public class RingOfSpear : MagicSkill
    {
        // 모션: 1번 칸(반격 자세)은 끝 신호(EndMotion)까지 유지. 반격에 성공하면 2번 칸(반격), 시간이 다 되면 Idle로
        // (예전: CounterAtk → Motion 2, WeaponSkillEnd → Exit)
        protected override void OnMotionFinished(int step) { if (step > 0) base.OnMotionFinished(step); }
        protected override void OnMotionEndSignal(int step) { if (step == 0) FinishMotion(); }

        // 지속시간 = 반격 자세 유지 시간이라 대시로 끊으면 반격 판정도 같이 끝나야 한다
        protected override bool CancelableDuringDuration => true;

        protected override bool UseAtkRatio => false;
        private Buff buff;
        protected override ActiveEnums _activeType => ActiveEnums.Instant;

        [InfoBox("플레이어보다 크기를 크게 설정해주세요. (플레이어 크기 0.75,1.5)")]
        [TitleGroup("스탯값")][LabelText("반격 범위 (플레이어 기준 사각형)")] public Vector2 size; 
        [TitleGroup("스탯값")] [LabelText("무적 지속시간")] public float invincibilityDuration;
        [TitleGroup("스탯값")][LabelText("검기 설정")] public ProjectileInfo atkInfo;
        [PropertyOrder(2)][TitleGroup("스탯값")][LabelText("검기 크기")] public float radius;
        [PropertyOrder(2)][TitleGroup("스탯값")][LabelText("스택당 데미지 증가량")] public float amount;
        [PropertyOrder(2)][TitleGroup("스탯값")][LabelText("최대 스택")] public int _maxStack;
        [PropertyOrder(2)][TitleGroup("스탯값")][LabelText("스턴 지속시간")] public int stunDuration;
        
        
        private TriggerEvent counterCollider;
        Guid invincibleGuid1;
        Guid invincibleGuid2;
        private Guid hitGuid;
        
        public override void Init()
        {
            base.Init();
            
            actionList.Clear();
            actionList.Add(SpawnSlash);
        }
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
                hitGuid = hit.AddHitImmunity();
            }

            if (buff == null)
            {
                BuffDataType data = new(SubBuffType.Debuff_DmgReduce)
                {
                    buffPower = new []{amount}, buffCategory = 1, buffDuration = 0,
                    buffDispellType = 2, buffMaxStack = _maxStack, stackDecrease = 0, valueType = ValueType.Value,
                    showIcon = false
                };

                buff = new(data, eventUser);
            }
        }

        public override void AfterDuration()
        {
            base.AfterDuration();

            counterCollider.triggerEnterEvent.RemoveListener(CounterAtk);
            GameManager.Factory.Return(counterCollider.gameObject);
            hit.RemoveInvincibility(invincibleGuid1);
            
            if (hit != null)
            {
                Utils.ActionAfterFrame(() => { hit.RemoveHitImmunity(hitGuid); });
            }

            EndMotion();
        }
        
        void CounterAtk(Collider2D other)
        {
            if (other.gameObject.CompareTag("EnemyEffect"))
            {
                invincibleGuid2 = hit.AddInvincibility();
                PlayMotionStep(1); // 반격 모션 (예전: CounterAtk 트리거)
                Cancel();
                Sequence seq = DOTween.Sequence();
                seq.SetDelay(invincibilityDuration);
                seq.AppendCallback(() =>
                {
                    hit.RemoveInvincibility(invincibleGuid2);
                });
            }
        }

        void SpawnSlash()
        {
            AttackObject obj = GameManager.Factory.Get<AttackObject>(FactoryManager.FactoryType.Effect,
                Define.WeaponEffects.MagicSlash, user.Position);
            obj.transform.localScale = Vector3.one * (radius * 2 * (direction != null ? (int)direction.Direction : 1));
            obj.Init(attacker,new AtkBase(attacker,atkInfo.dmg),1);
            obj.Init(atkInfo);
            obj.Init((int)(BaseGroggyPower));
            obj.AddEventUntilInitOrDestroy(AddBuff);
        }

        void AddBuff(EventParameters parameters)
        {
            if (parameters?.target is Actor target)
            {
                for (int i = 0; i < _maxStack; i++)
                {
                    buff.AddSubBuff(target, null);
                }
                target.SubBuffManager.AddCC(eventUser,SubBuffType.Debuff_Stun,stunDuration);
            }
        }
    }
}