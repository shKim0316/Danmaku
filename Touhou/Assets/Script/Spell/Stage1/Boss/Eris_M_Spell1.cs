using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Eris/Eris_M_Spell1")]
    public class Eris_M_Spell1 : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            int bulletCount = 10;
            float radius = 1f;
            float startSpeed = 0.2f;
            float endSpeed = 0.03f; 
            float brake = 0.015f;

            await owner.MoveTo(new Vector2(0f,2.5f), 48);
            await owner.Delay(60);

            while(true)
            {
                for(int wave=0; wave<8; wave++)
                {
                    float startAngle = Random.Range(0f, 360f);
                    Vector2 center = owner.Position + Random.insideUnitCircle * radius;  // 링마다 다른 중심

                    for(int i=0; i<bulletCount; i++)
                    {
                        Bullet bullet = Simulation.Fire("RedBall", center, startAngle + 360f / bulletCount * i, startSpeed);
                        bullet.Acceleration = -brake;
                        bullet.MinSpeed = endSpeed;
                    }

                    await owner.Delay(10);
                }

                await owner.Delay(30);
                await owner.MoveTo(new Vector2(Random.Range(-2.5f, 2.5f), Random.Range(2f, 3.5f)), 60);
            }
        }

        async UniTask Wander(Enemy owner)
        {
            while(true)
            {
                await owner.Delay(90);
                await owner.MoveTo(new Vector2(Random.Range(-2.7f, 2.7f), Random.Range(2f, 3.5f)), 60);
            }
        }
    }
}
