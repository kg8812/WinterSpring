using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Apis.Actors.Players;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.Screens
{
    public class UI_GameOver : UI_Scene
    {
        private bool isRestarting;
        enum Contents
        {
            RestartActivation
        }
        enum Buttons
        {
            RestartButton
        }
        
        private GameObject restartActivation;

        Button restartButton;
        
        // 닫기(Cancel)는 받지 않고, 재시작 버튼이 활성일 때 선택 키로 재시작만 받는다
        public override void Control()
        {
            if (InputManager.Pressed(Define.UIKey.Select) && restartActivation.activeSelf)
            {
                restartButton.onClick.Invoke();
            }
        }

        public override void TryActivated(bool force = false)
        {
            restartActivation.SetActive(false);

            base.TryActivated(force);
            
        }

        protected override void Activated()
        {
            base.Activated();
        }

        public override void Init()
        {
            base.Init();
            Bind<Button>(typeof(Buttons));
            Bind<GameObject>(typeof(Contents));
            restartButton = Get<Button>((int)Buttons.RestartButton);
            restartActivation = Get<GameObject>((int)Contents.RestartActivation);
            
            AddUIEvent(restartButton.gameObject, x =>
            {
                restartActivation.SetActive(true);
            }, Define.UIEvent.PointEnter);
            AddUIEvent(restartButton.gameObject, x =>
            {
                restartActivation.SetActive(false);
            },Define.UIEvent.PointExit);
            restartButton.onClick.AddListener(() =>
            {
                FadeManager.instance.fadeIn.AddListener(Close);
                GameManager.SectorMag.MoveToLastShelter(true);
                GameManager.instance.BattleStateClass.ResetMonsterHpBar();
            });
        }

        void Close()
        {
            GameManager.UI.CloseUI(this);
            GameManager.instance.Player.ResetPlayerStatus();
            FadeManager.instance.fadeIn.RemoveListener(Close);
        }
    }
}