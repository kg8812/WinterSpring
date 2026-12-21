using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Apis.UI.TabMenu;
using Apis.Utilities.Managers;

namespace Apis.UI.Screens
{
    public class UI_Shelter : UI_TabMenu
    {
        protected override bool useTabButton => false;
        
        public override void TryActivated(bool force = false)
        {
            base.TryActivated(force);

            UITab_Inventory.PreventMovingOrigin = false;
        }

        public override void TryDeactivated(bool force = false)
        {
            base.TryDeactivated(force);
            UITab_Inventory.PreventMovingOrigin = true;
            GameManager.instance.SaveSlot();
        }

        
        // exit
        public override void CloseOwn()
        {
            FadeManager.instance.Fading(CloseOwnForce);
        }
    }
}