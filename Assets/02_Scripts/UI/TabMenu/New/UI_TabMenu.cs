using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Apis.UI.Elements;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.TabMenu
{
    public delegate void OnUIOpen();
    public class UI_TabMenu: UI_Scene
    {
        public static Action<bool> OnUiToggle;
        [SerializeField] private UI_DragItem dragImg;
        public UI_HeaderMenu_nton tabHeaderMenuNtoN;

        [SerializeField] Sprite[] icons;
        [SerializeField] List<int> menuTextIndexes;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI menuText;

        protected virtual bool useTabButton => true;
        
        public override void Init()
        {
            base.Init();
            tabHeaderMenuNtoN.Init();
            dragImg.Init();
            foreach (var value in tabHeaderMenuNtoN.contentControllers)
            {
                AddSubItem(value);
            }
            tabHeaderMenuNtoN.FocusChanged.RemoveListener(ChangeMenuIcon);
            tabHeaderMenuNtoN.FocusChanged.AddListener(ChangeMenuIcon);
        }

        public void ChangeMenuIcon(int index)
        {
            iconImage.sprite = icons[index];
            menuText.text = LanguageManager.Str(menuTextIndexes[index]);
            dragImg.DragOff();
        }
        public void MoveHeader(int index)
        {
            tabHeaderMenuNtoN.headerController.MoveTo(index);
        }

        public override void TryActivated(bool force = false)
        {
            UITab_Inventory.DragUI = dragImg;
            // ItemSlot.DragImg = dragImg;
            if (!tabHeaderMenuNtoN.gameObject.activeSelf)
            {
                tabHeaderMenuNtoN.gameObject.SetActive(true);
            }

            tabHeaderMenuNtoN.Reset();
            OnUiToggle?.Invoke(true);
            dragImg.TryActivated();
            base.TryActivated(force);
        }

        public override void TryDeactivated(bool force = false)
        {
            OnUiToggle?.Invoke(false);
            dragImg.TryDeactivated();
            base.TryDeactivated(force);
        }

        public override void Control()
        {
            if (useTabButton && InputManager.Pressed(Define.GameKey.Tab))
            {
                CloseOwn();
                return;
            }
            tabHeaderMenuNtoN.Control();
            base.Control();
        }

    }
}