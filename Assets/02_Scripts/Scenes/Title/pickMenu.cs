using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.Scenes
{
    public class pickMenu : MonoBehaviour
    {
        private void Start()
        {
            GameManager.UI.CreateUI("UI_Title", UIType.Scene);
        }
    }
}