using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Utilities.Managers;

namespace Apis.Skills.Players
{
    [CreateAssetMenu(fileName = "BeastGrabSkill", menuName = "Scriptable/Skill/BeastGrabSkill")]

    public class BeastGrabSkill : ActiveSkill
    {
        protected override ActiveEnums _activeType => ActiveEnums.Instant;

        [TitleGroup("스탯값")] [LabelText("사정거리")]
        public float distance;
        
        public override void Active()
        {
            base.Active();
            GameManager.instance.Player.SpawnGrab(0.2f,distance,Atk);
        }
    }
}