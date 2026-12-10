using System.Collections;
using System.Collections.Generic;
using Managers;
using UnityEngine;
using UnityEngine.InputSystem;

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
