using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI
{

    public class UI_Popup : UI_Base, IController
    {
        public override void Init()
        {
            base.Init();
            UIManager.SetCanvas(this, UIType.Popup);
        }

        protected override void Activated()
        {
            base.Activated();
            GameManager.UI.RegisterUIController(this);
        }

        public virtual void Control()
        {
            if (InputManager.Pressed(Define.UIKey.Cancel))
            {
                CloseOwn();
            }
        }

        private void OnDestroy()
        {
            if(_activated && !GameManager.IsQuitting)
                GameManager.UI.RemoveController(this);
        }
    }
}