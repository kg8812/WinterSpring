using UnityEngine;
using UnityEngine.InputSystem;
using Apis.Actors.Monsters;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.Testing
{
    public class MonsterCreateTester: MonoBehaviour
    {
        public string id;
        public Monster monster;
        private void Update()
        {
            if (InputManager.Pressed(Keyboard.current?.nKey))
            {
                GameObject obj = GameManager.Factory.Get(FactoryManager.FactoryType.Monster, $"Prefabs/Components/MonsterComponent/{id}");
                obj.transform.position = transform.position;
                monster = obj.GetComponent<Monster>();
            }

            if (InputManager.Pressed(Keyboard.current?.dKey))
            {
                monster?.ReturnToPool();
            }
        }
    }
}