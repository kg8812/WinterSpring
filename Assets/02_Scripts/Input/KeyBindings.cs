using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;
using Apis.Utilities;

namespace Apis.Inputs
{

    /// <summary>
    /// 키 다시 정하기(리바인딩)·저장·되돌리기. 게임과 무관한 공용 부분.
    /// 바인딩은 컨트롤 스킴 그룹(Keyboard / Gamepad)으로 구분한다: Action마다 그룹당 바인딩 하나.
    /// </summary>
    public static class KeyBindings
    {
        public const string KeyboardGroup = "Keyboard";
        public const string GamepadGroup = "Gamepad";

        private static InputActionRebindingExtensions.RebindingOperation _operation;
        private static int _endFrame = -1;

        // 못 쓰는 키 알림용 (리바인딩 중에만)
        private static HashSet<string> _allowed;
        private static string _cancelPath;
        private static Action<string> _onRejected;
        private static IDisposable _rejectWatch;

        // 키를 바꾸는 동안 꺼 둔 UI 이벤트 시스템 (마우스 호버·클릭이 다른 버튼에 가지 않게)
        private static EventSystem _blockedEventSystem;

        /// <summary>
        /// 리바인딩 중이거나 방금 끝난 프레임. 이때 게임·UI 입력을 막아서,
        /// 새 키로 누른 키(또는 취소용 Esc)가 다른 곳에 같이 반응하지 않게 한다.
        /// </summary>
        public static bool IsBlockingInput => _operation != null || Time.frameCount <= _endFrame;

        public static bool IsRebinding => _operation != null;

        /// <summary> Action에서 그 그룹(Keyboard/Gamepad)에 속한 바인딩 번호. 없으면 -1 </summary>
        public static int FindBindingIndex(InputAction action, string group)
        {
            if (action == null) return -1;

            var mask = InputBinding.MaskByGroup(group);
            var bindings = action.bindings;
            for (int i = 0; i < bindings.Count; i++)
            {
                if (bindings[i].isComposite || bindings[i].isPartOfComposite) continue;
                if (mask.Matches(bindings[i])) return i;
            }
            return -1;
        }

        /// <summary> 지금 적용된 키 경로 (예: "&lt;Keyboard&gt;/space"). 덮어쓴 키가 있으면 그것 </summary>
        public static string GetPath(InputAction action, string group)
        {
            int index = FindBindingIndex(action, group);
            return index < 0 ? null : action.bindings[index].effectivePath;
        }

        /// <summary> 키 경로를 직접 지정 (프리셋 등). 같은 묶음에서 이미 그 키를 쓰는 Action과는 키를 맞바꾼다 </summary>
        public static void SetPath(InputAction action, string group, string path, bool swap = true)
        {
            int index = FindBindingIndex(action, group);
            if (index < 0 || string.IsNullOrEmpty(path)) return;

            string oldPath = action.bindings[index].effectivePath;
            if (swap) SwapIfUsed(action, group, path, oldPath);
            action.ApplyBindingOverride(index, path);
        }

        /// <summary> 그 그룹의 덮어쓰기를 모두 지워 기본 키로 되돌린다 </summary>
        public static void ResetGroup(InputActionMap map, string group)
        {
            foreach (var action in map.actions)
            {
                int index = FindBindingIndex(action, group);
                if (index >= 0) action.RemoveBindingOverride(index);
            }
        }

        public static string SaveOverrides(InputActionAsset asset) => asset.SaveBindingOverridesAsJson();

        public static void LoadOverrides(InputActionAsset asset, string json)
        {
            asset.RemoveAllBindingOverrides();
            if (string.IsNullOrEmpty(json)) return;

            try
            {
                asset.LoadBindingOverridesFromJson(json);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[KeyBindings] 저장된 키 설정을 읽지 못해 기본 키로 시작: {e.Message}");
                asset.RemoveAllBindingOverrides();
            }
        }

