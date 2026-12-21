using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Actors.Players.States;

namespace Apis.Actors.Monsters.Bosses
{
    public interface IBossAttackPattern
    {
        public void OnPatternEnter();
        public void Attack(int index);
        public void SetCollider(int index);
        public void End();
        public void Cancel();
    }
}