using Apis;
using chamwhy;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _02_Scripts.Tester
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