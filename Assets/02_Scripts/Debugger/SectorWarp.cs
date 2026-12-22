using System.Collections;
using UnityEngine;
using Apis.Actors;
using Apis.Cameras;
using Apis.UI;
using Apis.Utilities.Managers;

namespace Apis.Debugging
{
    /// <summary>
    /// 테스트용: 플레이어를 멀리 떨어진 섹터의 월드 좌표로 옮긴다(테스트 섹터 ↔ 보스방).
    /// 섹터는 서로 붙어 있어야 걸어서 넘어갈 수 있어서, 멀리 둔 테스트 섹터에서는 이렇게 옮겨야 한다.
    /// 섹터를 불러오는 건 실제 게임과 같다: 옮긴 자리의 섹터 트리거(MainWorld의 SectorLC)가 불러오고, 떠난 섹터는 내보낸다.
    /// 불러오는 동안은 바닥이 없어 떨어지므로 플레이어 위치를 잠가 두었다가, 섹터가 불러와지면 풀고 바닥에 내려놓는다.
    /// </summary>
    public static class SectorWarp
    {
        public const int TestSectorId = 99001;

        /// <summary>Sector99001 쉼터(x 991.8) 바로 오른쪽. 테스트 섹터의 쉼터를 옮기면 같이 고칠 것</summary>
        public static readonly Vector2 TestSectorPosition = new(993.5f, -3f);

        private const float LoadTimeout = 10f;

        public static void WarpToTestSector()
        {
            Warp(TestSectorId, TestSectorPosition);
        }

        public static void Warp(int sectorId, Vector2 position)
        {
            if (GameManager.instance.ControllingEntity == null) return;

            FadeManager.instance.Fading(() =>
            {
                Actor entity = GameManager.instance.ControllingEntity;
                if (entity == null) return;

                entity.transform.position = position;

                // InteractionFadePortal.Portaled와 같은 카메라 처리
                TargetGroupCamera.instance.DoUpdate();
                CameraManager.instance.SetPlayerCamConfinerBox2D(null);
                CameraManager.instance.ToggleCameraFix(false);
                CameraManager.instance.InitPlayerCamPosition();

                if (GameManager.SectorMag.loadedSectors.ContainsKey(sectorId))
                {
                    entity.MoveToFloor();
                    return;
                }

                GameManager.instance.StartCoroutine(HoldUntilLoaded(entity, sectorId));
            }, null, 0.5f);
        }

        private static IEnumerator HoldUntilLoaded(Actor entity, int sectorId)
        {
            Rigidbody2D rb = entity.Rb;
            RigidbodyConstraints2D saved = rb.constraints;
            rb.linearVelocity = Vector2.zero;
            rb.constraints = saved | RigidbodyConstraints2D.FreezePosition;

            float time = 0;
            while (!GameManager.SectorMag.loadedSectors.ContainsKey(sectorId) && time < LoadTimeout)
            {
                time += Time.unscaledDeltaTime;
                yield return null;
            }

            // 섹터 씬의 콜라이더가 물리에 올라간 뒤 바닥을 찾는다
            yield return new WaitForFixedUpdate();

            if (entity == null) yield break;
            rb.constraints = saved;

            if (!GameManager.SectorMag.loadedSectors.ContainsKey(sectorId))
            {
                Debug.LogError($"[테스트 이동] 섹터 {sectorId}가 {LoadTimeout}초 안에 불러와지지 않음. " +
                               $"좌표 {entity.transform.position}에 그 섹터의 SectorLC가 있는지 확인할 것");
                yield break;
            }

            entity.MoveToFloor();
        }
    }
}
