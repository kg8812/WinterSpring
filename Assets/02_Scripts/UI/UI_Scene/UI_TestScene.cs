using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.UI.Screens
{

    public class UI_TestScene : UI_Scene
    {
        public void MoveToScene(string sceneName)
        {
            GameManager.Scene.SceneLoad(sceneName);
        }
    }
}
