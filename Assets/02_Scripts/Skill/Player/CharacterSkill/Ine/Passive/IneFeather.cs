using UnityEngine;
using Apis.SpawnObjects;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.Skills.Players
{
    public class IneFeather : Projectile
    {
        private float speed = 50;
        private float radius = 1;

        [HideInInspector] public CircleAround move;
        
        public override void Init(AttackObjectInfo attackObjectInfo)
        {
            base.Init(attackObjectInfo);
            move = new(_attacker, transform, radius, speed);
        }

        protected override void Update()
        {
            base.Update();
            if (!fired)
            {
                move.Update();
            }
        }
        
        public override void Destroy()
        {
            ParticleSystem hit = GameManager.Factory.Get<ParticleSystem>(FactoryManager.FactoryType.Effect,
                Define.PlayerEffect.IneFeatherHit, transform.position);
            GameManager.Factory.Return(hit.gameObject, hit.main.duration);
            base.Destroy();
        }
    }
}