using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Apis.Items;
using Apis.Items.Inventories;
using Apis.Save;
using Apis.Skills.Players.SkillTrees;
using Apis.UI;
using Apis.UI.Elements;
using Apis.UI.TabMenu;
using Apis.Utilities.Managers;

namespace Apis.Debugging
{
    /// <summary>
    /// F10 치트 창(에디터·개발 빌드). 위쪽 탭으로 화면을 고르고, 아래 상태 줄에 마지막 결과를 보여 준다.
    /// 목록 탭(무기·장신구·마법·몬스터)은 UI_CheatItemPage를 상속한 각 탭이 맡는다. 기존 탭 메뉴(UI_TabMenu)처럼 하위 UI로 등록하고,
    /// 탭을 바꿀 때 UI_HeaderMenu_nton과 같은 순서로 OnClose/OnOpen을 부른다(키 조작 없이 마우스 전용이라 헤더 컨트롤러는 쓰지 않음).
    /// 나머지 탭(패널에 UI_FocusContent 없음)은 켜고 끄기만 하고, 그 버튼은 프리팹에서 이 클래스의 public 함수를 부른다.
    /// </summary>
    public class CheatManager2 : UI_Scene
    {
        [Serializable]
        public class Tab
        {
            public Button button;
            public GameObject panel;
            /// <summary>패널의 UI_FocusContent(목록 탭). 버튼만 있는 탭은 null</summary>
            [NonSerialized] public UI_FocusContent content;
        }

        [SerializeField] private List<Tab> tabs = new();
        [SerializeField] private Color tabNormalColor = new(0.18f, 0.21f, 0.25f);
        [SerializeField] private Color tabSelectedColor = new(0.29f, 0.44f, 0.65f);

        [SerializeField] private TextMeshProUGUI statusText;

        [SerializeField] private TMP_InputField soulInput;
        [SerializeField] private TMP_InputField lobbySoulInput;
        [SerializeField] private TMP_InputField levelInput;
        [SerializeField] private TextMeshProUGUI levelCurrentText;
        [SerializeField] private TextMeshProUGUI invenPreventText;

        /// <summary>
        /// 주르르 보스 처치 기록. Sector20023의 아레나 클리어 트리거(TaskActivation)가 완료로 만들고,
        /// 아레나 입구·출구 트리거는 이 작업이 끝나지 않았을 때만 동작한다(useTaskCondition) → 지우면 다시 싸울 수 있다
        /// </summary>
        private const int JururuBossClearTask = 2202;

        /// <summary>다시 열 때 마지막으로 보던 탭을 연다</summary>
        private static int lastTab;

        public override void Init()
        {
            base.Init();

            for (int i = 0; i < tabs.Count; i++)
            {
                int index = i;
                // TryGetComponent: 없으면 진짜 null을 줘서 아래 null 비교가 그대로 맞음
                tabs[i].panel.TryGetComponent(out tabs[i].content);
                if (tabs[i].content != null) AddSubItem(tabs[i].content);
                tabs[i].button.onClick.RemoveAllListeners();
                tabs[i].button.onClick.AddListener(() => SelectTab(index));
            }

            soulInput.onSubmit.AddListener(_ => AddSoulFromInput());
            lobbySoulInput.onSubmit.AddListener(_ => AddLobbySoulFromInput());
            levelInput.onSubmit.AddListener(_ => ApplyLevelFromInput());
        }

        protected override void Activated()
        {
            base.Activated();
            statusText.text = "";
            soulInput.text = "";
            lobbySoulInput.text = "";
            levelInput.text = "";
            RefreshTexts();
            SelectTab(lastTab);
        }

        private void SelectTab(int index)
        {
            lastTab = Mathf.Clamp(index, 0, tabs.Count - 1);
            for (int i = 0; i < tabs.Count; i++)
            {
                Tab tab = tabs[i];
                bool selected = i == lastTab;
                tab.button.image.color = selected ? tabSelectedColor : tabNormalColor;
                if (selected || !tab.panel.activeSelf) continue;

                tab.panel.SetActive(false);
                if (tab.content != null) tab.content.OnClose();
            }

            Tab current = tabs[lastTab];
            if (current.content != null) current.content.OnOpen();
            current.panel.SetActive(true);
        }

        public void ShowStatus(string message)
        {
            statusText.text = message;
            Debug.Log($"[치트] {message}");
        }

        private void RefreshTexts()
        {
            levelCurrentText.text = $"지금 {GameManager.instance.Level}";
            invenPreventText.text = UITab_Inventory.UsePrevent ? "켜짐 (이동 막음)" : "꺼짐";
        }

        private static bool TryReadInt(TMP_InputField input, out int value)
        {
            bool ok = int.TryParse(input.text.Trim(), out value);
            input.text = "";
            return ok;
        }

        // ── 플레이어 ──

        public void AddSoul(int amount)
        {
            GameManager.instance.Soul += amount;
            ShowStatus($"원념 +{amount} (지금 {GameManager.instance.Soul})");
        }

        public void AddLobbySoul(int amount)
        {
            GameManager.instance.LobbySoul += amount;
            ShowStatus($"온기의 잔재 +{amount} (지금 {GameManager.instance.LobbySoul})");
        }

        public void AddSoulFromInput()
        {
            if (TryReadInt(soulInput, out int amount)) AddSoul(amount);
        }

        public void AddLobbySoulFromInput()
        {
            if (TryReadInt(lobbySoulInput, out int amount)) AddLobbySoul(amount);
        }

        public void ApplyLevelFromInput()
        {
            if (!TryReadInt(levelInput, out int level)) return;

            GameManager.instance.Level = level;
            GameManager.instance.Exp = 0;
            RefreshTexts();
            ShowStatus($"레벨 {level}");
        }

