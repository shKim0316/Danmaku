using System.Threading;
using UnityEngine;

namespace Danmaku
{
    public abstract class SimObject : MonoBehaviour
    {
        static int _nextId;
        public int Id {get; private set;}
        Transform _transform;
        internal Collider2D Collider {get; private set;}

        [SerializeField] CollisionLayer _layer;
        [SerializeField] CollisionLayer _hitMask;

        public bool IsAlive {get; private set;}

        public Vector2 Position {get; set;}
        public float Rotation {get; protected set;}

        protected virtual void OnSpawn() {}
        protected abstract void Tick();
        protected virtual void OnDespawn() {}

        protected virtual CancellationToken WaitToken => DespawnToken;
        public FrameWait Delay(int frames) => SimTask.DelayFrame(frames, WaitToken);
        public FrameWait NextFrame() => SimTask.NextFrame(WaitToken);

        CancellationTokenSource _despawnCts;
        public CancellationToken DespawnToken
        {
            get
            {
                if(!IsAlive) return new CancellationToken(true);
                if(_despawnCts == null) _despawnCts = new CancellationTokenSource();
                return _despawnCts.Token;
            }
        }
        public void Despawn()
        {
            IsAlive = false;
            if(_despawnCts == null) return;

            _despawnCts.Cancel();
            _despawnCts.Dispose();
            _despawnCts = null;
        }

        internal void EnterSimulation(Vector2 position)
        {
            if(_transform == null)
            {
                _transform = transform;
                Collider = GetComponent<Collider2D>();
            }

            Id = ++_nextId;
            IsAlive = true;
            Position = position;
            Rotation = 0f;
            OnSpawn();
        }

        internal void RunTick() => Tick();
        internal void ExitSimulation() => OnDespawn();
        
        internal void ApplyToTransform(float z = 0f)
        {
            _transform.SetPositionAndRotation(new Vector3(Position.x, Position.y, z), Quaternion.Euler(0f,0f,Rotation));
        }

        public virtual CollisionLayer Layer => _layer;
        public virtual CollisionLayer HitMask => _hitMask;
        public virtual bool CollisionEnabled => true;
        public virtual void OnCollide(SimObject other) { }

        protected void SetCollision(CollisionLayer layer, CollisionLayer hitMask)
        {
            _layer = layer;
            _hitMask = hitMask;
        }
    }
}
