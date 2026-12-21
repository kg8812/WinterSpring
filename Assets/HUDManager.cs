using UnityEngine;
using Apis.Utilities.Managers;

public class HUDManager : MonoBehaviour
{
    void Start()
    {
        GameManager.UI.CreateUI("UI_MainHud", UIType.Main);
    }

    
}
