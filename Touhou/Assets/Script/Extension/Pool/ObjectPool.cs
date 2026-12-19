using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Danmaku
{
    public static class ObjectPool
    {
        //풀 내 오브젝트 하나의 정보
        sealed class Entry
        {
            public Group Group;
            public GameObject Instance;
            public Component Main;
            public ISpawned[] Spawned;
            public IDespawned[] Despawned;
            public bool InPool;
        }

        //오브젝트별 풀의 정보
        sealed class Group
        {
            public Transform Root;
            public Vector3 OriginScale;
            public readonly Stack<Entry> Stack = new Stack<Entry>();
        }

        static readonly Dictionary<GameObject, Group> _groups = new Dictionary<GameObject, Group>();
        static readonly Dictionary<GameObject, Entry> _entries = new Dictionary<GameObject, Entry>();
        static Transform _root;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            _groups.Clear();
            _entries.Clear();
            _root = null;
        }

        public static T Spawn<T>(T prefab, Vector3 pos, Quaternion rotation) where T : Component
        {
            EnsureRoot();

            Entry entry = Take(prefab.gameObject);

            T result = entry.Main as T;
            if(result == null)
            {
                result = entry.Instance.GetComponent<T>();
                if(result == null)
                {
                    Debug.LogError($"[ObjectPool] {prefab.name}의 루트에 {typeof(T).Name} 컴포넌트가 없습니다.");
                    Store(entry);
                    return null;
                }
                entry.Main = result;
            }

            Transform instance = entry.Instance.transform;
            instance.SetPositionAndRotation(pos, rotation);
            instance.localScale = entry.Group.OriginScale;
            entry.Instance.SetActive(true);
            entry.InPool = false;

            for(int i = 0; i < entry.Spawned.Length; i++)
            {
                entry.Spawned[i].OnSpawned();
            }
            return result;
        }

        public static void Despawn(Component instance)
        {
            if(instance == null) return;
            
            GameObject go = instance.gameObject;
            if(!_entries.TryGetValue(go, out Entry entry))
            {
                Object.Destroy(go);
                return;
            }
            if(entry.InPool)
            {
                Debug.LogWarning($"[ObjectPool] 이미 풀에 있는 객체를 Despawn 했습니다 : {go.name}", go);
                return;
            }

            entry.InPool = true;
            for(int i=0; i<entry.Despawned.Length; i++)
            {
                entry.Despawned[i].OnDespawned();
            }
            Store(entry);
        }

        public static void Prewarm(Component prefab, int count)
        {
            EnsureRoot();
            Group group = GetGroup(prefab.gameObject);
            for(int i=0; i<count; i++)
            {
                Store(Create(prefab.gameObject, group));
            }
        }

        //풀 전체 정리 (씬 변경 시 호출)
        public static void Clear()
        {
            if(_root != null) {Object.Destroy(_root.gameObject);}
            Reset();
        }

        static void EnsureRoot()
        {
            if(_root != null) return;

            Reset();
            _root = new GameObject("[ObjectPool]").transform;
        }

        static Group GetGroup(GameObject prefab)
        {
            if(!_groups.TryGetValue(prefab, out Group group))
            {
                group = new Group
                {
                    Root = new GameObject($"[Pool] {prefab.name}").transform,
                    OriginScale = prefab.transform.localScale
                };
                group.Root.SetParent(_root, false);
                _groups.Add(prefab, group);
            }
            return group;
        }

        static Entry Take(GameObject prefab)
        {
            Group group = GetGroup(prefab);
            while(group.Stack.Count > 0)
            {
                Entry entry = group.Stack.Pop();
                if(entry.Instance != null) return entry;

                _entries.Remove(entry.Instance);
            }

            return Create(prefab, group);
        }

        static Entry Create(GameObject prefab, Group group)
        {
            GameObject go = Object.Instantiate(prefab, group.Root);
            var entry = new Entry
            {
                Group = group,
                Instance = go,
                Spawned = go.GetComponentsInChildren<ISpawned>(true),
                Despawned = go.GetComponentsInChildren<IDespawned>(true)
            };
            _entries.Add(go, entry);
            return entry;
        }

        static void Store(Entry entry)
        {
            entry.InPool = true;
            entry.Instance.SetActive(false);
            entry.Group.Stack.Push(entry);
        }
    }
}