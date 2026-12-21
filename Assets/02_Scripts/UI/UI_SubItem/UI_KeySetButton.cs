using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Apis.Save;
using Apis.UI.Elements;
using Apis.UI.Popups;
using Apis.Utilities;

namespace Apis.UI.SubItems
{

    public class UI_KeySetButton : UIAsset_Button
    {
        public Define.GameKey gameKey;
        public Image keyImage;
        public Image changingImg;
        private bool _isChanging;
        public float changingImgDuration = 0.2f;

        /// <summary> 키를 기다리는 중에 못 쓰는 키(아이콘 없는 키)를 눌렀을 때 </summary>
        public event System.Action RejectedKey;
    
        public override void Init()
        {
            base.Init();
            DataAccess.Settings.Data.OnKeyChange.RemoveListener(SetKeyImage);
            DataAccess.Settings.Data.OnKeyChange.AddListener(SetKeyImage);
            SetKeyImage();
            _isChanging = false;
            OnClick.AddListener(StartChange);
        }

        // 다음에 누르는 키로 바꾼다 (지금 쓰는 장치 기준). Esc·패드 Start는 취소
        private void StartChange()
        {
            if (_isChanging) return;

            _isChanging = true;
            changingImg.DOFade(1, changingImgDuration).SetUpdate(true);

            DataAccess.Settings.Data.RebindGameKey(gameKey, changed =>
            {
                _isChanging = false;
                changingImg.DOFade(0, changingImgDuration).SetUpdate(true);
                // 클릭 때 켠 "선택"을 "포커스(호버)"로 되돌린다. 이 목록은 항상 하나가 포커스된 그룹이라 포커스는 남긴다
                SelectOff();
                HoverOn();
                if (changed) UI_Setting.IsDirty = true;
            }, () => RejectedKey?.Invoke());
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            base.OnPointerClick(eventData);
            SelectOn();
        }

        public override void Control()
        {
            // 키를 기다리는 동안은 리바인딩이 입력을 받는다
            if (!_isChanging)
            {
                base.Control();
            }
        }

        public void SetKeyImage()
        {
            keyImage.sprite = DataAccess.Settings.Data.GetGameKeyImage(gameKey);
            // 2. 스프라이트가 null이면 에러 방지를 위해 종료합니다.
            if (keyImage.sprite == null)
            {
                keyImage.gameObject.SetActive(false); 
                return;
            }
            keyImage.gameObject.SetActive(true);
            Vector3 pos = keyImage.transform.position;
            keyImage.SetNativeSize();
            keyImage.transform.position = pos;
            var rt = keyImage.GetComponent<RectTransform>();
            var rtParent = keyImage.GetComponent<RectTransform>().parent.GetComponent<RectTransform>();

            Vector3[] rtCorners = new Vector3[4];  
            Vector3[] rtParentCorners = new Vector3[4];  
            rt.GetWorldCorners(rtCorners);
            rtParent.GetWorldCorners(rtParentCorners);

            var rtP1 = rtCorners[0];
            var rtP2 = rtCorners[2];
        
            var rtParentP1 = rtParentCorners[0];
            var rtParentP2 = rtParentCorners[2];

            rtP1 -= rtParentP1;
            rtP2 -= rtParentP1;
            rtParentP2 -= rtParentP1;
            rtParentP1 = Vector3.zero;

            var min = new Vector2(rtP1.x / rtParentP2.x, rtP1.y / rtParentP2.y);
            var max = new Vector2(rtP2.x / rtParentP2.x, rtP2.y / rtParentP2.y);

            rt.anchorMin = min;
            rt.anchorMax = max;
        
            rt.sizeDelta = Vector3.zero;
            rt.anchoredPosition = Vector2.zero;
        }
    }
}
