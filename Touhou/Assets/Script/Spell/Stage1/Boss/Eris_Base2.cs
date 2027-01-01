using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Eris/Eris_Base2")]
    public class Eris_Base2 : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            int bulletCount = 10;
            int interval = 25;
            float radius = 1f;
            float startSpeed = 0.2f;
            float endSpeed = 0.03f;
            float brake = 0.015f;

            await owner.Delay(60);

            Wander(owner).Forget();

            while(true)
            {
                float startAngle = Random.Range(0f, 360f);
                Vector2 center = owner.Position + Random.insideUnitCircle * radius;

                for(int i=0; i<bulletCount; i++)
                {
                    Bullet bullet = Simulation.Fire("RedBall", center, startAngle + 360f / bulletCount * i, startSpeed);
                    bullet.Acceleration = -brake;
                    bullet.MinSpeed = endSpeed;
                }
                await owner.Delay(interval);
            }
        }

        async UniTask Wander(Enemy owner)
        {
            while(true)
            {
                await owner.Delay(90);
                await owner.MoveTo(new Vector2(Random.Range(-2.7f, 2.7f), Random.Range(2f, 3.5f)), 40);
            }
        }
    }
}
