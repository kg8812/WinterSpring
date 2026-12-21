using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using Apis.Actors;
using Apis.Actors.Monsters;
using Apis.Actors.Players;
using Apis.Actors.Players.States;
using Apis.Buffs.SubBuffs;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;
using Skill = Apis.Skills.Skill;

namespace Apis.Skills.Players.SkillTrees
{
    public class LilpaTree1A : SkillTree
    {
        [FormerlySerializedAs("distance")] [LabelText("상호작용 반경")] public int radius;
        [LabelText("데미지(%)")] public float dmg;
        [LabelText("지속시간")] public float duration;
        [LabelText("이펙트 반경")] public float effectRadius;
        [LabelText("접근 거리")] public float distance;
        [LabelText("처형 모션"), Tooltip("처형할 때 재생할 칸. 끝까지 재생되면 Idle로 돌아간다.")]
        [SerializeField] private PlayerMotionStep executionMotion = new();
        
        private LilpaPassiveSkill skill;
        private Player player;
        [HideInInspector] public IOnHit target;
        private LilpaQuietusComponent component;
        
        public override void Activate(PlayerPassiveSkill passive, int level)
        {
            base.Activate(passive,level);
            skill = passive as LilpaPassiveSkill;

            if (skill == null) return;
            
            Monster.MakeInteractable(radius);
            player = skill.Player;
            Monster.CheckInteractable -= CheckInteractable;
            Monster.CheckInteractable += CheckInteractable;
            Monster.InteractEvent.RemoveListener(Execution);
            Monster.InteractEvent.AddListener(Execution);
            component = player.Mecanim.gameObject.GetOrAddComponent<LilpaQuietusComponent>();
            component.Init(this,player);
            target = null;
        }

        public override void DeActivate()
        {
            base.DeActivate();
            Monster.RemoveInteractable();
            Monster.CheckInteractable -= CheckInteractable;
            Monster.InteractEvent.RemoveListener(Execution);
            Destroy(component);
            target = null;
        }

        bool CheckInteractable(Monster monster)
        {
            return monster.SubBuffCount(SubBuffType.HunterStack) >= 5;
        }

        void Execution(Monster monster)
        {
            if (!player.AbleAttack)
            {
                return;
            }

            target = monster;
            Guid guid = player.AddInvincibility();
            player.ControlOff();
            EActorDirection dir = player.transform.position.x > monster.transform.position.x
                ? EActorDirection.Left
                : EActorDirection.Right;
            player.SetDirection(dir);
            player.transform.position = monster.transform.position + Vector3.left * (distance * (int)dir);
            player.Rb.gravityScale = 0;
            Sequence seq = DOTween.Sequence();
            Guid pauseGuid = GameManager.instance.RegisterPause();
            // 예전: PlayerSkillInit 트리거 → CharacterSkill.Lilpa, 들어갈 때 PlayerStateBehaviour가 Skill 상태로 바꿨다
            player.SetState(EPlayerState.Skill);
            player.SkillMotion.Start(skill, new List<PlayerMotionStep> { executionMotion }, null, false, false, false);
            
            player.animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            
            seq.SetUpdate(true);
            seq.AppendInterval(duration);
            seq.onUpdate += () =>
            {
                player.Mecanim.Update(0f);
            };
            seq.AppendCallback(() =>
            {
                player.ControlOn();
                player.ActorMovement.ResetGravity();
                
                EventParameters temp = new EventParameters(player, monster)
                {
                    atkData = new(){
                    atkStrategy =  new AtkItemCalculation(skill.user as Actor, skill,dmg + player.CritDmg),
                    attackType = Define.AttackType.Extra
                    }
                };
                player.Attack(temp);
                player.RemoveInvincibility(guid);
                player.animator.updateMode = AnimatorUpdateMode.Fixed;
                GameManager.instance.RemovePause(pauseGuid);
                
                skill.Heal(new EventParameters(player,monster));
                monster.RemoveType(SubBuffType.HunterStack);
                target = null;
            });
        }
    }
}