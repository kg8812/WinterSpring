using UnityEngine;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Scenes
{
    public class TitleMenu : MonoBehaviour
    {
        private void Start()
        {
            GameManager.instance.WhenReturnedToTitle.Invoke();
            GameManager.Sound.Play(Define.BGMList.MainThemeTitle,Define.Sound.BGM);
        }

    }
}

