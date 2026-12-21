using Apis.Actors.Players;
using Apis.Utilities.Managers;
namespace Apis.Stages.ItemDrops
{
    public class HpGerm: Germ
    {
        public override void InvokeInteraction()
        {
            base.InvokeInteraction();
            GameManager.instance.Player.CurHp += Amount;
        }
    }
}