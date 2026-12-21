using TMPro;
using UnityEngine;
using Apis.UI.Elements;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.Popups
{
    public class UI_SystemCheck : UI_Popup
    {
        [SerializeField] private FocusParent focusParent;
        enum Texts
        {
            SystemText
        }

        enum Buttons
        {
            YesBtn,
            NoBtn
        }

        public override void Control()
        {
            if (InputManager.Pressed(Define.UIKey.Cancel))
            {
                ChooseNo();
            }
            else
            {
                focusParent.Control();
            }
        }

        private bool choosed;

        public override void Init()
        {
            base.Init();

            Bind<TextMeshProUGUI>(typeof(Texts));
            Bind<UIAsset_Button>(typeof(Buttons));
            // Bind<Image>(typeof(HoverImgs));


            Get<UIAsset_Button>((int)Buttons.YesBtn).OnClick.AddListener(ChooseYes);
            Get<UIAsset_Button>((int)Buttons.NoBtn).OnClick.AddListener(ChooseNo);

            focusParent.InitCheck();
            
        }

        public override void TryActivated(bool force = false)
        {
            choosed = false;
            focusParent.FocusReset();
            base.TryActivated(force);
        }

        public void SetText(string text)
        {
            GetText((int)Texts.SystemText).text = text;
        }

        private void Choose(bool isYes)
        {
            if (!choosed)
            {
                choosed = true;
                SystemManager.SystemCheckComplete(isYes);
            }
        }


        private void ChooseYes()
        {
            Choose(true);
        }

        private void ChooseNo()
        {
            Choose(false);
        }
    }
}