        /// <summary>
        /// 다음에 누른 키로 바꾼다. Esc(패드는 Start)로 취소.
        /// allowedPaths가 있으면 그 키들만 받고, 나머지 키는 무시하고 계속 기다린다 (아이콘이 없는 키 등).
        /// null이면 그 그룹의 장치(키보드·마우스 / 패드) 키 전부.
        /// 같은 묶음에서 그 키를 이미 쓰던 Action과는 키를 맞바꾼다.
        /// onRejected: 대기 중 목록 밖의 키를 누르면 그 키 경로로 호출 ("못 쓰는 키" 안내용). 대기는 계속된다.
        /// </summary>
        public static void StartRebind(InputAction action, string group, IEnumerable<string> allowedPaths,
            Action<string> onComplete, Action onCancel, Action<string> onRejected = null)
        {
            int index = FindBindingIndex(action, group);
            if (index < 0)
            {
                onCancel?.Invoke();
                return;
            }

            CancelRebind();

            bool wasEnabled = action.enabled;
            action.Disable();

            bool isGamepad = group == GamepadGroup;
            // 바인딩 번호는 넘기지 않는다: 넘기면 그 그룹의 장치 전체("<Keyboard>")가 허용 목록에 자동으로 붙어서
            // 아래의 허용 키 목록이 무시된다. 적용은 OnApplyBinding에서 직접 index에 한다.
            string cancelPath = isGamepad ? "<Gamepad>/start" : "<Keyboard>/escape";
            var op = action.PerformInteractiveRebinding()
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithCancelingThrough(cancelPath);

            // 받을 키 목록. 목록 밖의 키는 아예 무시돼서 계속 기다린다
            // (후보에서 빼는 방식은 후보가 다 빠지면 "키 없음"으로 끝나 버림)
            string[] devices = isGamepad ? new[] { "<Gamepad>" } : new[] { "<Keyboard>", "<Mouse>" };
            HashSet<string> allowed = null;
            if (allowedPaths == null)
            {
                foreach (var device in devices) op.WithControlsHavingToMatchPath(device);
            }
            else
            {
                allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var path in allowedPaths)
                {
                    foreach (var device in devices)
                    {
                        if (path.StartsWith(device, StringComparison.OrdinalIgnoreCase))
                        {
                            op.WithControlsHavingToMatchPath(path);
                            allowed.Add(path);
                        }
                    }
                }
            }

            op.OnApplyBinding((o, _) =>
                {
                    // 기기 종류(DualShock 등)에 묶이지 않게 "<Gamepad>/buttonSouth" 같은 일반 경로로 저장
                    string path = ToGenericPath(o.selectedControl);
                    SetPath(action, group, path);
                })
                .OnComplete(o =>
                {
                    string path = ToGenericPath(o.selectedControl);
                    Finish(action, wasEnabled);
                    onComplete?.Invoke(path);
                })
                .OnCancel(_ =>
                {
                    Finish(action, wasEnabled);
                    onCancel?.Invoke();
                });

            _operation = op;
            _allowed = allowed;
            _cancelPath = cancelPath;
            _onRejected = onRejected;

            // 버튼을 누른 그 키(클릭·Space 등)가 바로 새 키로 잡히지 않게, 눌린 키가 모두 떼어진 뒤에 시작
            _waitingRelease = true;
            InputSystem.onAfterUpdate -= StartWhenReleased;
            InputSystem.onAfterUpdate += StartWhenReleased;
        }

        private static bool _waitingRelease;

        private static void StartWhenReleased()
        {
            // 버튼을 누른 그 프레임(UI 클릭 처리 도중)이 아니라 다음 프레임부터 UI를 끈다
            BlockUI();

            if (AnyButtonHeld()) return;

            InputSystem.onAfterUpdate -= StartWhenReleased;
            _waitingRelease = false;
            _operation?.Start();

            // 목록 밖의 키를 누르면 알려 준다 (무시만 하면 플레이어는 고장으로 여김)
            if (_operation != null && _onRejected != null && _allowed != null)
                _rejectWatch = InputSystem.onAnyButtonPress.Call(OnAnyButtonPress);
        }

