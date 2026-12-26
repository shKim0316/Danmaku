using Danmaku;
using UnityEngine;

namespace Danmaku
{
    public enum BulletRotationMode
    {
        Direction,
        Fixed,
        Spin,    
    }

    public sealed class Bullet : SimObject
    {
        [SerializeField] BulletRotationMode _rotationMode;
        [SerializeField] float _rotationOffset;
        [SerializeField] float _spinPerTick = 6;
        [SerializeField] float _despawnMargin = 0.5f;
        [SerializeField] CollisionLayer _layer = CollisionLayer.EnemyBullet;
        [SerializeField] int _damage = 1;

        public int Damage => _damage;

        float _spin;

        public float Angle {get; set;}
        public float Speed {get; set;}
        public float Acceleration {get; set;}
        public float MinSpeed {get; set;}
        public float MaxSpeed {get; set;}
        public float AngularVelocity {get; set;}

        internal void Init(float angle, float speed)
        {
            Angle = angle;
            Speed = speed;
            Acceleration = 0f;
            MinSpeed = 0f;
            MaxSpeed = float.PositiveInfinity;
            AngularVelocity = 0f;
            _spin = 0f;
            UpdateRotation();
        }

        protected override void Tick()
        {
            if(Acceleration != 0f) Speed = Mathf.Clamp(Speed + Acceleration, MinSpeed, MaxSpeed);
            Angle += AngularVelocity;

            float rad = Angle * Mathf.Deg2Rad; 
            Position += new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * Speed;

            _spin += _spinPerTick;
            UpdateRotation();

            if(Simulation.IsOutside(Position, _despawnMargin)) Despawn();
        }

        void UpdateRotation()
        {
            switch (_rotationMode)
            {
                case BulletRotationMode.Direction : Rotation = Angle + _rotationOffset; break;
                case BulletRotationMode.Spin : Rotation = _spin + _rotationOffset; break;
                default : Rotation = _rotationOffset; break;
            }
        }

        void Reset() => SetCollision(CollisionLayer.EnemyBullet, CollisionLayer.None);
    }
}
