using UnityEngine;

namespace Apis.Actors.Monsters
{
    public class VisibleChecker: MonoBehaviour
    {
        [SerializeField] private IVisible _visible;
        private void OnBecameVisible()
        {
            _visible.IsInVisible = true;
        }

        private void OnBecameInvisible()
        {
            _visible.IsInVisible = false;
        }
    }
}