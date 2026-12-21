using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Apis.Save;
using Apis.UI.Elements;
using Apis.UI.SubItems;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.Popups
{

    public class KeySettingController : UISetting_Content
    {
        private List<UI_KeySetButton> _buttons;

        #region 바인딩

        private enum Btns
        {
            Preset1Btn,
            Preset2Btn
        }

        private enum ScrollRects
        {
            KeyScroll
        }

        private enum FocusParents
        {
            PresetBtns
        }

        private enum Texts
        {
            description
        }

        #endregion

        private FocusParent _curFocus;
        private FocusParent _presetBtnsFocus;

        // 못 쓰는 키 경고: 아래 설명 줄을 잠깐 경고 문구로 바꿨다가 되돌린다
        private const int RejectedKeyTextId = 10132107; // 사용할 수 없는 키입니다.
        private const string RejectedKeyFallback = "사용할 수 없는 키입니다."; // 시트에 문구가 없을 때
        private const float RejectedKeyDuration = 1.5f;
        private static readonly Color RejectedKeyColor = new(0.9f, 0.3f, 0.3f);

        private TextMeshProUGUI _description;
        private ConstText _descriptionConst;
        private int _descriptionId;
        private Color _descriptionColor;
        private Tween _rejectedTween;
    
    
        public override void Init()
        {
            base.Init();
        
            Bind<UIAsset_Button>(typeof(Btns));
            Bind<ScrollRect>(typeof(ScrollRects));
            Bind<FocusParent>(typeof(FocusParents));
            Bind<TextMeshProUGUI>(typeof(Texts));

            _description = Get<TextMeshProUGUI>((int)Texts.description);
            _descriptionConst = _description.GetComponent<ConstText>();
            _descriptionId = _descriptionConst != null ? _descriptionConst.textId : 0;
            _descriptionColor = _description.color;
        
            _presetBtnsFocus = Get<FocusParent>((int)FocusParents.PresetBtns);
            _presetBtnsFocus.InitCheck();
        
            if (_buttons == null)
            {
                _buttons ??= transform.GetComponentsInChildren<UI_KeySetButton>().ToList();
                foreach (var btn in _buttons)
                    btn.RejectedKey += ShowRejectedKey;
            }
        
            Get<ScrollRect>((int)ScrollRects.KeyScroll).UpdateFocusParentToScrollView(focusParent);
        
            Get<UIAsset_Button>((int)Btns.Preset1Btn).InitCheck();
            Get<UIAsset_Button>((int)Btns.Preset1Btn).OnClick.AddListener(() =>
            {
                // Str - 10118291 : 기본 프리셋(키보드)를 적용시키겠습니까?
                SystemManager.SystemCheck(LanguageManager.Str(10118291), isOn =>
                {
                    if (isOn)
                    {
                        DataAccess.Settings.Data.ApplyPreset(1);
                    }
                });
            });
            Get<UIAsset_Button>((int)Btns.Preset2Btn).InitCheck();
            Get<UIAsset_Button>((int)Btns.Preset2Btn).OnClick.AddListener(() =>
            {
                // Str - 10118292 : 프리셋2(마우스)를 적용시키겠습니까?
                SystemManager.SystemCheck(LanguageManager.Str(10118292), isOn =>
                {
                    if (isOn)
                    {
                        DataAccess.Settings.Data.ApplyPreset(2);
                    }
                });
            });

        }
    
    


        public override void ResetBySaveData()
        {
            foreach (var btn in _buttons)
            {
                btn.SetKeyImage();
            }
        }
    
        public override void Control()
        {
            _curFocus?.Control();
        
            if(InputManager.Pressed(Define.UIKey.Left))
            {
                if(_curFocus == focusParent)
                    MoveToPresetBtns();
            }else if (InputManager.Pressed(Define.UIKey.Right))
            {
                if(_curFocus == _presetBtnsFocus)
                    MoveToKeyBtns();
            }
        }

        public override void OnOpen()
        {
            HideRejectedKey();
            MoveToKeyBtns();
        }

        public override void OnClose()
        {
            base.OnClose();
            HideRejectedKey();
        }

        #region 못 쓰는 키 경고

        private void ShowRejectedKey()
        {
            if (_description == null) return;

            _descriptionConst?.ChangeId(RejectedKeyTextId);
            if (string.IsNullOrEmpty(_description.text))
                _description.text = RejectedKeyFallback;
            _description.color = RejectedKeyColor;

            // 연달아 누르면 시간을 처음부터 다시 센다. 메뉴는 시간이 멈춰 있으니 실제 시간 기준
            _rejectedTween?.Kill();
            _rejectedTween = DOVirtual.DelayedCall(RejectedKeyDuration, HideRejectedKey, true);
        }

        private void HideRejectedKey()
        {
            _rejectedTween?.Kill();
            _rejectedTween = null;
            if (_description == null) return;

            if (_descriptionConst != null && _descriptionConst.textId != _descriptionId)
                _descriptionConst.ChangeId(_descriptionId);
            _description.color = _descriptionColor;
        }

        #endregion

        #region Focus이동

        private void MoveToPresetBtns()
        {
            focusParent.canNoneFocus = true;
            focusParent.FocusReset();
        
            _presetBtnsFocus.canNoneFocus = false;
            _presetBtnsFocus.FocusReset();
        
            _curFocus = _presetBtnsFocus;
        }
    
        private void MoveToKeyBtns()
        {
            _presetBtnsFocus.canNoneFocus = true;
            _presetBtnsFocus.FocusReset();
        
            focusParent.canNoneFocus = false;
            focusParent.FocusReset();
        
            _curFocus = focusParent;
        }

        #endregion
    }
}
