using UnityEngine;
using Apis.Utilities.Managers;

namespace Apis.UI.Screens
{
    public class UI_SectorOption : UI_Scene
    {
        enum GameObjects
        {
            Content
        }

        enum Texts
        {
            Title
        }
        
        
        private const float minSpace = 470;

        private bool isChoosed = false;
        private GameObject gridPanel;

        public override void Init()
        {
            base.Init();

            Bind<GameObject>(typeof(GameObjects));
            // Bind<TextMeshProUGUI>(typeof(Texts));

            gridPanel  = Get<GameObject>((int)GameObjects.Content);
            
        }

        public override void TryActivated(bool force = false)
        {
            isChoosed = false;
            foreach (Transform child in gridPanel.transform)
                Destroy(child.gameObject);

            base.TryActivated(force);
        }
        

        public void ChooseSector(int sectorId)
        {
            if (!isChoosed)
            {
                isChoosed = true;
                FadeManager.instance.fadeIn.AddListener(() =>
                {
                    GameManager.UI.CloseUI(this);
                });
                // GameManager.SectorMag.ChooseSectorOption(sectorId);
            }
            else
            {
                Debug.LogWarning("Sector is already choose");
            }
        }
    }
}