        public void ActivateSkills()
        {
            DataAccess.TaskData.ActivateTask(102);
            DataAccess.TaskData.ActivateTask(103);
            GameManager.instance.Player.ResetActiveSkill();
            GameManager.instance.Player.ResetPassiveSkill();
            ShowStatus("액티브·패시브 스킬 해금");
        }

        // 모든 캐릭터의 스킬트리를 해금한다. (스킬트리 줍기 아이템과 같은 방식: 해금 목록에 추가, 장착은 탭에서)
        public void UnlockAllSkillTrees()
        {
            int count = UnlockAllSkillTreesStatic();
            ShowStatus($"스킬트리 {count}개 해금");
        }

        public static int UnlockAllSkillTreesStatic()
        {
            var trees = SkillTreeDatas.GetSkillTreeList();
            trees.ForEach(x => SkillTreeDatas.activatedIndex.Add(x.Index));
            return trees.Count;
        }

        public void ResetPlayer()
        {
            var p = GameManager.instance.Player;
            if (p == null) return;

            p.ForcedResetState();
            ShowStatus("플레이어 상태 초기화");
        }

        // ── 이동·저장 ──

        // 테스트 섹터(Sector99001) 쉼터 옆으로 옮긴다. 테스트 섹터의 포탈로 보스방에 간 뒤 돌아올 때 쓴다
        public void WarpToTestSector()
        {
            SectorWarp.WarpToTestSector();
            CloseOwn();
        }

        /// <summary>
        /// 주르르 보스 처치 기록을 지우고 보스방을 새로 불러와 다시 싸울 수 있게 한다.
        /// 보스는 씬에 직접 놓여 있어 섹터를 다시 불러와야 살아난다. 기록은 보스방이 내려간 뒤에 지운다
        /// (보스방에 있는 채로 지우면 그 자리에서 입구 트리거가 켜져 죽은 보스로 보스전이 시작됨)
        /// </summary>
        public void RetryJururuBoss()
        {
            SectorWarp.WarpFresh(SectorWarp.JururuBossSectorId, SectorWarp.JururuBossPosition,
                () => DataAccess.TaskData.DeActivateTask(JururuBossClearTask));
            CloseOwn();
        }

        // 쉼터에서 쉰 것처럼 지금 위치를 저장한다. 불러오면 이 위치에서 시작한다.
        // 쉼터와 달리 체력 회복·몬스터 부활은 하지 않는다.
        public void SaveHere()
        {
            int sectorId = GameManager.SectorMag.CurEnteredSector;
            ShowStatus(SaveAtCurrentPosition(sectorId)
                ? $"지금 위치 저장 (섹터 {sectorId})"
                : "저장 실패 (콘솔 확인)");
        }

        public static bool SaveAtCurrentPosition(int sectorId)
        {
            if (GameManager.instance.Player == null || sectorId <= 0)
            {
                Debug.LogError($"[치트] 저장 실패: 플레이어가 없거나 섹터 번호가 없음({sectorId})");
                return false;
            }

            if (GameManager.Save.currentSlotData.slotId == "0")
            {
                Debug.LogError("[치트] 저장 실패: 임시 슬롯(\"0\")은 저장되지 않음. 타이틀이나 테스트 시작 창에서 슬롯을 만들어 시작해야 함");
                return false;
            }

            // ShelterObject.OnInteract의 저장 부분과 같은 순서
            GameManager.SectorMag.SetLastShelter();
            GameManager.SectorMag.CurrentSectors[SectorManager.SectorType.MainWorld] = sectorId;
            GameManager.instance.SaveSlot();
            Debug.Log($"[치트] 저장: 섹터 {sectorId}, 위치 {GameManager.instance.ControllingEntity.transform.position}");
            return true;
        }

        // ── 기타 ──

        public void ToggleInvenPrevent()
        {
            UITab_Inventory.UsePrevent = !UITab_Inventory.UsePrevent;
            RefreshTexts();
            ShowStatus($"인벤 이동 막기 {(UITab_Inventory.UsePrevent ? "켬" : "끔")}");
        }

        public void ResetScene()
        {
            CloseOwn();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// 인벤토리 저장·불러오기 확인용 (테스트 씬 포함 어디서나).
        /// 파일은 건드리지 않고, 지금 인벤토리를 저장 데이터로 만든 뒤 비우고 그 데이터로 다시 채운다.
        /// 실제 슬롯 불러오기와 같은 코드(InvenSaveData.OnLoaded)를 탄다. 플레이어·스킬 트리 데이터는 그대로 둔다.
        /// </summary>
        public void InvenSaveLoadTest()
        {
            var data = new InvenSaveData();
            data.BeforeSave();
            int saved = data.WeaponsEquip.Count + data.WeaponsInven.Count + data.AccEquip.Count + data.AccInven.Count;
            data.OnLoaded();

            int loaded = 0;
            foreach (var inven in new[]
                     {
                         InvenManager.instance.AttackItem.Invens[InvenType.Equipment],
                         InvenManager.instance.AttackItem.Invens[InvenType.Storage],
                         InvenManager.instance.Acc.Invens[InvenType.Equipment],
                         InvenManager.instance.Acc.Invens[InvenType.Storage],
                     })
            {
                foreach (Item item in inven.Slots)
                {
                    if (item != null) loaded++;
                }
            }

            if (saved == loaded)
            {
                ShowStatus($"인벤 저장→불러오기: {saved}개 저장, {loaded}개 복원");
            }
            else
            {
                Debug.LogError($"[치트] 인벤 저장→불러오기: {saved}개 저장했는데 {loaded}개만 복원됨");
                ShowStatus($"인벤 저장→불러오기 실패: {saved}개 저장, {loaded}개만 복원");
            }
        }
    }
}
