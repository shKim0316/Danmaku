using System;
using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace Danmaku
{
    public static class PoolAsset
    {
        static readonly Dictionary<string, GameObject> _prefabs = new Dictionary<string, GameObject>();
        static readonly List<AsyncOperationHandle<GameObject>> _handles = new List<AsyncOperationHandle<GameObject>>();

        public static int LoadedCount => _prefabs.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            _prefabs.Clear();
            _handles.Clear();
        }

        public static bool IsLoaded(string key) => _prefabs.ContainsKey(key);

        public static UniTask PreLoadAsync(params string[] keys)
        {
            return PreLoadAsync(keys, null);
        }

        public static async UniTask PreLoadAsync(IReadOnlyList<string> keys, IProgress<float> progress)
        {
            var pending = new List<KeyValuePair<string, AsyncOperationHandle<GameObject>>>();
            for(int i=0; i<keys.Count; i++)
            {
                string address = keys[i];
                string name = Path.GetFileNameWithoutExtension(address);
                if(string.IsNullOrEmpty(name) || _prefabs.ContainsKey(name)) continue;
                pending.Add(new KeyValuePair<string, AsyncOperationHandle<GameObject>>(name, Addressables.LoadAssetAsync<GameObject>(address)));
            }

            for(int i=0; i<pending.Count; i++)
            {
                string key = pending[i].Key;
                AsyncOperationHandle<GameObject> handle = pending[i].Value;
                while(!handle.IsDone) await UniTask.Yield();

                if(handle.Status == AsyncOperationStatus.Succeeded && handle.Result != null)
                {
                    _prefabs[key] = handle.Result;
                    _handles.Add(handle);
                }
                else
                {
                    Debug.LogError($"[PoolAsset] : 프리팹을 불러오지 못했습니다 : {key}");
                    Addressables.Release(handle);
                }
                progress?.Report((i + 1f) / pending.Count);
            }

            progress?.Report(1f);
        }

        public static async UniTask PreloadLabelAsync(string label, IProgress<float> progress = null)
        {
            AsyncOperationHandle<IList<IResourceLocation>> location = 
                Addressables.LoadResourceLocationsAsync(label, typeof(GameObject));
            while(!location.IsDone) {await UniTask.Yield();}

            var keys = new List<string>();

            if(location.Status == AsyncOperationStatus.Succeeded)
            {
                for(int i=0; i<location.Result.Count; i++)
                {
                    keys.Add(location.Result[i].PrimaryKey);
                }
            }
            else
            {
                Debug.LogError($"[PoolAsset] : 라벨을 찾지 못했습니다 : {label}");
            }
            Addressables.Release(location);

            await PreLoadAsync(keys, progress);
        }

        public static T GetPrefab<T>(string key) where T : Component
        {
            if(!_prefabs.TryGetValue(key , out GameObject prefab))
            {
                Debug.LogError($"[PoolAsset] : 불러오지 않은 프리팹입니다 : {key}");
                return null;
            }
            if(!prefab.TryGetComponent(out T component))
            {
                Debug.LogError($"[PoolAsset] : {key}에 {typeof(T).Name} 컴포넌트가 없습니다.");
                return null;
            }
            return component;
        }

        public static T Spawn<T>(string key, Vector3 position, Quaternion rotation) where T : Component
        {
            T prefab = GetPrefab<T>(key);
            return prefab != null ? ObjectPool.Spawn(prefab, position, rotation) : null;
        }

        public static void Despawn(Component instance)
        {
            ObjectPool.Despawn(instance);
        }

        public static void Prewarm<T>(string key, int count) where T : Component
        {
            T prefab = GetPrefab<T>(key);
            if(prefab != null){ObjectPool.Prewarm(prefab, count);}
        }

        public static void ReleaseAll()
        {
             for (int i = 0; i < _handles.Count; i++)
            {
                if (_handles[i].IsValid()) Addressables.Release(_handles[i]);
            }
            _handles.Clear();
            _prefabs.Clear();
        }
    }
}
