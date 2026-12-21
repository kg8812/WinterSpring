using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Apis.Debugging;
using Apis.Utilities;
using Apis.Utilities.Managers;

namespace Apis.UI.SubItems
{

    public abstract class UI_CheatItemPage : MonoBehaviour
    {
        int currentPage;
        int maxPage;

        public GameObject pageItemsParent;
        public Button leftArrow;
        public Button rightArrow;
        public TextMeshProUGUI pageText;
        public Button backButton;
    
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

        List<Entry> wholeItemList = new();
        private readonly CustomQueue<Button> pageItems = new();

        private CheatManager2 manager;
    
        protected virtual void Awake()
        {
            leftArrow.onClick.RemoveAllListeners();
            leftArrow.onClick.AddListener(() =>
            {
                if (maxPage <= 1) return;
                SetPage(currentPage - 1);
            });
            rightArrow.onClick.RemoveAllListeners();
            rightArrow.onClick.AddListener(() =>
            {
                if (maxPage <= 1) return;
                SetPage(currentPage + 1);
            });
        }

        protected virtual void OnEnable()
        {
            SetWholeItems();
            currentPage = 1;
            SetPage(currentPage);
        }
    
        void SetWholeItems()
        {
            wholeItemList = GetEntries();
            maxPage = Mathf.Max(1, (wholeItemList.Count + 11) / 12); // 12개씩, 나누어떨어질 때 빈 페이지가 생기지 않게
        }
    
        protected abstract List<Entry> GetEntries();

        void SetPage(int page)
        {
            if (page > maxPage)
            {
                currentPage = 1;
            }
            else if (page < 1)
            {
                currentPage = maxPage;
            }
            else
            {
                currentPage = page;
            }

            pageText.text = $"{currentPage}/{maxPage}";
            SetPageItems();
        }

        void SetPageItems()
        {
            int remains = Mathf.Clamp(wholeItemList.Count - (currentPage - 1) * 12, 0, wholeItemList.Count);

            int itemShowCount = Mathf.Clamp(remains, 0, 12);

            while (itemShowCount > pageItems.Count)
            {
                pageItems.Enqueue(GameManager.UI.MakeUI<Button>("BaseButton",pageItemsParent.transform));
            }

            while (itemShowCount < pageItems.Count)
            {
                GameManager.UI.ReturnUI(pageItems.Dequeue().gameObject);
            }

            for (int i = 0; i < itemShowCount; i++)
            {
                int temp = (currentPage - 1) * 12 + i;
                pageItems[i].GetComponentInChildren<TextMeshProUGUI>().text = wholeItemList[temp].name;
                pageItems[i].onClick.RemoveAllListeners();
                pageItems[i].onClick.AddListener(() => AddItem(wholeItemList[temp].id));
            }
        }

        protected abstract void AddItem(int itemId);
    }
}
