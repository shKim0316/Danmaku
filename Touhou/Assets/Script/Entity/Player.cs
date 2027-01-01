using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Danmaku
{
    [Serializable]
    public class SubLayer
    {
        public Vector2[] Normal;
        public Vector2[] Focus;    
    }

    public abstract class Player : SimObject
    {
        static readonly int MovingId = Animator.StringToHash("Moving");

        [SerializeField] float _speed = 0.08f;
        [SerializeField] float _focusSpeed = 0.035f;
        [SerializeField] int _invincibleTicks = 120;
        [SerializeField] Rect _body = new Rect(-0.25f, -0.4f, 0.5f, 0.8f);
        [SerializeField] string _subKey = "";
        [SerializeField] int _subCount = 2;
        [SerializeField] Animator _animator;
        [SerializeField] SpriteRenderer _sprite;

        protected readonly List<SubShooter> Subs = new List<SubShooter>();
        int _invincibleUntil;

        public bool IsFocused {get; private set;}

        protected abstract void MoveSubs();
        protected abstract void Shoot();

        protected override void OnSpawn()
        {
            Simulation.Player = this;
            _invincibleUntil = 0;
            IsFocused = false;
            Subs.Clear();
            SetSubCount(_subCount);
        }

        protected override void Tick()
        {
            Keyboard key = Keyboard.current;
            if(key == null) return;

            Move(key);
            MoveSubs();
            if(key.zKey.isPressed && !Simulation.IsTalking) Shoot();
        }

        void Move(Keyboard key)
        {
            Vector2 move = Vector2.zero;
            if(key.leftArrowKey.isPressed) move.x -= 1f;
            if(key.rightArrowKey.isPressed) move.x += 1f;
            if(key.downArrowKey.isPressed) move.y -= 1f;
            if(key.upArrowKey.isPressed) move.y += 1f;

            Animate(move.x);

            IsFocused = key.leftShiftKey.isPressed;
            Vector2 p = Position + move.normalized * (IsFocused ? _focusSpeed : _speed);
            Rect b = Simulation.Bounds;
            Position = new Vector2(Mathf.Clamp(p.x, b.xMin - _body.xMin, b.xMax - _body.xMax), Mathf.Clamp(p.y, b.yMin - _body.yMin, b.yMax - _body.yMax));
        }

        void Animate(float x)
        {
            _animator.SetBool(MovingId, x != 0f);
            _sprite.flipX = x < 0f;
        }

        protected void SetSubCount(int count)
        {
            while(Subs.Count < count)
            {
                SubShooter sub = Simulation.Spawn<SubShooter>(_subKey, Position);
                if(sub == null) return;
                Subs.Add(sub);
            }
            while(Subs.Count > count)
            {
                Subs[Subs.Count - 1].Despawn();
                Subs.RemoveAt(Subs.Count - 1);
            }
        }

        public override void OnCollide(SimObject other)
        {
            if(Simulation.Frame < _invincibleUntil) return;

            _invincibleUntil = Simulation.Frame + _invincibleTicks;
            Simulation.ClearBullets(CollisionLayer.EnemyBullet);
        }

        protected static bool Ready(ref int nextShot, int interval)
        {
            if(Simulation.Frame < nextShot) return false;
            nextShot = Simulation.Frame + interval;
            return true;
        }

        void Reset() => SetCollision(CollisionLayer.Player, CollisionLayer.EnemyBullet | CollisionLayer.Enemy);
    }
}
