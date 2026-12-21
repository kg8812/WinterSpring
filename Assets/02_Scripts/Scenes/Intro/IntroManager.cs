using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Apis.UI;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Scenes
{
    public class IntroManager: MonoBehaviour
    {
        [SerializeField] private float logoDelay = 3f;
        [SerializeField] private UI_Intro IntroUI;
        
        private void Start()
        {
            IntroUI.introManager = this;
            // if (DataAccess.GameData.Data.IsFirstGame)
            // {
            //     IntroUI.TryActivated();
            //     IntroUI.OnDeactivated.AddListener(() =>
            //     {
            //         StartCoroutine(ProgressAfterTime());
            //     });
            // }
            // else
            {
                StartCoroutine(ProgressAfterTime());
            }
        }


        private IEnumerator ProgressAfterTime()
        {
            yield return new WaitForSecondsRealtime(logoDelay);
            
        }

        public void StartGame()
        {
            GameManager.Scene.SceneLoad(Define.SceneNames.TitleSceneName, false);
        }
    }
}