using Sirenix.OdinInspector;
using Sirenix.Utilities;
using Apis.Actors.Players;
using Apis.SpawnObjects.AttackObjects;
using Apis.Utilities.Managers;

namespace Apis.Skills.Weapons
{
    public class ContinuousPunch : MagicSkill
    {
        // 모션: 끝 신호(EndMotion)가 올 때까지 같은 모션 반복, 신호가 오면 Idle로 (예전: 자기 자신으로 가는 화살표 + WeaponSkillEnd)
        protected override void OnMotionFinished(int step) => ReplayMotionStep();
        protected override void OnMotionEndSignal(int step) => FinishMotion();

        [Title("용과같이 스킬")] 
        protected override ActiveEnums _activeType => ActiveEnums.Continuous;

        public override void Active()
        {
            base.Active();
            
            GameManager.instance.Player.attackColliders.ForEach(x =>
            {
                x.Init(attacker,new AtkBase(attacker,Atk));
                x.Init((int)BaseGroggyPower);
            });
        }

        public override void Cancel()
        {
            base.Cancel();
            EndMotion();
        }
    }
}