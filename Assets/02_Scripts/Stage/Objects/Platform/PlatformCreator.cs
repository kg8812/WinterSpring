using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;

namespace Apis.Stages.Objects
{

    public class PlatformCreator : MonoBehaviour , IMonoBehaviour
    {
        [LabelText("발판 크기")] public Vector2 size;
        public virtual GameObject CreatePlatform(Vector2 position)
        {
            GameObject platform = GameManager.Factory.Get(FactoryManager.FactoryType.Normal, "Platform", position);

            platform.transform.localScale = size;
            platform.transform.SetParent(transform);
            return platform;
        }

        public virtual void Return(GameObject platform)
        {
            GameManager.Factory.Return(platform);
        }
        private Vector2 topPivot = Vector2.zero;

        public Vector3 Position
        {
            get => transform.position;
            set => transform.position = value;
        }

        public Vector3 TopPivot
        {
            get => topPivot;
            set => topPivot = value;
        }
    }
}
