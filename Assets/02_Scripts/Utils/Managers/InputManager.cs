using System;
using System.Collections.Generic;
using chamwhy;
using Save.Schema;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public interface IController
{
    public void KeyControl();
    public void GamePadControl();
}


public class DefaultController : IController
{
    public void KeyControl()
    {
        if (InputManager.GetKeyDown(KeySettingManager.GetGameKeyCode(Define.GameKey.Escape)) && !GameManager.instance.playerDied)
        {
            // 이거만 예외처리.
            GameManager.UI.CreateUI("UI_MenuPopup", UIType.Popup);
        }
    }

    public void GamePadControl()
    {
        if (InputManager.GetButtonDown(KeySettingManager.GetGameButton(Define.GameKey.Escape))&& !GameManager.instance.playerDied)
        {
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

    // 한 프레임에 같은 물리 키(컨트롤)는 한 곳만 받는다.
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

    /// <summary> 이번 프레임에 Held로 받아간 키가 하나라도 있는지 (옛 AnyKey/AnyButton) </summary>
    public static bool AnyHeld => _usedFrame == Time.frameCount && _usedHeld.Count > 0;

    private static bool Check(InputAction action, ButtonPhase phase)
    {
        if (action == null || !action.enabled) return false;

        if (_usedFrame != Time.frameCount)
        {
            _usedFrame = Time.frameCount;
            _usedDown.Clear();
            _usedHeld.Clear();
            _usedUp.Clear();
        }

        var used = phase switch
        {
            ButtonPhase.Down => _usedDown,
            ButtonPhase.Held => _usedHeld,
            _ => _usedUp,
        };

        foreach (var control in action.controls)
        {
            if (control is not ButtonControl button || used.Contains(button)) continue;

            bool on = phase switch
            {
                ButtonPhase.Down => button.wasPressedThisFrame,
                ButtonPhase.Held => button.isPressed,
                _ => button.wasReleasedThisFrame,
            };
            if (!on) continue;

            used.Add(button);
            return true;
        }

        return false;
    }

    #endregion

    public static List<KeyCode> pushDownedKeyInFrame = new List<KeyCode>();
    public static List<KeyCode> pushedKeyInFrame = new();
    public static List<KeyCode> pushUpedKeyInFrame = new();

    public static List<ButtonControl> pushedDownedButtonInFrame = new();
    public static List<ButtonControl> pushedButtonInFrame = new();
    public static List<ButtonControl> pushedUpButtonInFrame = new();

    /**
     * 한 프레임에 여러개의 컨트롤러를 동작시키지만 두개의 컨트롤러에서 같은 키코드를 받을 때, 둘 다 발생하는 문제가 생김
     * 따라서 모든 키 입력을 해당 함수로 진행하고, 해당 프레임에서 입력이 되어있으면 다음 거는 입력받지 않도록 처리.
     * 하지만 이를 적용시 발생할 수 있는 문제점이, 우선순위에 있는 컨트롤러에서 특정 키를 눌러 로직을 실행할려고 했는데 조건이 맞지 않아 탈출.
     * 하지만 pushedKeyInFrame에 키코드가 추가되어있어, 다음 컨트롤러에서 입력을 안받음.
     * GetKeyDown을 되도록이면 가장 마지막에 판단해줬으면..(예외사항이 esc밖에 없긴함)
     */

    public static void ClearPushedButtons()
    {
        pushedDownedButtonInFrame.Clear();
        pushedButtonInFrame.Clear();
        pushedUpButtonInFrame.Clear();
    }
    public static void ClearPushedKeycode()
    {
        pushDownedKeyInFrame.Clear();
        pushedKeyInFrame.Clear();
        pushUpedKeyInFrame.Clear();
    }

    public static bool GetButtonDown(ButtonControl button)
    {
        if (pushedDownedButtonInFrame.Contains(button))
        {
            return false;
        }

        if (button.wasPressedThisFrame)
        {
            pushedDownedButtonInFrame.Add(button);
            return true;
        }

        return false;
    }
     public static bool GetButton(ButtonControl button)
    {
        if (pushedButtonInFrame.Contains(button))
        {
            return false;
        }

        if (button.isPressed)
        {
            pushedButtonInFrame.Add(button);
            return true;
        }

        return false;
    }
     public static bool GetButtonUp(ButtonControl button)
    {
        if (pushedUpButtonInFrame.Contains(button))
        {
            return false;
        }

        if (button.wasReleasedThisFrame)
        {
            pushedUpButtonInFrame.Add(button);
            return true;
        }

        return false;
    }

    public static bool AnyButton()
    {
        return pushedButtonInFrame.Count > 0;
    }
    public static bool GetKeyDown(KeyCode keyCode)
    {
        if (pushDownedKeyInFrame.Contains(keyCode))
        {
            return false;
        }

        if (Input.GetKeyDown(keyCode))
        {
            pushDownedKeyInFrame.Add(keyCode);
            return true;
        }

        return false;
    }

    public static bool GetKey(KeyCode keyCode)
    {
        if (pushedKeyInFrame.Contains(keyCode))
        {
            return false;
        }

        if (Input.GetKey(keyCode))
        {
            pushedKeyInFrame.Add(keyCode);
            return true;
        }

        return false;
    }
    
    public static bool GetKeyUp(KeyCode keyCode)
    {
        if (pushUpedKeyInFrame.Contains(keyCode))
        {
            return false;
        }

        if (Input.GetKeyUp(keyCode))
        {
            pushUpedKeyInFrame.Add(keyCode);
            return true;
        }

        return false;
    }

    public static bool AnyKey()
    {
        if(pushedKeyInFrame.Count > 0)
            return true;
        return false;
    }
}