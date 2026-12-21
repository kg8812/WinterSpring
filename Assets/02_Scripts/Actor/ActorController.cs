using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Apis.Actors.Players;
using Apis.Commands;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Actors
{

    public class ActorController : SerializedMonoBehaviour, IController
    {
        public Dictionary<Define.GameKey, CommandExecutor> Executors;
        [HideInInspector] public ActorCommand inputEmptyMove;
        [HideInInspector] public ActorCommand inputIdle;
        bool valid => baseCommands == null;
        private CoyoteVar<bool> _IsPressingDown;
        public bool IsPressingDown => _IsPressingDown;

        private ECommandType _CurrentCommand;
        public ECommandType CurrentCommand => _CurrentCommand;

        [SerializeField] CommandComp baseCommands;
        public CommandComp BaseCommands => baseCommands;

        protected Actor user;

        InputBuffer buffer;
        public EActorDirection PressingDir => buffer.GetDirection();

        Dictionary<Define.GameKey,bool> pressedKeys;
        protected virtual void Awake()
        {
            ReturnToBase();
            user = GetComponent<Actor>();
            buffer = new(user, this);
            Executors = Executors.ToDictionary(x => x.Key, x => Instantiate(x.Value));
            Executors.ForEach(x => x.Value.Init(this));
            _IsPressingDown = new(0.3f, false);
            pressedKeys = new();
            isEnabled = true;
        }


        public void ChangeCommands(CommandComp comp)
        {
            Executors.ForEach(x =>
            {
                x.Value.keyDownCommand.Commands = comp.Commands[x.Key].keyDownCommand;
                x.Value.keyUpCommand.Commands = comp.Commands[x.Key].keyUpCommand;
                x.Value.keyCommand.Commands = comp.Commands[x.Key].keyCommand;
            });
            inputEmptyMove = comp.inputEmptyMove;
            inputIdle = comp.inputIdle;
        }

        public void ReturnToBase()
        {
            ChangeCommands(baseCommands);
        }

        public void BufferSetDirection(EActorDirection direction)
        {
            buffer.SetDirection(direction);
        }

        public void BufferOrInvoke(CommandExecutor.CommandInfo command)
        {
            if (command == null) return;

            if (command.IsBufferAction) buffer.AddEvent(command);

            else if (buffer.InvokeCondition(command))
            {
                command.Invoke(user);
            }
        }

        void Press(CommandExecutor.CommandInfo commandInfo)
        {
            BufferOrInvoke(commandInfo);
        
            commandInfo.pressedAction?.Invoke();
        }
    
        void KeyDown(Define.GameKey key)
        {
            pressedKeys.TryAdd(key, true);

            pressedKeys[key] = true;
        }

        bool KeyUp(Define.GameKey key)
        {
            bool value = false;
            if (pressedKeys.ContainsKey(key))
            {
                value = pressedKeys[key];
                pressedKeys[key] = false;
            }
            return value;
        }
        /// <summary> 키를 누르고 있는지 (소비하지 않고 보기만 함) </summary>
        protected static bool IsHolding(Define.GameKey gameKey)
        {
            return InputManager.GetAction(gameKey)?.IsPressed() ?? false;
        }

        // 키보드·패드 공통. 패드 스틱 방향도 LeftMove/RightMove/Up/Down Action으로 들어온다.
        public virtual void Control()
        {
            if (!isEnabled) return;

            foreach (var x in Executors)
            {
                if (InputManager.Pressed(x.Key))
                {
                    Press(x.Value.keyDownCommand);
                    KeyDown(x.Key);
                }

                if (InputManager.Held(x.Key))
                {
                    Press(x.Value.keyCommand);
                }
                else
                {
                    if (KeyUp(x.Key))
                    {
                        Press(x.Value.keyUpCommand);
                    }
                }
            }
            if (!(IsHolding(Define.GameKey.LeftMove) || IsHolding(Define.GameKey.RightMove)))
            {
                inputEmptyMove?.Invoke(user);
                BufferSetDirection(0);
            }

            if (!InputManager.AnyHeld)
            {
                inputIdle?.Invoke(user);
                BufferSetDirection(0);
            }
            buffer?.Routine();
        }

        public void PressDown(bool down = true)
        {
            if(down)
            {
                _IsPressingDown.Value = true;
            }
            else
            {
                _IsPressingDown.CoyoteSet(false);
            }
        }

        public void SetCommandState(ECommandType type) => _CurrentCommand = type;
        private bool isEnabled;

        public void EnableControl()
        {
        
            isEnabled = true;
        }
        public void DisableControl()
        {
            isEnabled = false;
            buffer.ClearBuffer();
        }

        public bool IsPressing(Define.GameKey gameKey)
        {
            if(!pressedKeys.TryGetValue(gameKey, out bool value)) return false;
            return value;
        }
    }
}
