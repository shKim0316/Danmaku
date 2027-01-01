using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Eris/Eris_Spell2")]
    public class Eris_Spell2 : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            float[] heights = { 0.25f, 0.55f, 0.85f };
            Rect b = Simulation.Bounds;
            bool fromLeft = true;

            await owner.MoveTo(new Vector2(0f, 3f), 48);
            await owner.Delay(60);

            while(true)
            {
                foreach(float height in heights)
                {
                    Punch(fromLeft, b.yMax - b.height * height).Forget();
                    await owner.Delay(50);
                }
                await owner.Delay(120);
                fromLeft = !fromLeft;
            }
        }

        async UniTask Punch(bool fromLeft, float y)
        {
            float hidden = 2f;          
            int slowTicks = 40;         
            int holdTicks = 30;
            float rush = 0.004f;
            float maxSpeed = 0.25f;
            float radius = 1.3f;
            int burstCount = 16;

            Rect b = Simulation.Bounds;
            float dir = fromLeft ? 1f : -1f;
            float startX = (fromLeft ? b.xMin : b.xMax) - dir * hidden;
            float wallX = fromLeft ? b.xMax : b.xMin;

            float startSpeed = 2f * hidden / slowTicks;
            Bullet fist = Simulation.Fire("DollFist", new Vector2(startX, y), fromLeft ? 0f : 180f, startSpeed);
            if(fist == null) return;
            fist.Acceleration = -startSpeed / slowTicks;

            await fist.Delay(slowTicks + holdTicks);

            fist.Acceleration = rush;
            fist.MaxSpeed = maxSpeed;
            while((wallX - fist.Position.x) * dir > radius) await fist.NextFrame();

            for(int i=0; i<burstCount; i++)
            Scatter(fist.Position + Random.insideUnitCircle * radius).Forget();

            fist.Despawn();
        }

        async UniTask Scatter(Vector2 position)
        {
            float drift = 0.003f;       
            int waitTicks = 120;        
            float rush = 0.001f;        
            float maxSpeed = 0.08f;

            Bullet bullet = Simulation.Fire("RedBall", position, Random.Range(0f, 360f), drift);
            if(bullet == null) return;

            await bullet.Delay(waitTicks);

            bullet.Acceleration = rush;
            bullet.MaxSpeed = maxSpeed;
        }
    }
}
