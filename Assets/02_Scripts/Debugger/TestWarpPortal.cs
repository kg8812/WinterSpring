using System;
using UnityEngine;
using Apis.Stages.Objects;
using Apis.UI;

namespace Apis.Debugging
{
    /// <summary>
    /// 테스트 섹터에 두는 상호작용 포탈. 다른 섹터의 월드 좌표로 옮긴다(예: 주르르 보스방).
    /// InteractionFadePortal은 목적지가 같은 씬의 Transform이라 다른 섹터 씬을 가리킬 수 없어서 따로 둔다.
    /// 돌아올 때는 F10 창의 "테스트 맵으로" 버튼을 쓴다(실제 게임 씬인 보스방에는 포탈을 두지 않음).
    /// </summary>
    public class TestWarpPortal : MonoBehaviour, IOnInteract
    {
        [SerializeField] private int sectorId = 20023;
        [SerializeField] private Vector2 position = new(294f, 86f);

        public Func<bool> InteractCheckEvent { get; set; }

        private void Awake()
        {
            // 화면이 어두워지는 중에 다시 누르면 두 번 옮기지 않게
            InteractCheckEvent += () => !FadeManager.instance.IsFadingIn;
        }

        public void OnInteract()
        {
            SectorWarp.Warp(sectorId, position);
        }
    }
}
