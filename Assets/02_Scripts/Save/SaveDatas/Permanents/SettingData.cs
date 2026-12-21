using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Apis.Actors.Players;
using Apis.Inputs;
using Apis.Skills;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Save
{
    public class SettingData : ISaveData
    {
        public float[] Volumes;

        /**
         * Game setting
         */
        public LanguageType languageType;

        /// <summary>
        /// 키 설정: Input System 바인딩 덮어쓰기(JSON). 기본 키에서 바뀐 것만 저장된다.
        /// 예전 KeyCode 방식(gameKeys)은 저장하지 않음 → 예전 세이브의 키 설정은 기본값으로 초기화.
        /// </summary>
        public string bindingOverrides;

        private UnityEvent _onKeyChange;
        public UnityEvent OnKeyChange => _onKeyChange ??= new UnityEvent();

        public SettingData()
        {
            Volumes = new float [(int)Define.Sound.MaxCOUNT];

            for (int i = 0; i < Volumes.Length; i++)
            {
                Volumes[i] = 0.5f;
            }

            languageType = LanguageType.Korean;
        }

        public void OnLoaded()
        {
            foreach (Define.Sound sound in Enum.GetValues(typeof(Define.Sound)))
            {
                
                if (sound != Define.Sound.MaxCOUNT)
                {
                    GameManager.Sound.ChangeVolume(Volumes[(int)sound],sound);
                }
            }

            InputManager.LoadBindingOverrides(bindingOverrides);
        }

        public void Initialize()
        {
            Volumes ??= new float [(int)Define.Sound.MaxCOUNT];
            
            for (int i = 0; i < Volumes.Length; i++)
            {
                Volumes[i] = GameManager.Sound.volume[i];
            }
            
            foreach (Define.Sound sound in Enum.GetValues(typeof(Define.Sound)))
            {
                if (sound != Define.Sound.MaxCOUNT)
                {
                    GameManager.Sound.ChangeVolume(Volumes[(int)sound],sound);
                }
            }
            
        }

        public void BeforeSave()
        {
            for (int i = 0; i < Volumes.Length; i++)
            {
                Volumes[i] = GameManager.Sound.volume[i];
            }

            bindingOverrides = InputManager.SaveBindingOverrides();
        }

        #region 키 아이콘

        public Sprite GetGameKeyImage(Define.GameKey key) => GetKeyImage(InputManager.GetAction(key));

        public Sprite GetUIKeyImage(Define.UIKey key) => GetKeyImage(InputManager.GetAction(key));

        // 지금 쓰는 장치(키보드/패드)의 키 아이콘
        private static Sprite GetKeyImage(InputAction action)
        {
            return KeyIcons.Get(KeyBindings.GetPath(action, CurrentGroup));
        }

        private static string CurrentGroup => GameManager.instance.currentInputType == InputType.GamePad
            ? KeyBindings.GamepadGroup
            : KeyBindings.KeyboardGroup;

        #endregion

        #region 키 변경

        /// <summary>
        /// 다음에 누르는 키로 바꾼다 (지금 쓰는 장치 기준, Esc·패드 Start는 취소).
        /// 이미 다른 키에 쓰이던 키면 서로 맞바꾼다. 끝나면(바뀌었든 취소든) onEnd 호출.
        /// 아이콘이 없어 못 쓰는 키를 누르면 onRejected 호출 (대기는 계속).
        /// </summary>
        public void RebindGameKey(Define.GameKey key, Action<bool> onEnd, Action onRejected = null)
        {
            KeyBindings.StartRebind(InputManager.GetAction(key), CurrentGroup, KeyIcons.Paths,
                _ =>
                {
                    OnKeyChange?.Invoke();
                    onEnd?.Invoke(true);
                },
                () => onEnd?.Invoke(false),
                _ => onRejected?.Invoke());
        }

        /// <summary> 키보드 프리셋. 1 = 기본(방향키), 2 = WASD + 마우스 </summary>
        public void ApplyPreset(int number)
        {
            KeyBindings.ResetGroup(InputManager.Actions.Player.Get(), KeyBindings.KeyboardGroup);

            if (number == 2)
            {
                foreach (var (key, path) in WasdMousePreset)
                    KeyBindings.SetPath(InputManager.GetAction(key), KeyBindings.KeyboardGroup, path, swap: false);
            }

            OnKeyChange?.Invoke();
        }

        private static readonly (Define.GameKey, string)[] WasdMousePreset =
        {
            (Define.GameKey.LeftMove, "<Keyboard>/a"),
            (Define.GameKey.RightMove, "<Keyboard>/d"),
            (Define.GameKey.Down, "<Keyboard>/s"),
            (Define.GameKey.Up, "<Keyboard>/w"),
            (Define.GameKey.Heal, "<Keyboard>/c"),
            (Define.GameKey.Dash, "<Keyboard>/leftShift"),
            (Define.GameKey.Jump, "<Keyboard>/space"),
            (Define.GameKey.ActiveSkill, "<Keyboard>/r"),
            (Define.GameKey.Attack1, "<Mouse>/leftButton"),
            (Define.GameKey.Attack2, "<Mouse>/rightButton"),
            (Define.GameKey.Attack3, "<Keyboard>/q"),
            (Define.GameKey.Attack4, "<Keyboard>/e"),
            (Define.GameKey.Interact, "<Keyboard>/f"),
            (Define.GameKey.Tab, "<Keyboard>/tab"),
        };

        #endregion
    }
}