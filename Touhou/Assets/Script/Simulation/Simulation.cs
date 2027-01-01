using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace Danmaku
{
    public static class Simulation
    {
        static SimList _entities;
        static SimList _danmaku;
        static SimScheduler _scheduler;

        static readonly Dictionary<Collider2D, SimObject> _byCollider = new Dictionary<Collider2D, SimObject>();
        static readonly List<Collider2D> _hits = new List<Collider2D>(64);
        static readonly ContactFilter2D _fillter = new ContactFilter2D {useTriggers = true};

        public static Rect Bounds {get; private set;}

        public static bool IsRunning { get; private set; }
        public static int Frame {get; private set;}

        public static Player Player {get; internal set;}
        public static Boss Boss {get; internal set;}
        public static DialogueLine Line {get; internal set;}
        public static bool IsTalking => Line != null;

        public static void Begin(Rect bounds)
        {
            Frame = 0;
            Bounds = bounds;
            Line = null;
            Boss = null;
            _entities = new SimList(64);
            _danmaku = new SimList(1024);
            _scheduler = new SimScheduler();
            _byCollider.Clear();
            IsRunning = true;
        }
        public static void End()
        {
            Line = null;
            Boss = null;
            IsRunning = false;
            _entities = null;
            _danmaku = null;
            _scheduler = null;
            Player = null;
            _byCollider.Clear();
        }

        public static bool IsOutside(Vector2 p, float margin)
        {
            return p.x < Bounds.xMin - margin || p.x > Bounds.xMax + margin
                || p.y < Bounds.yMin - margin || p.y > Bounds.yMax + margin;
        }

        public static Bullet Fire(string key, Vector2 position, float angle, float speed)
        {
            Bullet prefab = PoolAsset.GetPrefab<Bullet>(key);
            if(prefab == null) return null;

            Bullet bullet = ObjectPool.Spawn(prefab, position, Quaternion.identity);
            bullet.EnterSimulation(position);
            bullet.Init(angle, speed);
            bullet.ApplyToTransform();
            RegisterCollider(bullet);
            _danmaku.Add(bullet);
            return bullet;
        }

        public static T Spawn<T>(T prefab, Vector2 position) where T : SimObject
        {
            T entity = ObjectPool.Spawn(prefab, position, Quaternion.identity);
            entity.EnterSimulation(position);
            entity.ApplyToTransform();
            RegisterCollider(entity);
            _entities.Add(entity);
            return entity;
        }

        public static T Spawn<T>(string key, Vector2 position) where T : SimObject
        {
            T Prefab = PoolAsset.GetPrefab<T>(key);
            return Prefab != null ? Spawn(Prefab, position) : null;
        }

        public static void ClearBullets(CollisionLayer layers, bool includeBombproof = false)
        {
            for(int i=0; i<_danmaku.Count; i++)
            {
                if((_danmaku[i].Layer & layers) == 0) continue;
                if(!includeBombproof && _danmaku[i] is Bullet { Bombproof: true }) continue;
                _danmaku[i].Despawn();
            }
        }

        internal static FrameWait DelayFrame(int frames, CancellationToken token)
        {
            return new FrameWait(_scheduler, Frame + Mathf.Max(1,frames), token);
        }

        public static void Step()
        {
            Frame++;
            _entities.BeginFrame();
            _danmaku.BeginFrame();

            _entities.Tick();
            _danmaku.Tick();

            _scheduler.Run(Frame);

            _entities.ApplyToTransforms();
            _danmaku.ApplyToTransforms();

            Collide();

            _danmaku.Sweep();
            _entities.Sweep();
        }

        static void RegisterCollider(SimObject obj)
        {
            if(obj.Collider != null) _byCollider[obj.Collider] = obj;
        }

        static void Collide()
        {
            Physics2D.SyncTransforms();
            FindHits(_entities);
            FindHits(_danmaku);
        }

        static void FindHits(SimList receivers)
        {
            int receiverCount = receivers.Count;

            for(int i=0; i<receiverCount; i++)
            {
                SimObject receiver = receivers[i];
                if(receiver.HitMask == CollisionLayer.None || receiver.Collider == null) continue;
                if(!receiver.IsAlive || !receiver.CollisionEnabled) continue;

                int count = receiver.Collider.Overlap(_fillter, _hits);
                for(int h=0; h<count; h++)
                {
                    if(!receiver.IsAlive || !receiver.CollisionEnabled) break;

                    if(!_byCollider.TryGetValue(_hits[h], out SimObject other)) continue;
                    if(!other.IsAlive || !other.CollisionEnabled) continue;
                    if((receiver.HitMask & other.Layer) == 0) continue;

                    receiver.OnCollide(other);
                }
            }
        }

        public static bool HasEnemy()
        {
            for(int i=0; i<_entities.Count; i++)
            {
                if(_entities[i].IsAlive && _entities[i] is Enemy) return true;
            }
            return false;
        }
    }
}