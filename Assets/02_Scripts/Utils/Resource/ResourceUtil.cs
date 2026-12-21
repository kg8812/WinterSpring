using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;
using Apis.Utilities.DesignPatterns;

namespace Apis.Utilities.AssetLoading
{
    /// <summary>
    ///     애셋 로드 진입점.
    ///     핸들의 소유와 해제는 전적으로 AssetScope가 담당하므로,
    ///     호출부에서 Addressables.Release를 직접 호출해서는 안 된다.
    /// </summary>
    public static class ResourceUtil
    {
        private static SceneManifestTable _sceneManifests;

        /// <summary>
        ///     주소가 어느 스코프 것인지 모를 때 쓰는 경로. lifetime이 가리키는 스코프로 바로 로드하며,
        ///     그 주소가 실제로는 다른 스코프에 이미 있어도(예: 씬 프리로드) 찾아주지 않고 새로 로드한다.
        ///     스코프를 미리 아는 주소는 <see cref="Load{T}(AssetAddress)"/>를 써서 중복 로드를 피할 것.
        /// </summary>
        public static T Load<T>(string path, AssetLifetime lifetime = AssetLifetime.Global) where T : Object
        {
            return AssetRegistry.Of(lifetime).Load<T>(path);
        }

        /// <summary>
        ///     주소에 스코프가 이미 선언돼 있으므로 Scene/Global을 라이브로 뒤지지 않고 그 스코프로 직행한다.
        ///     씬 프리로드가 같은 주소를 다른 스코프에 올려놔도 이 선언이 우선한다.
        /// </summary>
        public static T Load<T>(AssetAddress address) where T : Object
        {
            return AssetRegistry.Of(address.Lifetime).Load<T>(address.Path);
        }

        public static T[] LoadAll<T>(string label, AssetLifetime lifetime = AssetLifetime.Global) where T : Object
        {
            return AssetRegistry.Of(lifetime).LoadAll<T>(label);
        }

        public static UniTask<T> LoadAsync<T>(string path, CancellationToken ct = default,
            AssetLifetime lifetime = AssetLifetime.Global) where T : Object
        {
            return AssetRegistry.Of(lifetime).LoadAsync<T>(path, ct);
        }

        public static UniTask<T> LoadAsync<T>(AssetAddress address, CancellationToken ct = default) where T : Object
        {
            return AssetRegistry.Of(address.Lifetime).LoadAsync<T>(address.Path, ct);
        }

        /// <summary>
        ///     프리팹은 스코프가 핸들 하나로 보유하고, 인스턴스는 순수 Unity 오브젝트로 생성한다.
        ///     인스턴스마다 Addressables 핸들이 생기지 않으므로 풀링과 충돌하지 않으며,
        ///     인스턴스 파기는 Object.Destroy만으로 충분하다.
        /// </summary>
        public static GameObject Instantiate(string path, Transform parent = null,
            AssetLifetime lifetime = AssetLifetime.Global)
        {
            return InstantiateFrom(Load<GameObject>(path, lifetime), parent);
        }

        public static GameObject Instantiate(AssetAddress address, Transform parent = null)
        {
            return InstantiateFrom(Load<GameObject>(address), parent);
        }

        private static GameObject InstantiateFrom(GameObject prefab, Transform parent)
        {
            if (prefab == null) return null;

            var go = Object.Instantiate(prefab);
            if (parent != null) go.transform.SetParent(parent);

            var index = go.name.IndexOf("(Clone)", StringComparison.Ordinal);
            if (index > 0)
                go.name = go.name[..index];

            return go;
        }

        #region 프리로드 / 정리

        public static UniTask InitializeAsync(CancellationToken ct = default)
        {
            return AssetScope.InitializeAsync(ct);
        }

        /// <summary>
        ///     매니페스트에 등록된 애셋을 모두 올리고, 풀도 함께 채운다.
        /// </summary>
        public static async UniTask PreloadAsync(PreloadManifest manifest, IProgress<float> progress = null,
            AssetLifetime lifetime = AssetLifetime.Global, CancellationToken ct = default)
        {
            if (manifest == null)
            {
                progress?.Report(1f);
                return;
            }

            var scope = AssetRegistry.Of(lifetime);

            await scope.PreloadLabelsAsync(manifest.labels, null, ct);
            await scope.PreloadAddressesAsync(manifest.addresses, null, ct);

            foreach (var entry in manifest.prewarm)
            {
                if (string.IsNullOrEmpty(entry.address)) continue;

                // LoadAsync를 먼저 호출해 프리팹을 먼저 비동기로 캐시에 올려둬야 PrewarmPool의 동기 Load가 캐시 히트로 끝난다.
                // 순서를 바꾸면 WaitForCompletion으로 프레임이 멈추고, SyncLoaded 진단에도 오탐으로 찍힌다.
                await scope.LoadAsync<GameObject>(entry.address, ct);
                IObjectFactory.PrewarmPool(entry.address, Mathf.Max(1, entry.count), lifetime);
                await UniTask.NextFrame(ct);
            }

            progress?.Report(1f);
        }

        /// <summary>씬 전용 애셋을 Scene 스코프로 올린다. 로딩 화면이 씬을 활성화하기 직전에 호출한다.</summary>
        public static UniTask PreloadSceneAsync(string sceneName, IProgress<float> progress = null,
            CancellationToken ct = default)
        {
            var manifest = _sceneManifests != null ? _sceneManifests.Find(sceneName) : null;

            if (manifest == null && _sceneManifests != null)
                Debug.Log($"[ResourceUtil] No preload manifest registered for scene '{sceneName}'.");

            return PreloadAsync(manifest, progress, AssetLifetime.Scene, ct);
        }

        /// <summary>씬별 매니페스트 표를 등록한다. Initializer가 시작 시 한 번 호출한다.</summary>
        public static void RegisterSceneManifests(SceneManifestTable table)
        {
            _sceneManifests = table;
        }

        /// <summary>
        ///     프리로드되지 않아 동기 로드된 주소 목록과, 게임 도중 새로 생성된 풀 오브젝트 목록을 출력한다. 매니페스트 작성용.
        /// </summary>
        public static void LogPreloadReport()
        {
            AssetScope.LogSyncLoadReport();
            IObjectFactory.LogPoolReport();
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // 플레이를 멈추거나 게임을 종료할 때 리포트를 자동으로 남긴다. 에디터에서는 플레이 모드 종료 시 호출된다.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void HookReportOnQuit()
        {
            Application.quitting -= LogPreloadReport;
            Application.quitting += LogPreloadReport;
        }
#endif

        /// <summary>
        ///     씬 전용 애셋과, 그 애셋으로 만든 풀 오브젝트를 정리한다. 씬 전환 직전에 호출한다.
        ///     Global 프리팹으로 만든 풀 오브젝트는 다음 씬에서도 재사용하도록 남겨둔다.
        /// </summary>
        public static void ReleaseSceneAssets()
        {
            IObjectFactory.ReleaseScenePool();
            AssetRegistry.ReleaseScene();
        }

        #endregion
    }
}
