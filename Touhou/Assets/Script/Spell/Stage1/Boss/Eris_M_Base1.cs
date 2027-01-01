using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Eris/Eris_M_Base1")]
    public class Eris_M_Base1 : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            int bulletCount = 16;
            int interval = 20;
            float speed = 0.04f;

            float side = 1f;

            await owner.Delay(40);

            while(true)
            {
                owner.MoveTo(new Vector2(side * 2.5f, owner.Position.y), 100).Forget();

                float startAngle = Random.Range(0f, 360f);
                for(int j=0; j<5; j++)
                {
                    for(int i=0; i<bulletCount; i++)
                        Simulation.Fire("RedBall", owner.Position, startAngle + 360f / bulletCount * i, speed);
                    await owner.Delay(interval);
                }

                await owner.Delay(90);
                side = -side;
            }
        }
    }
}
