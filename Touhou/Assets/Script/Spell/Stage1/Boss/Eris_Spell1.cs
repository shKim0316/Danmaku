using Cysharp.Threading.Tasks;
using Danmaku;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Spell/Eris/Eris_Spell1")]
    public class Eris_Spell1 : SpellCard
    {
        public override async UniTask Run(Enemy owner)
        {
            int interval = 4;           
            int period = 240;           
            float swing = 30f;          
            Rect b = Simulation.Bounds;

            await owner.MoveTo(new Vector2(0f, 2.5f), 48);
            await owner.Delay(60);

            Wander(owner).Forget();

            for(int tick=0; ; tick+=interval)
            {
                float wind = Mathf.Sin(tick * Mathf.PI * 2f / period) * swing;
                Vector2 position = new Vector2(Random.Range(b.xMin, b.xMax), b.yMax + 0.3f);

                Simulation.Fire("RedBall", position, -90f - wind, Random.Range(0.035f, 0.055f));
                await owner.Delay(interval);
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
