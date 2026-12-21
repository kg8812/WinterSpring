using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Apis.Cameras;
using Apis.Utilities.Managers;

namespace Apis.Items.AttackItems
{

    public class ActiveSkillItemCreator : MonoBehaviour
    {
        public int skillId;
    
        void Update()
        {
            if (InputManager.Pressed(Keyboard.current?.kKey))
            {
                var pickUp = GameManager.Item.ActiveSkillPickUp.CreateNew(skillId);
                var pos = CameraManager.instance.MainCam.ScreenToWorldPoint(InputManager.PointerPosition);
                pickUp.transform.position = new Vector3(pos.x, pos.y, 0);
            }
        }
    }
}
