using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Stage1/Gompang_Drop")]
    public class Gompang_Drop : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            Vector2 start = owner.Position;
            Vector2 center = Simulation.Bounds.center;
            float side = start.x < center.x ? 1f : -1f;

            await owner.MoveTo(start + new Vector2(side * Random.Range(1f, 1.5f), -Simulation.Bounds.height * 0.25f + Random.Range(-0.2f, 0.2f)), 40);

            Simulation.Fire("RedBall", owner.Position, owner.AngleToplayer(), 0.06f);
            await owner.Delay(20);

            await owner.MoveTo(owner.Position + new Vector2(side * 4f, 4f), 90);
            owner.Despawn();
        }
    }
}
