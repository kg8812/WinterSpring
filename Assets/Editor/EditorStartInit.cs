using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Apis.Scenes;

namespace Apis.EditorTools
{

    [InitializeOnLoad]
    public class EditorStartInit
    {
        static EditorStartInit()
        {
             string sceneName = SceneManager.GetActiveScene().name;
             var pathOfScene = "";
             if (!sceneName.StartsWith("Test"))
             {
                 Initializer.staticSceneName = sceneName == "Init" || IsSectorScene() ? "" : sceneName;
                 pathOfScene = EditorBuildSettings.scenes[0].path; // 씬 번호를 넣어주자.
             }
             else
             {
                 pathOfScene = SceneManager.GetActiveScene().path;
             }
             var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(pathOfScene);
            EditorSceneManager.playModeStartScene = sceneAsset;
        }

        // 섹터 씬은 MainWorld 위에 덧붙여 쓰는 씬이라 혼자 불러오면 플레이어·월드가 없어 로딩이 끝나지 않는다.
        // 섹터 씬을 열어 둔 채 플레이하면 그 씬 대신 타이틀부터 시작한다(섹터에서 바로 시작하려면 WinterSpring/테스트 시작 창).
        private static bool IsSectorScene()
        {
            return SceneManager.GetActiveScene().path.StartsWith("Assets/01_Scenes/Sectors/");
        }
    }
}
