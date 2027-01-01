using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    public enum BossExit
    {
        Leave,      // 퇴장
        Destroy,    // 파괴
    }

    [Serializable]
    public class BossLife
    {
        public int Hp = 600;
        [Range(0f, 1f)] public float SpellRatio = 0.33f;

        public SpellCard Normal;
        public int NormalTime = 2700;

        public string SpellName;
        public SpellCard Spell;
        public int SpellTime = 2700;
    }

    public class Boss : Enemy
    {
        const float SpellGuard = 1f/3f;

        [SerializeField] string _bossName;
        [SerializeField] Sprite _background;

        [SerializeField] List<BossLife> _lives;
        [SerializeField] Vector2 _startPosition = new Vector2(0f, 2.5f);
        [SerializeField] bool _autoStart = true;
        [SerializeField] BossExit _exit = BossExit.Destroy;

        public string DisplayName {get; set;}
        public Sprite Background => _background;
        public string SpellName {get; private set;}
        public int LivesLeft => _lives.Count - _lifeIndex - 1;
        public int TimeLeft => _fighting && _timeLimit > 0 ? Mathf.Clamp(_endFrame - Simulation.Frame, 0, _timeLimit) : -1;

        int _lifeIndex;
        int _timeLimit;
        int _endFrame;

        public bool ShowGauge {get; private set;}
        public float SpellMark {get; private set;}

        bool _ready;

        bool _fighting;
        float _lifeHp = 1;
        float _endHp;
        float _damageRate = 1f;

        int _invincibleUntil;

        public float HpRatio => _hp / _lifeHp;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            _fighting = false;
            _ready = false;
            ShowGauge = false;
            SpellName = null;
            DisplayName = _bossName;
            _lifeIndex = 0;
            if(Simulation.Boss == null) Simulation.Boss = this;
            Flow().Forget();
        }

        protected override void OnDespawn()
        {
            base.OnDespawn();
            LeaveHud();
        }

        void LeaveHud()
        {
            if(Simulation.Boss == this) Simulation.Boss = null;
        }

        async UniTask Flow()
        {
            await MoveTo(_startPosition, 40);
            _ready = true;
            if(!_autoStart) return;

           await Battle();
           await Defeated();
        }

        public async UniTask Battle()
        {
            while(!_ready) await SimTask.NextFrame(DespawnToken);

            ShowGauge = true;
            for(int i=0; i<_lives.Count; i++)
            {
                _lifeIndex = i;

                BossLife life = _lives[i];
                _lifeHp = life.Hp;
                _hp = life.Hp;
                int spellHp = life.Spell != null ? Mathf.RoundToInt(life.Hp * life.SpellRatio) : 0;
                SpellMark = life.Normal != null ? spellHp / _lifeHp : 0f;

                if(life.Normal != null) await Fight(life.Normal, spellHp, life.NormalTime, 1f);
                if(life.Spell != null)
                {
                    SpellName = life.SpellName;
                    await Fight(life.Spell, 0, life.SpellTime, life.Normal == null ? 1f : SpellGuard);
                    SpellName = null;
                }
            }
            ShowGauge = false;
            LeaveHud();
        }

        async UniTask Fight(SpellCard card, int endHp, int timeLimit, float damageRate)
        {
            _endHp = endHp;
            _damageRate = damageRate;
            _invincibleUntil = Simulation.Frame + card.InvincibleTicks;
            _fighting = true;
            Play(card);

            _timeLimit = timeLimit;
            _endFrame = _invincibleUntil + timeLimit;
            while(_hp > endHp && (timeLimit <= 0 || Simulation.Frame < _endFrame))
            {
                await SimTask.NextFrame(DespawnToken);
            }

            _fighting = false;
            StopCard();
            _hp = endHp;
            Simulation.ClearBullets(CollisionLayer.EnemyBullet, true);
        }

        public override void TakeDamage(float amount)
        {
            if(!IsAlive || !_fighting || Invincible || Simulation.Frame < _invincibleUntil) return;
            _hp = Mathf.Max(_endHp, _hp - amount * _damageRate);
        }

        public virtual async UniTask Defeated()
        {
            switch (_exit)
            {
                case BossExit.Leave : await MoveAway(); break;
                case BossExit.Destroy : await Explode(); break;
            }
            Despawn();
        }

        async UniTask MoveAway()
        {
            await Delay(60);
            float side = Position.x < Simulation.Bounds.center.x ? -1f : 1f;
            await MoveTo(Position + new Vector2(side * 5f, 5f), 90);
        }

        async UniTask Explode()
        {
            float angle = UnityEngine.Random.Range(0f,360f);
            Move(angle, 0.01f);
            await Delay(80);
        }
    }
}