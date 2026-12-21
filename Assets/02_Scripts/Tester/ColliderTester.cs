using UnityEngine;

namespace Apis.Testing
{
    public class ColliderTester: MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log(other.gameObject.name);
        }
    }
}