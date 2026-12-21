using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Apis.UI.Elements
{

    public class FocusParentNavTarget : MonoBehaviour ,ISelectableNavTarget
    {
        [SerializeField] private FocusParent focusParent;
        public void OnNavigatedTo()
        {
            focusParent.OnNavigatedTo();
        }

        public void OnNavigatedFrom()
        {
            focusParent.OnNavigatedFrom();
        }

        public IUI_NavigationManager NavigationManager { get; set; } 

        GameObject TargetObject => focusParent.gameObject;

        public void OnSelected(bool focus)
        {
            TargetObject.SetActive(true);
            if (focus) focusParent.MoveTo(0);
        }

        public void OnDeselected()
        {
            focusParent.FocusReset();
            TargetObject.SetActive(false);
        }

        public void Control() => focusParent.Control();
        public bool IsAtBoundary(NavigationDirection direction) => focusParent.IsAtBoundary(direction);
        public void InitCheck()
        {
            focusParent.InitCheck();
            focusParent.NavigationManager = this;
        }

        public void SetCurrentNavigatable(IUI_Navigatable newCurrent)
        {
            if (newCurrent != null && (FocusParent)newCurrent == focusParent)
            {
                NavigationManager.SetCurrentNavigatable(this);
            }
        }
    }
}
