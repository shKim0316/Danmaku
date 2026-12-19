using UnityEngine;

namespace Danmaku
{
    public interface ISpawned
    {
        void OnSpawned();
    }

    public interface IDespawned
    {
        void OnDespawned();
    }

    public interface IObjectPool
    {
        T Spawn<T>(T prefab, Vector3 pos, Quaternion rotation) where T : Component;
        void Despawn(Component instance);
        void Prewarm(Component prefab, int count);
    }
}