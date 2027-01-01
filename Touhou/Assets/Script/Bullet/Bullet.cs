using System;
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
        [SerializeField] float _damage = 1;
        [SerializeField] int _appearTicks = 5;
        [SerializeField] bool _bombproof;
        public bool Bombproof {get; set;}

        SpriteRenderer _sprite;
        Vector3 _baseScale;
        float _baseAlpha;
        int _age;

        public float Damage => _damage;

        float _spin;

        public float Angle {get; set;}
        public float Speed {get; set;}
        public float Acceleration {get; set;}
        public float MinSpeed {get; set;}
        public float MaxSpeed {get; set;}
        public float AngularVelocity {get; set;}

        const float AppearScale = 3f;

        public override bool CollisionEnabled => _age >= _appearTicks;

        void Awake()
        {
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _baseScale = _sprite.transform.localScale;
            _baseAlpha = _sprite.color.a;
        }

        internal void Init(float angle, float speed)
        {
            Bombproof = _bombproof;
            Angle = angle;
            Speed = speed;
            Acceleration = 0f;
            MinSpeed = 0f;
            MaxSpeed = float.PositiveInfinity;
            AngularVelocity = 0f;
            _spin = 0f;
            UpdateRotation();
            _age = 0;
            UpdateAppear();
        }

        protected override void Tick()
        {
            if(_age < _appearTicks)
            {
                _age++;
                UpdateAppear();
            }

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

        void UpdateAppear()
        {
            float t = _appearTicks > 0 ? (float)_age / _appearTicks : 1f;

            _sprite.transform.localScale = _baseScale * Mathf.Lerp(AppearScale, 1f, t);

            Color color = _sprite.color;
            color.a = _baseAlpha * t;
            _sprite.color = color;
        }

        public override void OnCollide(SimObject other)
        {
            if(other is not Enemy enemy) return;
            enemy.TakeDamage(_damage);
            Despawn();
        }

        void Reset() => SetCollision(CollisionLayer.EnemyBullet, CollisionLayer.None);
    }
}
