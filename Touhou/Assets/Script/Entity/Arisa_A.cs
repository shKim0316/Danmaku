using UnityEngine;

namespace Danmaku
{
    public class Arisa_A : Player
    {
        [SerializeField] int _mainInterval = 4;
        [SerializeField] int _subInterval = 8;
        [SerializeField] float _followRate = 0.15f;
        [SerializeField] SubLayer[] _layouts =
        {
            new SubLayer
            {
                Normal = new [] {new Vector2(0f, 0.7f)},
                Focus = new [] {new Vector2(0f, 0.5f)},
            },
            new SubLayer
            {
                Normal = new [] {new Vector2(-0.7f, 0f),
                                new Vector2(0.7f, 0f)},
                Focus = new [] {new Vector2(-0.3f, 0.5f),
                                new Vector2(0.3f, 0.5f)},
            },
            new SubLayer
            {
                Normal = new [] {new Vector2(-0.7f, 0f), new Vector2(0f, 0.7f), new Vector2(0.7f, 0f)},
                Focus = new [] {new Vector2(-0.4f, 0.4f), new Vector2(0f, 0.6f), new Vector2(0.4f, 0.4f)},
            },
            new SubLayer
            {
                Normal = new[] { new Vector2(-1.1f, -0.2f), new Vector2(-0.5f, 0.3f), new Vector2(0.5f, 0.3f), new Vector2(1.1f, -0.2f) },
                Focus  = new[] { new Vector2(-0.6f, 0.3f), new Vector2(-0.2f, 0.6f), new Vector2(0.2f, 0.6f), new Vector2(0.6f, 0.3f) },
            },
        };

        int _nextMain;
        int _nextSub;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            _nextMain = 0;
            _nextSub = 0;
        }

        protected override void MoveSubs()
        {
            if(Subs.Count == 0) return;

            SubLayer layout = _layouts[Subs.Count - 1];
            Vector2[] targets = IsFocused ? layout.Focus : layout.Normal;

            for(int i=0; i<Subs.Count; i++)
            {
                Subs[i].Position = Vector2.Lerp(Subs[i].Position, Position + targets[i], _followRate);
            }
        }

        protected override void Shoot()
        {
            //main
            if(Ready(ref _nextMain, _mainInterval))
            {
                Simulation.Fire("Arisa_MainShoot",Position + Vector2.left*0.18f + Vector2.up * 0.5f, 90f, 0.4f);
                Simulation.Fire("Arisa_MainShoot",Position - Vector2.left*0.18f + Vector2.up * 0.5f, 90f, 0.4f);
            }

            //sub
            if(Ready(ref _nextSub, _subInterval))
            {
                foreach(SubShooter sub in Subs) Simulation.Fire("Arisa_MainShoot", sub.Position, 90f, 0.4f);
            }
        }
    }
}