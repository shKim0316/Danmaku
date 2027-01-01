using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Stage1/Gompang_Small")]
    public class Gompang_Small : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            Vector2 start = owner.Position;

            await owner.MoveTo(new Vector2(start.x, 2.5f), 40);

            await owner.Delay(30);

            Simulation.Fire("RedBall", owner.Position, owner.AngleToplayer(), 0.06f);

            await owner.Delay(60);

            await owner.MoveTo(start, 40);
            owner.Despawn();
        }
    }
}
