using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Apis.Debugging;
using Apis.UI.Elements;

namespace Apis.UI.SubItems
{
    /// <summary>
    /// F10 치트 창의 목록 탭(무기·장신구·마법·몬스터) 공통 부분: 검색칸 + 스크롤 목록.
    /// 한 줄을 누르면 AddItem을 부르고 창 아래 상태 줄에 결과를 보여 준다.
    /// 목록 내용(GetEntries)과 누르면 할 일(AddItem)은 탭마다 재정의한다.
    /// 기존 탭 메뉴의 탭 내용물과 같은 UI_FocusContent다. CheatManager2가 하위 UI로 등록하고, 탭을 열 때 OnOpen을 부른다.
    /// (프리팹에서 isSubItem·isAlreadyCreated를 켜 둬야 창을 닫을 때 풀로 돌아가지 않는다)
    /// </summary>
    public abstract class UI_CheatItemPage : UI_FocusContent
    {
        public TMP_InputField searchInput;
        public RectTransform listContent;
        /// <summary>한 줄 견본(꺼 둔 채로 둠). 자식 TextMeshProUGUI 두 개 = 번호, 이름</summary>
        public Button rowTemplate;
        public TextMeshProUGUI countText;
        public ScrollRect scrollRect;

        /// <summary>목록 한 칸: 얻을 때 쓰는 번호와 버튼에 보일 이름</summary>
        protected readonly struct Entry
        {
            public readonly int id;
            public readonly string name;

            public Entry(int id, string name)
            {
                this.id = id;
                this.name = name;
            }
        }

        private List<Entry> entries = new();
        private readonly List<Button> rows = new();

        /// <summary>상태 줄에 쓸 동사. 예: "얻음", "소환"</summary>
        protected virtual string ActionWord => "얻음";

        public override void Init()
        {
            base.Init();
            rowTemplate.gameObject.SetActive(false);
            searchInput.onValueChanged.AddListener(_ => ApplyFilter());
        }

        public override void OnOpen()
        {
            base.OnOpen();
            entries = GetEntries();
            BuildRows();
            searchInput.SetTextWithoutNotify("");
            ApplyFilter();
            if (scrollRect != null) scrollRect.verticalNormalizedPosition = 1;
        }

        protected abstract List<Entry> GetEntries();

        protected abstract void AddItem(int itemId);

        private void BuildRows()
        {
            while (rows.Count < entries.Count)
            {
                var row = Instantiate(rowTemplate, listContent);
                rows.Add(row);
            }

            for (int i = 0; i < rows.Count; i++)
            {
                bool used = i < entries.Count;
                rows[i].gameObject.SetActive(used);
                if (!used) continue;

                Entry entry = entries[i];
                var texts = rows[i].GetComponentsInChildren<TextMeshProUGUI>(true);
                texts[0].text = entry.id.ToString();
                texts[1].text = entry.name;
                rows[i].onClick.RemoveAllListeners();
                rows[i].onClick.AddListener(() => OnRowClicked(entry));
            }
        }

        private void ApplyFilter()
        {
            string query = searchInput.text.Trim();
            int shown = 0;
            for (int i = 0; i < entries.Count; i++)
            {
                bool match = query.Length == 0
                             || entries[i].id.ToString().Contains(query)
                             || (entries[i].name != null && entries[i].name.Contains(query));
                rows[i].gameObject.SetActive(match);
                if (match) shown++;
            }

            countText.text = query.Length == 0 ? $"{entries.Count}개" : $"{shown} / {entries.Count}개";
        }

        private void OnRowClicked(Entry entry)
        {
            AddItem(entry.id);
            GetComponentInParent<CheatManager2>()?.ShowStatus($"{entry.name} ({entry.id}) {ActionWord}");
        }
    }
}
