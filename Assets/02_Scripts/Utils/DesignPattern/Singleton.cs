using UnityEngine;

namespace Apis.Utilities.DesignPatterns
{

    public class Singleton<T> : MonoBehaviour where T : Component
    {
        //싱글톤용 클래스입니다. 싱글톤 필요한 객체 상속 받으시면 됩니다.

        static T _instance;

        private static bool spawned;
        public static T instance
        {
            get
            {
                // ??=는 C# null만 봐서 지워진 Unity 오브젝트를 그대로 돌려줌 → Unity null 검사를 쓴다
                // (플레이 종료 중에는 이미 지워진 관리자를 부르는 경우가 있음)
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<T>();
                }

                if (_instance == null && !spawned)
                {
                    _instance = new GameObject($"{typeof(T).Name}").AddComponent<T>();
                }

                return _instance;
            }
        }

        protected virtual void Awake()
        {
            spawned = true;
            if (_instance == null)
            {
                _instance = this as T;
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
    }
}
