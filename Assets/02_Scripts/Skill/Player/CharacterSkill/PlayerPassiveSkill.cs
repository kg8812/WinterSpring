using UnityEngine;
using Apis.Actors.Players;
using Apis.Save;
using Apis.Skills.Players.SkillTrees;
using Apis.Utilities.Managers;

namespace Apis.Skills.Players
{
    public abstract class PlayerPassiveSkill : PassiveSkill,IPlayerSkill
    {
        public Player Player => GameManager.instance.Player;
        protected abstract TagManager.SkillTreeTag Tag { get; }
        protected abstract float TagIncrement { get; }

        private PlayerSkillAttachment _attachment;

        public override bool TryUse()
        {
            return base.TryUse();
        }
        
        public static bool IsActivated()
        {
            return DataAccess.TaskData.IsDone(103);
        }
        public override void Init()
        {
            base.Init();
            if (_attachment != null)
            {
                RemoveAttachment(_attachment);
            }
            _attachment = new(Tag,TagIncrement);
            AddAttachment(_attachment);
        }
        // 고유트리 방랑자 적용 함수
        public void Accept(ISkillVisitor visitor,int level)
        {
            visitor.Activate(this, level);
        }
    }
}