using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Apis.Actors.Players;
using Apis.Inputs;

namespace Apis.Utilities.Managers
{

    public interface IController
    {
        public void Control();
    }


    public class DefaultController : IController
    {
        public void Control()
        {
            if (InputManager.Pressed(Define.GameKey.Escape) && !GameManager.instance.playerDied)
            {
                // 이거만 예외처리.
                GameManager.UI.CreateUI("UI_MenuPopup", UIType.Popup);
            }
        }
    }

    public class InputManager
    {
        #region Input System (Action)

        // GameInput.inputactions의 Action 이름 = Define.GameKey / Define.UIKey 이름.
        // 시작할 때 이름으로 찾아 연결하고, 못 찾으면 에러를 띄운다.
        private static GameInput _actions;
        private static Dictionary<Define.GameKey, InputAction> _gameActions;
        private static Dictionary<Define.UIKey, InputAction> _uiActions;

        public static GameInput Actions
        {
            get
            {
                if (_actions == null) InitActions();
                return _actions;
            }
        }

        private static void InitActions()
        {
            _actions = new GameInput();
            _gameActions = BindByName<Define.GameKey>(_actions.Player.Get());
            _uiActions = BindByName<Define.UIKey>(_actions.UI.Get());
            _actions.Player.Enable();
            _actions.UI.Enable();
    #if UNITY_EDITOR || DEVELOPMENT_BUILD
            _actions.Dev.Enable();
    #endif
        }

        private static Dictionary<T, InputAction> BindByName<T>(InputActionMap map) where T : struct, Enum
        {
            var dict = new Dictionary<T, InputAction>();
            foreach (T key in Enum.GetValues(typeof(T)))
            {
                var action = map.FindAction(key.ToString());
                if (action == null)
                    Debug.LogError($"[InputManager] '{map.name}' 묶음에 '{key}' Action이 없음 — {typeof(T).Name} 이름과 같은 Action을 만들어야 함");
                else
                    dict[key] = action;
            }
            return dict;
        }

        /// <summary> 저장된 키 설정(덮어쓰기 JSON) 적용. null이면 기본 키 </summary>
        public static void LoadBindingOverrides(string json) => KeyBindings.LoadOverrides(Actions.asset, json);

        public static string SaveBindingOverrides() => KeyBindings.SaveOverrides(Actions.asset);

        public static InputAction GetAction(Define.GameKey key)
        {
            if (_actions == null) InitActions();
            return _gameActions.GetValueOrDefault(key);
        }

        public static InputAction GetAction(Define.UIKey key)
        {
            if (_actions == null) InitActions();
            return _uiActions.GetValueOrDefault(key);
        }

        // 한 프레임에 같은 물리 키(컨트롤)는 한 곳만 받는다. (여러 컨트롤러가 같은 키에 둘 다 반응하는 문제 방지)
        // 주의: 먼저 물어본 곳이 조건이 안 맞아 아무것도 안 해도 키는 소비된다 → 소비해도 되는 시점에 물어볼 것.
        // Action 단위가 아니라 컨트롤 단위라서, 같은 키를 쓰는 GameKey.Escape와 UIKey.Cancel도 서로 막는다 (옛 KeyCode 방식과 동일).
        private static int _usedFrame = -1;
        private static readonly HashSet<InputControl> _usedDown = new();
        private static readonly HashSet<InputControl> _usedHeld = new();
        private static readonly HashSet<InputControl> _usedUp = new();

        private enum ButtonPhase { Down, Held, Up }

        public static bool Pressed(Define.GameKey key) => Check(GetAction(key), ButtonPhase.Down);
        public static bool Held(Define.GameKey key) => Check(GetAction(key), ButtonPhase.Held);
        public static bool Released(Define.GameKey key) => Check(GetAction(key), ButtonPhase.Up);

        public static bool Pressed(Define.UIKey key) => Check(GetAction(key), ButtonPhase.Down);
        public static bool Held(Define.UIKey key) => Check(GetAction(key), ButtonPhase.Held);
        public static bool Released(Define.UIKey key) => Check(GetAction(key), ButtonPhase.Up);

        public static bool Pressed(InputAction action) => Check(action, ButtonPhase.Down);
        public static bool Held(InputAction action) => Check(action, ButtonPhase.Held);
        public static bool Released(InputAction action) => Check(action, ButtonPhase.Up);

        /// <summary> 리바인딩 대상이 아닌 고정 키 (숫자키 등). 같은 프레임 소비 규칙은 똑같이 적용 </summary>
        public static bool Pressed(ButtonControl control)
        {
            if (control == null || KeyBindings.IsBlockingInput) return false;
            RefreshFrame();
            return Consume(control, ButtonPhase.Down, _usedDown);
        }

        /// <summary> 마우스 화면 위치 (옛 Input.mousePosition). 마우스가 없으면 (0, 0) </summary>
        public static Vector2 PointerPosition => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        /// <summary> 이번 프레임 마우스 휠 값. 옛 Input.GetAxis("Mouse ScrollWheel")과 같은 크기 (한 칸 = 0.1) </summary>
        public static float ScrollWheel => Mouse.current != null ? Mouse.current.scroll.ReadValue().y * LegacyScrollPerTick : 0f;

        // Input System 휠 값은 한 칸 = 1 (설정 scrollDeltaBehavior = UniformAcrossAllPlatforms), 옛 축은 한 칸 = 0.1
        private const float LegacyScrollPerTick = 0.1f;

        /// <summary> 이번 프레임에 키보드 키나 마우스 버튼을 눌렀는지 (옛 Input.anyKeyDown) </summary>
        public static bool AnyKeyboardMouseDown
        {
            get
            {
                if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;

                var mouse = Mouse.current;
                return mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame
                                         || mouse.middleButton.wasPressedThisFrame || mouse.backButton.wasPressedThisFrame
                                         || mouse.forwardButton.wasPressedThisFrame);
            }
        }

        /// <summary> 이번 프레임에 Held로 받아간 키가 하나라도 있는지 (옛 AnyKey/AnyButton) </summary>
        public static bool AnyHeld => _usedFrame == Time.frameCount && _usedHeld.Count > 0;

        private static bool Check(InputAction action, ButtonPhase phase)
        {
            if (action == null || !action.enabled || KeyBindings.IsBlockingInput) return false;

            RefreshFrame();

            var used = phase switch
            {
                ButtonPhase.Down => _usedDown,
                ButtonPhase.Held => _usedHeld,
                _ => _usedUp,
            };

            foreach (var control in action.controls)
            {
                if (control is ButtonControl button && Consume(button, phase, used))
                    return true;
            }

            return false;
        }

        private static bool Consume(ButtonControl button, ButtonPhase phase, HashSet<InputControl> used)
        {
            if (used.Contains(button)) return false;

            bool on = phase switch
            {
                ButtonPhase.Down => button.wasPressedThisFrame,
                ButtonPhase.Held => button.isPressed,
                _ => button.wasReleasedThisFrame,
            };
            if (!on) return false;

            used.Add(button);
            return true;
        }

        private static void RefreshFrame()
        {
            if (_usedFrame == Time.frameCount) return;
            _usedFrame = Time.frameCount;
            _usedDown.Clear();
            _usedHeld.Clear();
            _usedUp.Clear();
        }

        #endregion
    }
}
