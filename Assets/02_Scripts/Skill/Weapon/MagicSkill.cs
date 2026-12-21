using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors;
using Apis.Actors.Players;
using Apis.Items;
using Apis.Items.AttackItems.Weapons;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;
using EventType = Apis.Utilities.EventType;

namespace Apis.Skills.Weapons
{
    public abstract class MagicSkill : ActiveSkill
    {
        public virtual bool isActive => true;
        
        public int Index => index;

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