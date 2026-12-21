using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Actors.Players.States;

namespace Apis.Skills.Players
{
    [CreateAssetMenu(fileName = "PokdoAttack", menuName = "Scriptable/Skill/Jururu/PokdoAttack")]
    public class PokdoAttackSkill : ActiveSkill
    {
        private PokdoStand stand;
        protected override ActiveEnums _activeType => ActiveEnums.Instant;

        // 연타: 1타(0번 칸) 재생 중에 다시 쓰면 2타(1번 칸), 그 밖에는 1타부터
        protected override void PlayMotion()
        {
            if (MotionPlaying && MotionStep == 0 && (Motion?.StepCount ?? 0) > 1)
                PlayMotionStep(1);
            else
                base.PlayMotion();
        }

        // 한 타가 끝나면 다음 타로 넘어가지 않고 Idle로 (다음 타는 다시 써야 나온다)
        protected override void OnMotionFinished(int step) => FinishMotion();

        public override void Active()
        {
            base.Active();
        }
        
        public override bool TryUse()
        {
            return base.TryUse() && (stand.GetState() == PokdoStand.PokdoState.Attack ||
                   stand.GetState() == PokdoStand.PokdoState.Idle);
        }

        public void Init(PokdoStand stand)
        {
            this.stand = stand;
            
        }

        public override void Init()
        {
            base.Init();
            actionList.Clear();
            actionList.Add(DoAttackCommand);
        }

        void DoAttackCommand()
        {
            stand.AttackCommand();
        }
    }
}