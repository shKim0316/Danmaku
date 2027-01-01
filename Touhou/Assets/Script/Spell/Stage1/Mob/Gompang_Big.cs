using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Stage1/Gompang_Big")]
    public class Gompang_Big : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            int bulletCount = 16;
            Vector2 start = owner.Position;
            float startAngle = Random.Range(0f,360f);
            float turn = start.x > Simulation.Bounds.center.x ? 5f : -5f;
            float startSpeed = 0.2f;
            float endSpeed = 0.04f;
            float brake = 0.015f;

            await owner.MoveTo(new Vector2(start.x, 2.5f), 40);

            for(int wave=0; wave<3; wave++)
            {
                for(int i=0; i<bulletCount; i++)
                {
                    Bullet bullet = Simulation.Fire("RedBall", owner.Position, startAngle + 360f / bulletCount * i + wave * turn, startSpeed);
                    bullet.MaxSpeed = startSpeed;
                    bullet.MinSpeed = endSpeed;
                    bullet.Acceleration = -brake;
                }

                await owner.Delay(30);
            }
            
            await owner.Delay(60);

            await owner.MoveTo(start, 40);
            owner.Despawn();
        }
    }
}
