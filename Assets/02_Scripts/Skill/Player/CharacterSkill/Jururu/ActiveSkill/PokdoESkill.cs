using UnityEngine;
using Apis.Actors.Players;
using Apis.Actors.Players.States;
using Apis.Utilities.Managers;

namespace Apis.Skills.Players
{
    [CreateAssetMenu(fileName = "PokdoESkill",menuName = "Scriptable/Skill/PokdoESkill")]
    public class PokdoESkill : ActiveSkill
    {
        protected override ActiveEnums _activeType => ActiveEnums.Instant;

        [HideInInspector] public PokdoStand pokdo;

        public override bool TryUse()
        {
            return base.TryUse() && pokdo != null && (pokdo.GetState() == PokdoStand.PokdoState.Idle || pokdo.GetState() == PokdoStand.PokdoState.Attack);
        }

        public override void Active()
        {
            base.Active();

            if (pokdo == null) return;
            pokdo.UseESkill();
            GameManager.instance.Player.ApplyPlayerPreset();
        }
    }
}