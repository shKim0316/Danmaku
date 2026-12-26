using System.Threading;
using UnityEngine;

namespace Danmaku
{
    public abstract class SimObject : MonoBehaviour
    {
        Transform _transform;

        public bool IsAlive {get; private set;}

        public Vector2 Position {get; set;}
        public float Rotation {get; protected set;}

        protected virtual void OnSpawn() {}
        protected abstract void Tick();
        protected virtual void OnDespawn() {}

        public FrameWait Delay(int frames) => SimTask.DelayFrame(frames, DespawnToken);
        public FrameWait NextFrame() => SimTask.NextFrame(DespawnToken);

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
            if(_transform == null) _transform = transform;

            IsAlive = true;
            Position = position;
            Rotation = 0f;
            OnSpawn();
        }

        internal void RunTick() => Tick();
        internal void ExitSimulation() => OnDespawn();
        
        internal void ApplyToTransform()
        {
            _transform.SetPositionAndRotation(Position, Quaternion.Euler(0f,0f,Rotation));
        }
    }
}
