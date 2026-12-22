using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Apis.Actors.Monsters;
using Apis.Utilities;
using Apis.Utilities.DesignPatterns;
using Apis.Utilities.Managers;
using Apis.Utilities.Units;
using EventType = Apis.Utilities.EventType;

namespace Apis.UI.SubItems
{
    /// <summary>
    /// F10 치트 창의 몬스터 목록. 고르면 플레이어 앞에 소환한다.
    /// 소환은 섹터가 몬스터를 불러올 때(Sector.LoadMonsters)와 같은 Factory를 쓰지만, 섹터에 등록하지 않으므로
    /// 처치 기록(monsterKilled)이 저장되지 않아 슬롯에 영향이 없다.
    /// 목록은 몬스터 표 중 프리팹 주소가 있는 것만, 번호 순서로 보여 준다.
    /// </summary>
    public class UI_CheatMonsterPage : UI_CheatItemPage
    {
        private const string AddressPrefix = "Prefabs/Components/MonsterComponent/";
        private const float SpawnDistance = 3f;

        public Button removeAllButton;
        public TextMeshProUGUI spawnedCountText;

        /// <summary>이 창으로 소환해서 아직 살아 있는 몬스터. 죽으면 빠진다(죽은 몬스터는 풀로 돌아가 다른 곳에서 다시 쓰일 수 있음)</summary>
        private static readonly List<Monster> spawned = new();

        protected override string ActionWord => "소환";

        protected override void Awake()
        {
            base.Awake();
            removeAllButton.onClick.RemoveAllListeners();
            removeAllButton.onClick.AddListener(() =>
            {
                int count = spawned.Count;
                RemoveAll();
                RefreshSpawnedCount();
                GetComponentInParent<Apis.Debugging.CheatManager2>()?.ShowStatus($"소환한 몬스터 {count}마리 제거");
            });
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            RefreshSpawnedCount();
        }

        private void RefreshSpawnedCount()
        {
            spawned.RemoveAll(x => x == null || !x.gameObject.activeInHierarchy);
            spawnedCountText.text = $"이 창으로 소환한 몬스터: {spawned.Count}마리";
        }

        protected override List<Entry> GetEntries()
        {
            return MonsterModel.monsterDict
                .Where(x => HasPrefab(x.Key))
                .OrderBy(x => x.Key)
                .Select(x => new Entry(x.Key, string.IsNullOrEmpty(x.Value.monsterName)
                    ? "(이름 없음)"
                    : x.Value.monsterName))
                .ToList();
        }

        // 프리팹을 불러오지 않고 주소가 등록돼 있는지만 본다(표에는 있지만 프리팹이 없는 정예·보스 몬스터가 있음)
        private static bool HasPrefab(int monsterId)
        {
            string address = AddressPrefix + monsterId;
            return Addressables.ResourceLocators.Any(locator => locator.Locate(address, typeof(GameObject), out _));
        }

        protected override void AddItem(int monsterId)
        {
            var player = GameManager.instance.ControllingEntity;
            if (player == null) return;

            Vector2 pos = (Vector2)player.transform.position + new Vector2(player.DirectionScale * SpawnDistance, 1f);
            Monster monster = GameManager.Factory.Get<Monster>(FactoryManager.FactoryType.Monster, AddressPrefix + monsterId, pos);
            if (monster == null) return;

            spawned.Add(monster);
            monster.AddEvent(EventType.OnDeath, OnSpawnedDeath);
            RefreshSpawnedCount();
        }

        private static void OnSpawnedDeath(EventParameters param)
        {
            if (param.user is not Monster monster) return;

            monster.RemoveEvent(EventType.OnDeath, OnSpawnedDeath);
            spawned.Remove(monster);
        }

        public static void RemoveAll()
        {
            foreach (var monster in spawned.Where(x => x != null && x.gameObject.activeInHierarchy))
            {
                monster.RemoveEvent(EventType.OnDeath, OnSpawnedDeath);
                monster.ReturnToPool();
            }
            spawned.Clear();
        }
    }
}
