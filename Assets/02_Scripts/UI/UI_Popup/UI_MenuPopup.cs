using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Apis.UI.Elements;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.Popups
{
    public class UI_MenuPopup : UI_Popup
    {
        private enum Buttons
        {
            SettingBtn,TipBtn,TitleBtn
        }

        [SerializeField] private FocusParent focusParent;

        private Guid _pauseGuid;

        public override void Init()
        {
            base.Init();
            Bind<UIAsset_Button>(typeof(Buttons));

            Get<UIAsset_Button>((int)Buttons.SettingBtn).OnClick.AddListener(() =>
            {
                GameManager.UI.CreateUI("UI_Setting", UIType.Popup);
            });
            Get<UIAsset_Button>((int)Buttons.TipBtn).OnClick.AddListener(() =>
            {
                CloseOwn();
                GameManager.UI.CreateUI("UI_TipList", UIType.Scene);
            });
            Get<UIAsset_Button>((int)Buttons.TitleBtn).OnClick.AddListener(() =>
            {
                string str = LanguageManager.Str(10131110);
                SystemManager.SystemCheck(str, (isYes) =>
                {
                    if (isYes)
                    {
                        FadeManager.instance.fadeIn.AddListener(CloseOwn);
                        GameManager.Scene.SceneLoad(Define.SceneNames.TitleSceneName);
                        GameManager.Sound.StopAllSounds();
                    }
                });
            });
            
            focusParent.InitCheck();
        }

        public override void TryActivated(bool force = false)
        {
            focusParent.FocusReset();
            base.TryActivated(force);
        }

        protected override void Activated()
        {
            base.Activated();
            _pauseGuid = GameManager.instance.RegisterPause();
        }

        protected override void Deactivated()
        {
            base.Deactivated();
            GameManager.instance.RemovePause(_pauseGuid);
        }


        public override void Control()
        {
            base.Control();
            focusParent?.Control();
        }

    }
}