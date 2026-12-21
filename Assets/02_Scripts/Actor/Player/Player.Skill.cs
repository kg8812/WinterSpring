using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors.Players.States;
using Apis.BehaviourTreeTool;
using Apis.Skills;
using Apis.SpawnObjects.AttackObjects;
using Apis.UI.Hud;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.Actors.Players
{

    public partial class Player : IActiveSkillUser , IPassiveSkillUser
    {
        private Grab grab;
        ActiveSkill activeSkill;
        PassiveSkill passiveSkill;

        public ActiveSkill curSkill { get; set; }

        #region 차징·캐스팅 자세

        // 예전: Charge/Casting 트리거 + ChargingType으로 Animator 화살표가 자세를 고르고, ChargeEnd 트리거로 Idle에 갔다.
        // 이제 스킬에 적힌 칸(chargeMotion/castMotion)을 직접 틀고, Charging/Casting 상태에서 나갈 때 손을 뗀다.
        // 무기 스킬·캐릭터 스킬 모두 쓰므로 무기 스킬 전용인 SkillMotion과 따로 둔다.
        public const float PrepDefaultBlendIn = 0f;   // 예전 AnyState → Charging/Casting 화살표
        public const float PrepDefaultEndBlend = 0.1f; // 예전 ChargeEnd → Idle 화살표

        private PlayerMotionPlayer _prepMotion;
        private PlayerMotionPlayer PrepMotion => _prepMotion ??= new PlayerMotionPlayer(this);

        /// <summary>차징·캐스팅 자세를 튼다. 칸이 비어 있으면 지금 모션을 그대로 둔다.</summary>
        public void PlayPrepMotion(PlayerMotionStep step, string skillName)
        {
            if (step == null || string.IsNullOrEmpty(step.state))
            {
                Debug.LogWarning($"[차징·캐스팅 모션] {skillName}: 모션 칸이 비어 있습니다.");
                return;
            }
            if (!PrepMotion.HasState(step))
                Debug.LogError($"[차징·캐스팅 모션] {skillName}: 상태 '{step.state}'가 Animator에 없습니다.");

            // 자세는 클립 끝 프레임에서 멈춰 있으면 되므로 끝 판정은 쓰지 않는다
            PrepMotion.Play(step, step.BlendIn(PrepDefaultBlendIn), 1f);
            TurnOnBoneFollower(); // 예전: 자세 상태마다 붙어 있던 CallEvent
        }

        /// <summary>
        /// Charging/Casting 상태에서 나갈 때. 다음 상태가 자기 모션을 틀면(Skill, 대시, 점프, 피격 등) 손만 떼고,
        /// 아니면 Idle로 블렌드한다.
        /// </summary>
        public void ReleasePrepMotion(EPlayerState next)
        {
            var step = PrepMotion.Current;
            if (step == null) return;
            PrepMotion.ToIdleUnless(next, step.EndBlend(PrepDefaultEndBlend));
        }

        /// <summary>
        /// 차징·캐스팅이 끝났다고 상태에 알린다 (완료·취소 모두).
        /// 그 사이 스킬이나 대시 등이 다른 상태로 넘겼으면 아무 일도 없고, 아직 Charging/Casting이면 다음 업데이트에 Idle로 간다.
        /// </summary>
        public void FinishPrepState()
        {
            if (_playerStateMachine.CurrentState is PrepState state) state.Finish();
        }

        #endregion

        public ActiveSkill ActiveSkill => activeSkill;

        private List<SkillAttachment> _activeAttachments;
        public List<SkillAttachment> ActiveAttachments => _activeAttachments ??= new();

        public PassiveSkill PassiveSkill => passiveSkill;

    
        Action<ActiveSkill> _onActiveSkillChange;
        Action<PassiveSkill> _onPassiveSkillChange;
    
        public event Action<ActiveSkill> OnActiveSkillChange
        {
            add
            {
                _onActiveSkillChange -= value;
                _onActiveSkillChange += value;
            }
            remove => _onActiveSkillChange -= value;
        }

        public event Action<PassiveSkill> OnPassiveSkillChange
        {
            add
            {
                _onPassiveSkillChange -= value;
                _onPassiveSkillChange += value;
            }
            remove => _onPassiveSkillChange -= value;
        }
        public void SpawnGrab(float moveTime, float distance, float dmg)
        {
            grab = GameManager.Factory.Get<Grab>(FactoryManager.FactoryType.AttackObject,
                Define.PlayerSkillObjects.ViichanGrab, Position);
            grab.Init(this,new FixedAmount(dmg));
            grab.MoveToPos(Position + Vector3.right * ((int)Direction * distance),moveTime,null);
        }

        public void PullGrab(float time)
        {
            grab?.MoveToPos(Position + Vector3.right * ((int)Direction * 0.5f),time, x =>
            {
                x.Destroy();
            });
        }

        private ActiveSkill _baseActiveSkill;
        private PassiveSkill _basePassiveSkill;
    
        public void ChangeActiveSkill(ActiveSkill active)
        {
            if (active == activeSkill) return;
        
            activeSkill?.UnEquip();
            activeSkill = active;
            activeSkill?.Equip(this);
            SetMainSkillIcon();
            _onActiveSkillChange?.Invoke(active);
        }

        public void ResetActiveSkill()
        {
            if (activeSkill == _baseActiveSkill) return;
        
            activeSkill?.UnEquip();
            activeSkill = _baseActiveSkill;
            activeSkill?.Equip(this);
            SetMainSkillIcon();
            _onActiveSkillChange?.Invoke(activeSkill);
        }

        public void ChangePassiveSkill(PassiveSkill passive)
        {
            if (passiveSkill == passive) return;
        
            passiveSkill?.UnEquip();
            passiveSkill = passive;
            passiveSkill?.Equip(this);
            _onPassiveSkillChange?.Invoke(passive);
        }

        public void ResetPassiveSkill()
        {
            if (passiveSkill == _basePassiveSkill) return;
        
            passiveSkill?.UnEquip();
            passiveSkill = _basePassiveSkill;
            passiveSkill?.Equip(this);
            _onPassiveSkillChange?.Invoke(passiveSkill);
        }
        void SetMainSkillIcon()
        {
            var icon = UI_MainHud.Instance.mainSkillIcon;
            if (activeSkill == null)
            {
                icon.WhenItemIsNull();
            }
            else
            {
                icon.WhenItemIsSet();
                icon.SetIcon(ActiveSkill.SkillImage);
            }
        }
    }
}
