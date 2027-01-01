using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    public class Enemy : SimObject
    {
        [SerializeField] float _maxHp = 20f;
        protected float _hp;

        public float Angle {get; set;}
        public float Speed {get; set;}
        public bool Invincible {get; set;}
        public bool Casting {get; set;}

        CancellationTokenSource _cardCts;

        protected override CancellationToken WaitToken => _cardCts != null ? _cardCts.Token : DespawnToken;

        protected override void OnSpawn()
        {
            Casting = false;
            _hp = _maxHp;
            Angle = -90;
            Speed = 0f;
        }

        protected override void OnDespawn()
        {
            StopCard();
        }

        protected override void Tick()
        {
            if(Speed == 0f) return;
            float rad = Angle * Mathf.Deg2Rad;
            Position += new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * Speed;
        }

        public void Move(float angle, float speed)
        {
            Angle = angle;
            Speed = speed;
        }

        public async UniTask MoveTo(Vector2 target, int ticks)
        {
            Speed = 0f;
            Vector2 start = Position;
            if(target != start) Angle = ToAngle(target - start);

            for(int i=1; i<=ticks; i++)
            {
                await NextFrame();
                Position = Vector2.Lerp(start, target, Mathf.SmoothStep(0f,1f,(float)i / ticks));
            }
        }

        public async UniTask TurnTo(float angle, int ticks)
        {
            float start = Angle;
            for(int i=1; i<=ticks; i++)
            {
                await NextFrame();
                Angle = Mathf.Lerp(start, angle, (float)i / ticks);
            }
        }

        public void Play(SpellCard card)
        {
            StopCard();
            if(card == null) return;
            _cardCts = CancellationTokenSource.CreateLinkedTokenSource(DespawnToken);
            card.Run(this).Forget();
        }

        protected void StopCard()
        {
            Speed = 0f;
            Invincible = false;
            Casting = false;
            if(_cardCts == null) return;
            _cardCts.Cancel();
            _cardCts.Dispose();
            _cardCts = null;
        }

        public virtual void TakeDamage(float amount)
        {
            if(!IsAlive || Invincible) return;
            _hp -= amount;
            if(_hp <= 0) Death();
        }

        public virtual void Death()
        {
            Despawn();
        }

        public float ToAngle(Vector2 d) => Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

        public float AngleToplayer()
        {
            Player player = Simulation.Player;
            if(player == null || !player.IsAlive) return -90f;
            return ToAngle(player.Position - Position);
        }

        void Reset()
        {
            SetCollision(CollisionLayer.Enemy, CollisionLayer.None);
        }
    }
}
