using System.Collections;
using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Actors.Monsters
{
    [CreateAssetMenu(fileName = "New MAS_ActiveAllProjectile", menuName = "Scriptable/Monster/Attack/MAS_ActiveAllProjectile")]
    [System.Serializable]
    public class MAS_ActiveAllProjectile: MonsterAction
    {
        public TimeType timeType;
        public float delayTime;
        private float realDelayTime;

        private Coroutine myCrt;
        
        public override void Action(CommonMonster2 monster)
        {
            // Debug.Log("all projectile action");
            realDelayTime = global::Apis.Utilities.Utils.CalculateDurationWithAtkSpeed(monster, delayTime);
            base.Action(monster);
            switch (timeType)
            {
                case TimeType.Immediately:
                    foreach (var proj in _cM.Projectiles)
                    {
                        proj.Fire();
                    }
                    break;
                case TimeType.Periodically:
                    myCrt = GameManager.instance.StartCoroutineWrapper(FireProjectilesPeriodically());
                    break;
            }
        }

        public override void Update()
        {
            
        }

        public override void FixedUpdate()
        {
            
        }

        public override void OnCancel()
        {
            if (myCrt != null)
            {
                GameManager.instance.StopCoroutineWrapper(myCrt);
            }
        }

        private IEnumerator FireProjectilesPeriodically()
        {
            foreach (var proj in _cM.Projectiles)
            {
                proj.Fire();
                yield return new WaitForSeconds(realDelayTime);
            }
        }
    }
}