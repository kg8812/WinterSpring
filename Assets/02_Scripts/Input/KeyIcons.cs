using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using Apis.Utilities.AssetLoading;

namespace Apis.Inputs
{

    /// <summary>
    /// 키 경로("&lt;Keyboard&gt;/space", "&lt;Gamepad&gt;/buttonSouth") → 키 아이콘 스프라이트 (Resources "KeyCodes/...").
    /// 패드는 PlayStation 패드면 PS 아이콘, 그 밖은 Xbox 아이콘.
    /// </summary>
    public static class KeyIcons
    {
        private const string Folder = "KeyCodes/";

        private static readonly Dictionary<string, string> KeyboardMouse = new(StringComparer.OrdinalIgnoreCase)
        {
            { "<Keyboard>/backquote", "quote" },
            { "<Keyboard>/1", "1" }, { "<Keyboard>/2", "2" }, { "<Keyboard>/3", "3" }, { "<Keyboard>/4", "4" }, { "<Keyboard>/5", "5" },
            { "<Keyboard>/6", "6" }, { "<Keyboard>/7", "7" }, { "<Keyboard>/8", "8" }, { "<Keyboard>/9", "9" }, { "<Keyboard>/0", "0" },
            { "<Keyboard>/minus", "hyphen" },
            { "<Keyboard>/equals", "equal" },
            { "<Keyboard>/tab", "tab" },
            { "<Keyboard>/q", "q" }, { "<Keyboard>/w", "w" }, { "<Keyboard>/e", "e" }, { "<Keyboard>/r", "r" }, { "<Keyboard>/t", "t" },
            { "<Keyboard>/y", "y" }, { "<Keyboard>/u", "u" }, { "<Keyboard>/i", "i" }, { "<Keyboard>/o", "o" }, { "<Keyboard>/p", "p" },
            { "<Keyboard>/leftBracket", "bracket-open" },
            { "<Keyboard>/rightBracket", "bracket-close" },
            { "<Keyboard>/a", "a" }, { "<Keyboard>/s", "s" }, { "<Keyboard>/d", "d" }, { "<Keyboard>/f", "f" }, { "<Keyboard>/g", "g" },
            { "<Keyboard>/h", "h" }, { "<Keyboard>/j", "j" }, { "<Keyboard>/k", "k" }, { "<Keyboard>/l", "l" },
            { "<Keyboard>/semicolon", "semi-colon" },
            { "<Keyboard>/leftShift", "shift" },
            { "<Keyboard>/z", "z" }, { "<Keyboard>/x", "x" }, { "<Keyboard>/c", "c" }, { "<Keyboard>/v", "v" }, { "<Keyboard>/b", "b" },
            { "<Keyboard>/n", "n" }, { "<Keyboard>/m", "m" },
            { "<Keyboard>/comma", "comma" },
            { "<Keyboard>/leftCtrl", "ctrl" },
            { "<Keyboard>/leftAlt", "alt" },
            { "<Keyboard>/space", "space" },
            { "<Keyboard>/leftArrow", "arrow-left" },
            { "<Keyboard>/upArrow", "arrow-up" },
            { "<Keyboard>/downArrow", "arrow-down" },
            { "<Keyboard>/rightArrow", "arrow-right" },
            { "<Mouse>/leftButton", "mouse-left" },
            { "<Mouse>/rightButton", "mouse-right" },
            { "<Mouse>/middleButton", "mouse-middle" },
            { "<Mouse>/backButton", "mouse-g1" },
            { "<Mouse>/forwardButton", "mouse-g2" },
        };

        // 경로 → (PS 아이콘, Xbox 아이콘)
        private static readonly Dictionary<string, (string ps, string xbox)> Gamepads = new(StringComparer.OrdinalIgnoreCase)
        {
            { "<Gamepad>/dpad/left", ("ps-arrow-left", "xbox-arrow-left") },
            { "<Gamepad>/dpad/right", ("ps-arrow-right", "xbox-arrow-right") },
            { "<Gamepad>/dpad/up", ("ps-arrow-up", "xbox-arrow-up") },
            { "<Gamepad>/dpad/down", ("ps-arrow-down", "xbox-arrow-down") },
            { "<Gamepad>/leftShoulder", ("ps-l1", "xbox-lb") },
            { "<Gamepad>/leftTrigger", ("ps-l2", "xbox-lt") },
            { "<Gamepad>/leftStickPress", ("ps-l3-click", "xbox-ls-click") },
            { "<Gamepad>/leftStick/up", ("ps-l3-up", "xbox-ls-up") },
            { "<Gamepad>/leftStick/left", ("ps-l3-left", "xbox-ls-left") },
            { "<Gamepad>/leftStick/down", ("ps-l3-down", "xbox-ls-down") },
            { "<Gamepad>/leftStick/right", ("ps-l3-right", "xbox-ls-right") },
            { "<Gamepad>/rightShoulder", ("ps-r1", "xbox-rb") },
            { "<Gamepad>/rightTrigger", ("ps-r2", "xbox-rt") },
            { "<Gamepad>/rightStickPress", ("ps-r3-click", "xbox-rs-click") },
            { "<Gamepad>/rightStick/up", ("ps-r3-up", "xbox-rs-up") },
            { "<Gamepad>/rightStick/left", ("ps-r3-left", "xbox-rs-left") },
            { "<Gamepad>/rightStick/down", ("ps-r3-down", "xbox-rs-down") },
            { "<Gamepad>/rightStick/right", ("ps-r3-right", "xbox-rs-right") },
            { "<Gamepad>/buttonEast", ("ps-o", "xbox-b") },
            { "<Gamepad>/buttonWest", ("ps-square", "xbox-x") },
            { "<Gamepad>/buttonSouth", ("ps-x", "xbox-a") },
            { "<Gamepad>/buttonNorth", ("ps-triangle", "xbox-y") },
            { "<Gamepad>/start", ("ps-options", "xbox-menu") },
            { "<Gamepad>/select", ("ps-share", "xbox-view") },
        };

        private static readonly Dictionary<string, Sprite> Cache = new();

        /// <summary> 아이콘이 있는 모든 키 경로 (리바인딩 때 이 키들만 받는다) </summary>
        public static IEnumerable<string> Paths
        {
            get
            {
                foreach (var path in KeyboardMouse.Keys) yield return path;
                foreach (var path in Gamepads.Keys) yield return path;
            }
        }

        /// <summary> 아이콘이 있는 키인지 (리바인딩 때 아이콘 없는 키는 고를 수 없게) </summary>
        public static bool HasIcon(string path)
        {
            return !string.IsNullOrEmpty(path) && (KeyboardMouse.ContainsKey(path) || Gamepads.ContainsKey(path));
        }

        public static Sprite Get(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;

            string name = null;
            if (KeyboardMouse.TryGetValue(path, out var key))
                name = key;
            else if (Gamepads.TryGetValue(path, out var pad))
                name = Gamepad.current is DualShockGamepad ? pad.ps : pad.xbox;

            if (name == null) return null;

            if (!Cache.TryGetValue(name, out var sprite) || sprite == null)
            {
                sprite = ResourceUtil.Load<Sprite>(Folder + name);
                Cache[name] = sprite;
            }
            return sprite;
        }
    }
}
