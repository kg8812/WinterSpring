using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace chamwhy.UI
{
    public class UIAsset_Button: UIEffector
    {
        public UnityEvent OnClick;

        public override void Init()
        {
            base.Init();
            OnClick ??= new UnityEvent();
        }

        public override void Control()
        {
            if (InputManager.Pressed(Define.UIKey.Select))
            {
                OnPointerClick(null);
            }
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (!IsDisable)
            {
                OnClick.Invoke();
                PressOff();
            }
        }
    }
}