        private static void OnAnyButtonPress(InputControl control)
        {
            if (_operation == null) return;

            string path = ToGenericPath(control);
            if (string.IsNullOrEmpty(path)) return;
            if (string.Equals(path, _cancelPath, StringComparison.OrdinalIgnoreCase)) return;
            if (_allowed.Contains(path)) return;

            _onRejected?.Invoke(path);
        }

        private static bool AnyButtonHeld()
        {
            if (Keyboard.current != null && Keyboard.current.anyKey.isPressed) return true;

            var mouse = Mouse.current;
            if (mouse != null && (mouse.leftButton.isPressed || mouse.rightButton.isPressed || mouse.middleButton.isPressed
                                  || mouse.backButton.isPressed || mouse.forwardButton.isPressed)) return true;

            var pad = Gamepad.current;
            if (pad != null)
            {
                foreach (var control in pad.allControls)
                {
                    if (control is ButtonControl { isPressed: true }) return true;
                }
            }

            return false;
        }

        public static void CancelRebind()
        {
            if (_operation == null) return;

            if (_waitingRelease)
            {
                // 아직 시작 전: Start 없이 바로 취소 처리
                InputSystem.onAfterUpdate -= StartWhenReleased;
                _waitingRelease = false;
            }
            _operation.Cancel();
        }

        private static void Finish(InputAction action, bool wasEnabled)
        {
            _rejectWatch?.Dispose();
            _rejectWatch = null;
            _allowed = null;
            _onRejected = null;
            _operation?.Dispose();
            _operation = null;
            _endFrame = Time.frameCount;
            if (wasEnabled) action.Enable();

            // 새 키로 누른 클릭이 손을 뗄 때 아래 버튼에 클릭으로 가지 않게, 모두 뗀 뒤 UI를 켠다
            InputSystem.onAfterUpdate -= RestoreUIWhenReleased;
            InputSystem.onAfterUpdate += RestoreUIWhenReleased;
        }

        private static void BlockUI()
        {
            InputSystem.onAfterUpdate -= RestoreUIWhenReleased;
            if (_blockedEventSystem != null) return;

            // 입력 모듈만 끄면 EventSystem이 꺼진 모듈도 계속 실행하므로 EventSystem 자체를 끈다
            var eventSystem = EventSystem.current;
            if (eventSystem == null || !eventSystem.enabled) return;

            eventSystem.enabled = false;
            _blockedEventSystem = eventSystem;
        }

        private static void RestoreUIWhenReleased()
        {
            if (AnyButtonHeld()) return;

            InputSystem.onAfterUpdate -= RestoreUIWhenReleased;
            if (_blockedEventSystem != null) _blockedEventSystem.enabled = true;
            _blockedEventSystem = null;
        }

        private static void SwapIfUsed(InputAction target, string group, string newPath, string oldPath)
        {
            if (target.actionMap == null) return;

            foreach (var other in target.actionMap.actions)
            {
                if (other == target) continue;

                int index = FindBindingIndex(other, group);
                if (index < 0) continue;

                if (string.Equals(other.bindings[index].effectivePath, newPath, StringComparison.OrdinalIgnoreCase))
                    other.ApplyBindingOverride(index, oldPath);
            }
        }

        /// <summary> "/DualShock4GamepadHID/buttonSouth" → "&lt;Gamepad&gt;/buttonSouth" </summary>
        public static string ToGenericPath(InputControl control)
        {
            if (control == null) return null;

            string layout = control.device switch
            {
                Gamepad => "Gamepad",
                Keyboard => "Keyboard",
                Mouse => "Mouse",
                _ => control.device.layout,
            };
            return $"<{layout}>{control.path.Substring(control.device.path.Length)}";
        }
    }
}
