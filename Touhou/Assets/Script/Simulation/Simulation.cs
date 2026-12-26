using System.Threading;
using UnityEngine;

namespace Danmaku
{
    public static class Simulation
    {
        static SimList _entities;
        static SimScheduler _scheduler;

        public static bool IsRunning { get; private set; }
        public static int Frame {get; private set;}

        public static void Begin()
        {
            Frame = 0;
            _entities = new SimList(1024);
            _scheduler = new SimScheduler();
            IsRunning = true;
        }
        public static void End()
        {
            IsRunning = false;
            _entities = null;
            _scheduler = null;
        }

        internal static FrameWait DelayFrame(int frames, CancellationToken token)
        {
            return new FrameWait(_scheduler, Frame + Mathf.Max(1,frames), token);
        }

        public static T Spawn<T>(T prefab, Vector2 position) where T : SimObject
        {
            T entity = ObjectPool.Spawn(prefab, position, Quaternion.identity);
            entity.EnterSimulation(position);
            entity.ApplyToTransform();
            _entities.Add(entity);
            return entity;
        }

        public static T Spawn<T>(string key, Vector2 position) where T : SimObject
        {
            T Prefab = PoolAsset.GetPrefab<T>(key);
            return Prefab != null ? Spawn(Prefab, position) : null;
        }

        public static void Step()
        {
            Frame++;
            _entities.BeginFrame();
            _entities.Tick();
            _scheduler.Run(Frame);
            _entities.ApplyToTransforms();
            _entities.Sweep();
        }
    }
}