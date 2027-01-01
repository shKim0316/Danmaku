using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Stage1/Gompang_Curve")]
    public class Gompang_Curve : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            float speed = 0.06f;
            float turnY = 2.5f;
            int despawnDelay = 300;
            int shotTick = 30;
            float endAngle = owner.Position.x < Simulation.Bounds.center.x ? 0f : -180f;
            int fallTicks = Mathf.RoundToInt((owner.Position.y - turnY) / speed);

            owner.Move(-90f, speed);
            await owner.Delay(shotTick);
            Simulation.Fire("RedBall", owner.Position, owner.AngleToplayer(), 0.06f);

            await owner.Delay(fallTicks - shotTick);
            await owner.TurnTo(endAngle, 30);
            
            await owner.Delay(despawnDelay);
            owner.Despawn();
        }
    }
}
