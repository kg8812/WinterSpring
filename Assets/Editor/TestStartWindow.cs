using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Apis.Debugging;
using Apis.Save;
using Apis.Utilities.Managers;

namespace Apis.EditorTools
{
    /// <summary>
    /// 테스트 시작 설정 창. 설정은 TestStart(EditorPrefs)에 저장되고, 플레이하면 Initializer가 읽어 시작한다.
    /// </summary>
    public class TestStartWindow : EditorWindow
    {
        private const string ShelterPrefabPath = "Assets/03_Prefabs/Components/StageObjects/Shelter.prefab";
        private static readonly Regex SectorName = new(@"^Sector(\d+)$");

        private List<int> _shelterSectors = new();
        private List<SlotInfoSaveData> _slots = new();
        private string _slotError;
        private Vector2 _scroll;

        [MenuItem("WinterSpring/테스트 시작")]
        public static void Open()
        {
            GetWindow<TestStartWindow>("테스트 시작");
        }

        private void OnEnable()
        {
            RefreshSectors();
            RefreshSlots();
        }

        private void OnGUI()
        {
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.HelpBox(
                "플레이를 누르면 고른 방식으로 시작합니다. 설정은 이 컴퓨터에만 저장됩니다.\n" +
                "새 테스트 슬롯도 실제 저장 슬롯이라 쉼터·F10 \"지금 위치 저장\"으로 저장되고 타이틀에서도 불러올 수 있습니다.",
                MessageType.Info);

            var mode = (TestStart.Mode)EditorGUILayout.Popup("시작 방식", (int)TestStart.CurrentMode, ModeLabels);
            if (mode != TestStart.CurrentMode) TestStart.CurrentMode = mode;
            EditorGUILayout.LabelField(" ", ModeDescription(mode), EditorStyles.miniLabel);
            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                switch (mode)
                {
                    case TestStart.Mode.NewSlot:
                        DrawNewSlot();
                        break;
                    case TestStart.Mode.LoadSlot:
                        DrawLoadSlot();
                        break;
                }

                EditorGUILayout.Space();
                if (GUILayout.Button("플레이", GUILayout.Height(30)))
                {
                    Play();
                }
            }

            EditorGUILayout.EndScrollView();
        }

        // TestStart.Mode 순서와 같아야 한다
        private static readonly string[] ModeLabels = { "1. 끄기", "2. 새 슬롯", "3. 불러오기" };

        private static string ModeDescription(TestStart.Mode mode) => mode switch
        {
            TestStart.Mode.NewSlot => "테스트 슬롯을 덮어써서(이전 테스트 슬롯 삭제) 고른 섹터의 쉼터에서 새로 시작합니다.",
            TestStart.Mode.LoadSlot => "고른 슬롯을 타이틀 없이 바로 불러옵니다. 테스트 슬롯은 [테스트]로 표시됩니다.",
            _ => "원래대로 타이틀부터 시작합니다.",
        };

        private void DrawNewSlot()
        {
            var character = (PlayerType)EditorGUILayout.EnumPopup("캐릭터", TestStart.Character);
            if (character != TestStart.Character) TestStart.Character = character;

            using (new EditorGUILayout.HorizontalScope())
            {
                var labels = _shelterSectors.Select(x => x.ToString()).ToArray();
                int index = _shelterSectors.IndexOf(TestStart.SectorId);
                int picked = EditorGUILayout.Popup("시작 섹터 (쉼터 있음)", index, labels);
                if (picked >= 0 && picked != index)
                {
                    TestStart.SectorId = _shelterSectors[picked];
                    ReadShelterPosition(TestStart.SectorId);
                }
                if (GUILayout.Button("새로고침", GUILayout.Width(70))) RefreshSectors();
            }

            if (_shelterSectors.Contains(TestStart.SectorId))
            {
                using (new EditorGUILayout.HorizontalScope())
                {
                    bool has = TestStart.TryGetShelterPosition(TestStart.SectorId, out var pos);
                    EditorGUILayout.LabelField("쉼터 좌표", has ? pos.ToString() : "읽지 않음");
                    if (GUILayout.Button("다시 읽기", GUILayout.Width(70))) ReadShelterPosition(TestStart.SectorId);
                }
            }

            if (_shelterSectors.Count == 0)
            {
                EditorGUILayout.HelpBox("빌드 목록에 쉼터가 있는 섹터가 없습니다.", MessageType.Warning);
            }
            else if (!_shelterSectors.Contains(TestStart.SectorId))
            {
                EditorGUILayout.HelpBox("시작 섹터를 골라 주세요.", MessageType.Warning);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("진행 상태", EditorStyles.boldLabel);
            bool skills = EditorGUILayout.Toggle("액티브·패시브 스킬 해금", TestStart.UnlockSkills);
            if (skills != TestStart.UnlockSkills) TestStart.UnlockSkills = skills;
            bool trees = EditorGUILayout.Toggle("스킬트리 전부 해금", TestStart.UnlockAllSkillTrees);
            if (trees != TestStart.UnlockAllSkillTrees) TestStart.UnlockAllSkillTrees = trees;
            int level = EditorGUILayout.IntField("레벨", TestStart.Level);
            if (level != TestStart.Level) TestStart.Level = level;

            EditorGUILayout.HelpBox("튜토리얼을 건너뛰므로 튜토리얼 작업(대화·연출 조건)은 끝나지 않은 상태입니다.", MessageType.None);
        }

        private void DrawLoadSlot()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField("저장 슬롯", EditorStyles.boldLabel);
                if (GUILayout.Button("새로고침", GUILayout.Width(70))) RefreshSlots();
            }

