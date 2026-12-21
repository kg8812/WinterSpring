using UnityEngine;
using Apis.Actors.Monsters.Bosses;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.SpawnObjects.AttackObjects
{

    public class JururuFlameBall : Projectile
    {
        protected BossMonster boss;

        protected virtual string disEffect => Define.JururuBossEffect.Get(Define.JururuBossEffect.EffectType.JururuAttack3Dis);

        public override void Init(AttackObjectInfo atkObjectInfo)
        {
            base.Init(atkObjectInfo);
            boss = _attacker as BossMonster;
            hitEffect = Define.JururuBossEffect.Get(Define.JururuBossEffect.EffectType.JururuAttack3Hit);
        }

        public override void Destroy()
        {
            var effect = GameManager.Factory.Get<ParticleSystem>(FactoryManager.FactoryType.Effect,
                disEffect, transform.position);
        
            GameManager.Factory.Return(effect.gameObject, effect.main.duration);
            base.Destroy();
        }
    }
}
