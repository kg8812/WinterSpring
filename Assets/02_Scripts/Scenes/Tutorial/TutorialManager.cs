using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Scenes
{
    public class TutorialManager: MonoBehaviour
    {
        public void ToStage()
        {
            GameManager.Scene.SceneLoad(Define.SceneNames.MainWorldSceneName);
        }
    }
}