            if (!string.IsNullOrEmpty(_slotError))
            {
                EditorGUILayout.HelpBox(_slotError, MessageType.Warning);
            }

            if (_slots.Count == 0)
            {
                EditorGUILayout.HelpBox("저장된 슬롯이 없습니다. '새 테스트 슬롯'으로 먼저 만들어 주세요.", MessageType.Info);
                return;
            }

            var created = TestStart.CreatedSlotIds;
            foreach (var slot in _slots.OrderByDescending(x => x.LastPlayTime))
            {
                bool selected = slot.SlotId == TestStart.LoadSlotId;
                string tag = created.Contains(slot.SlotId) ? "[테스트] " : "";
                string label = $"{tag}{slot.PlayerType}  Lv{slot.Lv}  플레이 {TimeSpan.FromSeconds(slot.PlayTime):hh\\:mm\\:ss}  " +
                               $"마지막 {slot.LastPlayTime:MM-dd HH:mm}  ({slot.SlotId.Substring(0, Math.Min(8, slot.SlotId.Length))})";
                bool now = EditorGUILayout.ToggleLeft(label, selected);
                if (now && !selected) TestStart.LoadSlotId = slot.SlotId;
            }

            if (_slots.All(x => x.SlotId != TestStart.LoadSlotId))
            {
                EditorGUILayout.HelpBox("불러올 슬롯을 골라 주세요.", MessageType.Warning);
            }
        }

        // 빌드에 등록된 섹터 중 쉼터 프리팹(또는 쉼터 스크립트)이 들어 있는 섹터
        private void RefreshSectors()
        {
            var guids = new List<string>();
            string prefabGuid = AssetDatabase.AssetPathToGUID(ShelterPrefabPath);
            if (!string.IsNullOrEmpty(prefabGuid)) guids.Add(prefabGuid);
            var script = AssetDatabase.FindAssets("ShelterObject t:MonoScript")
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == "ShelterObject");
            if (script != null) guids.Add(AssetDatabase.AssetPathToGUID(script));

            _shelterSectors = new List<int>();
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled) continue;
                var match = SectorName.Match(Path.GetFileNameWithoutExtension(scene.path));
                if (!match.Success || !File.Exists(scene.path)) continue;

                string text = File.ReadAllText(scene.path);
                if (guids.Any(text.Contains))
                {
                    _shelterSectors.Add(int.Parse(match.Groups[1].Value));
                }
            }

            _shelterSectors.Sort();
            Repaint();
        }

        // 섹터 씬을 잠깐 열어 쉼터의 월드 좌표를 읽는다. (섹터는 MainWorld에 덧붙여 불러오므로 씬 안 좌표가 곧 월드 좌표)
        private static void ReadShelterPosition(int sectorId)
        {
            var path = EditorBuildSettings.scenes.Select(x => x.path)
                .FirstOrDefault(x => Path.GetFileNameWithoutExtension(x) == $"Sector{sectorId}");
            if (path == null) return;

            var scene = EditorSceneManager.GetSceneByPath(path);
            bool openedHere = !scene.isLoaded;
            if (openedHere)
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            }

            try
            {
                var shelter = scene.GetRootGameObjects()
                    .SelectMany(x => x.GetComponentsInChildren<Apis.Stages.Objects.ShelterObject>(true))
                    .FirstOrDefault();
                if (shelter == null)
                {
                    Debug.LogError($"[테스트 시작] Sector{sectorId}에서 쉼터를 찾지 못했습니다.");
                    return;
                }

                TestStart.SetShelterPosition(sectorId, shelter.transform.position);
            }
            finally
            {
                if (openedHere)
                {
                    EditorSceneManager.CloseScene(scene, true);
                }
            }
        }

        // 타이틀 슬롯 목록과 같은 데이터(persistent.es3의 GameData.SlotDatas)를 읽는다.
        private void RefreshSlots()
        {
            _slots = new List<SlotInfoSaveData>();
            _slotError = null;
            try
            {
                if (!ES3.FileExists(SaveManager.PersistentFileName)) return;
                var file = new ES3File(SaveManager.PersistentFileName);
                string key = PersistentDataKeys.GetKey(PersistentDataKeys.DataTypes.GameData);
                if (!file.KeyExists(key)) return;
                var data = file.Load<GameSaveData>(key);
                if (data?.SlotDatas != null) _slots = data.SlotDatas.Where(x => x != null).ToList();
            }
            catch (Exception e)
            {
                _slotError = "슬롯 목록을 읽지 못했습니다: " + e.Message;
            }

            Repaint();
        }

        private static void Play()
        {
            if (TestStart.CurrentMode == TestStart.Mode.NewSlot &&
                !TestStart.TryGetShelterPosition(TestStart.SectorId, out _))
            {
                ReadShelterPosition(TestStart.SectorId);
            }

            // 어느 씬이 열려 있든 Init부터 시작해야 Initializer가 테스트 시작을 처리한다.
            var initPath = EditorBuildSettings.scenes.Length > 0 ? EditorBuildSettings.scenes[0].path : null;
            if (initPath != null)
            {
                EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(initPath);
            }

            EditorApplication.isPlaying = true;
        }
    }
}
