#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEditor;
using UnityEngine;
using Apis.Actors.Players;
using Apis.Directing;
using Apis.Save;
using Apis.Stages.Components;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.Debugging
{
    /// <summary>
    /// 에디터 전용 테스트 시작. 설정은 "WinterSpring/테스트 시작" 창에서 바꾸고 이 컴퓨터(EditorPrefs)에만 저장된다.
    /// 타이틀·캐릭터 선택·튜토리얼만 건너뛰고, 슬롯 만들기·저장·불러오기는 실제 게임과 같은 코드를 쓴다.
    /// </summary>
    public static class TestStart
    {
        public enum Mode
        {
            Off,      // 원래대로 타이틀부터
            NewSlot,  // 테스트 슬롯을 덮어써서(이전 테스트 슬롯 삭제) 고른 섹터의 쉼터에서 새로 시작
            LoadSlot, // 고른 슬롯(테스트 슬롯 포함)을 타이틀 없이 바로 불러오기
        }

        private const string Prefix = "WinterSpring.TestStart.";

        public static Mode CurrentMode
        {
            get => (Mode)EditorPrefs.GetInt(Prefix + "Mode", (int)Mode.Off);
            set => EditorPrefs.SetInt(Prefix + "Mode", (int)value);
        }

        public static PlayerType Character
        {
            get => (PlayerType)EditorPrefs.GetInt(Prefix + "Character", (int)PlayerType.Ine);
            set => EditorPrefs.SetInt(Prefix + "Character", (int)value);
        }

        public static int SectorId
        {
            get => EditorPrefs.GetInt(Prefix + "SectorId", 0);
            set => EditorPrefs.SetInt(Prefix + "SectorId", value);
        }

        // 시작 섹터 쉼터의 월드 좌표. 테스트 시작 창이 섹터를 고를 때 그 섹터 씬을 열어 읽어 둔다.
        // (실제 게임도 섹터 번호가 아니라 저장된 좌표에 플레이어를 놓고, 그 자리의 섹터 트리거가 섹터를 불러온다)
        public static bool TryGetShelterPosition(int sectorId, out Vector2 position)
        {
            position = new Vector2(EditorPrefs.GetFloat(Prefix + "ShelterX", 0), EditorPrefs.GetFloat(Prefix + "ShelterY", 0));
            return EditorPrefs.GetInt(Prefix + "ShelterSectorId", 0) == sectorId && sectorId > 0;
        }

        public static void SetShelterPosition(int sectorId, Vector2 position)
        {
            EditorPrefs.SetInt(Prefix + "ShelterSectorId", sectorId);
            EditorPrefs.SetFloat(Prefix + "ShelterX", position.x);
            EditorPrefs.SetFloat(Prefix + "ShelterY", position.y);
        }

        public static bool UnlockSkills
        {
            get => EditorPrefs.GetBool(Prefix + "UnlockSkills", true);
            set => EditorPrefs.SetBool(Prefix + "UnlockSkills", value);
        }

        public static bool UnlockAllSkillTrees
        {
            get => EditorPrefs.GetBool(Prefix + "UnlockAllSkillTrees", true);
            set => EditorPrefs.SetBool(Prefix + "UnlockAllSkillTrees", value);
        }

        public static int Level
        {
            get => EditorPrefs.GetInt(Prefix + "Level", 1);
            set => EditorPrefs.SetInt(Prefix + "Level", Mathf.Max(1, value));
        }

        public static string LoadSlotId
        {
            get => EditorPrefs.GetString(Prefix + "LoadSlotId", "");
            set => EditorPrefs.SetString(Prefix + "LoadSlotId", value);
        }

        // 테스트 시작 창으로 만든 슬롯 번호들. 창의 슬롯 목록에서 "테스트"로 표시하는 데만 쓴다.
        public static HashSet<string> CreatedSlotIds
        {
            get => new(EditorPrefs.GetString(Prefix + "CreatedSlotIds", "")
                .Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
            set => EditorPrefs.SetString(Prefix + "CreatedSlotIds", string.Join(";", value));
        }

        public enum StartResult
        {
            NotUsed, // 창이 꺼져 있음: 원래 시작 순서대로
            Started, // 테스트 시작을 함: 첫 씬 로드를 대신함
            Failed,  // 켜져 있지만 시작하지 못함: 타이틀부터 시작
        }

        /// <summary>
        /// Initializer가 데이터 로드를 끝낸 뒤 부른다.
        /// </summary>
        public static StartResult TryStart()
        {
            switch (CurrentMode)
            {
                case Mode.NewSlot:
                    return StartNewSlot() ? StartResult.Started : StartResult.Failed;
                case Mode.LoadSlot:
                    return StartLoadSlot() ? StartResult.Started : StartResult.Failed;
                default:
                    return StartResult.NotUsed;
            }
        }

        // SlotManager.CreateNewSlot + UI_CharacterSelect의 새 게임 순서를 그대로 따른다.
        private static bool StartNewSlot()
        {
            int sectorId = SectorId;
            if (!TryGetShelterPosition(sectorId, out var shelterPos))
            {
                Debug.LogError($"[테스트 시작] 시작 섹터({sectorId})의 쉼터 위치가 없어 타이틀부터 시작합니다. WinterSpring/테스트 시작 창에서 섹터를 다시 골라 주세요.");
                return false;
            }

            // 테스트 슬롯은 항상 하나만 남긴다: 이전에 이 창으로 만든 슬롯을 먼저 지운다
            DeletePreviousTestSlots();

            string slotId = Guid.NewGuid().ToString();
            GameManager.Save.SetCurrentSlotData(new SlotData(slotId));
            GameManager.instance.playTime = 0;
            DialogueDirector.alreadySpoke = new();

            var player = Player.CreatePlayerByType(Character);
            GameManager.Scene.SceneLoad(Define.SceneNames.MainWorldSceneName);
            GameManager.Save.ResetSlotData();
            DataAccess.GameData.Save();

            // 여기부터 테스트 전용: 슬롯 초기화가 끝난 뒤에 진행 상태를 덮어쓴다 (초기화가 해금 목록·작업 상태를 비우므로)
            if (UnlockSkills)
            {
                // F10 "스킬 활성화"(CheatManager2.ActivateSkills)와 같은 처리.
                // 플레이어를 만들 때 이미 "미해금"으로 스킬을 비워 뒀으므로 기본 스킬로 되돌린다.
                DataAccess.TaskData.ActivateTask(102);
                DataAccess.TaskData.ActivateTask(103);
                player.ResetActiveSkill();
                player.ResetPassiveSkill();
            }

            if (Level > 1)
            {
                GameManager.instance.Level = Level;
                GameManager.instance.Exp = 0;
            }

            if (UnlockAllSkillTrees)
            {
                CheatManager2.UnlockAllSkillTreesStatic();
            }

            // 슬롯을 불러올 때(SectorSaveData.BeforeLoaded)와 같은 방법으로 시작 위치를 정한다:
            // 스폰 지점이 이 좌표에 플레이어를 놓고, 그 자리의 섹터 트리거가 섹터를 불러온다.
            GameManager.SectorMag.CurrentSectors[SectorManager.SectorType.MainWorld] = sectorId;
            SpawnPoint.spawnPos.Enqueue(shelterPos);

            CreatedSlotIds = new HashSet<string> { slotId };

            SpawnPoint.AfterSpawned += OnSpawned;
            Debug.Log($"[테스트 시작] 새 슬롯 {slotId}: {Character}, 섹터 {sectorId} 쉼터 {shelterPos}, 레벨 {Level}");
            return true;

            void OnSpawned()
            {
                SpawnPoint.AfterSpawned -= OnSpawned;
                SaveWhenSectorLoaded(sectorId).Forget();
            }
        }

        // 시작 섹터가 불러와지면, 그 쉼터에서 쉰 것처럼 한 번 저장한다. 이후로는 원래 저장·불러오기 그대로다.
        private static async UniTaskVoid SaveWhenSectorLoaded(int sectorId)
        {
            var timeout = TimeSpan.FromSeconds(15);
            var start = DateTime.Now;
            while (!GameManager.SectorMag.loadedSectors.ContainsKey(sectorId))
            {
                if (DateTime.Now - start > timeout || GameManager.instance.Player == null)
                {
                    Debug.LogError($"[테스트 시작] 섹터 {sectorId}가 불러와지지 않아 저장하지 못했습니다. 쉼터 좌표가 섹터 트리거 안에 있는지 확인하세요. 저장은 쉼터나 F10 \"지금 위치 저장\"으로 할 수 있습니다.");
                    return;
                }

                await UniTask.Yield();
            }

            // 맵 구역 진입(장소 이름) 등 위치 기반 처리가 한 번 돌고 나서 저장
            await UniTask.DelayFrame(3, PlayerLoopTiming.FixedUpdate);
            if (GameManager.instance.Player == null) return;

            if (CheatManager2.SaveAtCurrentPosition(sectorId))
            {
                Debug.Log($"[테스트 시작] 섹터 {sectorId} 쉼터에서 저장 완료. 이어서 하려면 테스트 시작 창에서 '불러오기'로 이 슬롯([테스트])을 고르세요.");
            }
        }

        // 이전에 테스트 시작으로 만든 슬롯을 저장 목록과 저장 폴더에서 지운다.
        private static void DeletePreviousTestSlots()
        {
            foreach (var id in CreatedSlotIds)
            {
                // 타이틀의 슬롯 삭제와 같은 함수(저장 목록에서 빼기). 이 함수는 슬롯 파일을 남기므로 파일도 지운다.
                GameManager.Slot.DeleteSlot(id);
                ES3.DeleteFile(SaveManager.SlotFileName(id));

                // 슬롯별 미니맵 이미지 (Map.GetFileName: MapImg{슬롯}-{맵번호}_Reveal/Color.png)
                foreach (var png in Directory.GetFiles(Application.persistentDataPath, $"MapImg{id}-*.png"))
                {
                    File.Delete(png);
                }
                Debug.Log($"[테스트 시작] 이전 테스트 슬롯 삭제 {id}");
            }

            CreatedSlotIds = new HashSet<string>();
        }

        // 타이틀의 불러오기(UI_SaveSlot.ChooseSlot → SlotManager.LoadSlot)와 같은 함수를 부른다.
        private static bool StartLoadSlot()
        {
            string slotId = LoadSlotId;
            bool exists = DataAccess.GameData.Data.SlotDatas.Any(x => x.SlotId == slotId);
            if (string.IsNullOrEmpty(slotId) || !exists)
            {
                Debug.LogError($"[테스트 시작] 불러올 슬롯({slotId})이 저장 목록에 없어 타이틀부터 시작합니다. 새 슬롯으로 시작하면 이전 테스트 슬롯은 지워집니다. WinterSpring/테스트 시작 창에서 슬롯을 다시 골라 주세요.");
                return false;
            }

            Debug.Log($"[테스트 시작] 슬롯 불러오기 {slotId}");
            GameManager.Slot.LoadSlot(slotId);
            return true;
        }
    }
}
#endif
