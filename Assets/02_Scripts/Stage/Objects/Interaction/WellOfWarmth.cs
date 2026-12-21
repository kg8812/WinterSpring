using Apis.Actors.Players;
using Apis.Save;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{

    public class WellOfWarmth : SingleUseInteraction
    {

        bool Check()
        {
            return DataAccess.LobbyData.IsOpen(401);
        }
        private void Start()
        {
            InteractCheckEvent += Check;
        }

        public override void OnInteract()
        {
            if (GameManager.instance.Player.CurrentPotionCapacity < GameManager.instance.Player.MaxPotionCapacity)
            {
                GameManager.instance.Player.increasePotionCapacity(GameManager.Save.currentSlotData.GrowthSaveData.ObjectData.wellOfWarmthCount);
                base.OnInteract();
            }
        }
    }
}
