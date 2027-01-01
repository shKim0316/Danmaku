using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [CreateAssetMenu(menuName = "Danmaku/Stage/Stage1")]
    public class Stage1 : StageScript
    {
        [SerializeField] Dialogue _bossDialogue;
        [SerializeField] Dialogue _clearDialogue;

        const float Left = -1f;
        const float Right = 1f;
        const float middle = 0f;

        public override async UniTask Run()
        {
            await Delay(90);

            Drops().Forget();
            await Delay(400);

            //TODO : 스테이지 이름 연출

            await Delay(180);

            Curves(Left).Forget();
            await Delay(140);

            Curves(Right).Forget();
            await Delay(140);

            Big(Right);
            await Delay(120);

            Curves(Right).Forget();
            await Delay(140);

            Curves(Left).Forget();
            await Delay(140);

            Big(Left);
            await Delay(120);

            Drops().Forget();
            await Delay(400);

            Curves(Right).Forget();
            await Delay(80);

            Curves(Left).Forget();
            await Delay(80);

            Curves(Right * 2/3f).Forget();
            await Delay(80);

            Curves(Left * 2/3f).Forget();
            await Delay(80);

            Curves(Right * 1/3f).Forget();
            await Delay(80);

            Curves(Left * 1/3f).Forget();
            await Delay(150);

            Big(middle);
            await Delay(40);

            Curves(Left).Forget();
            await Delay(60);

            Curves(Right).Forget();
            await Delay(120);
            
            SmallDrop().Forget();
            await Delay(300);

            Spawn("Eris_M", new Vector2(Simulation.Bounds.xMin - 1f, Simulation.Bounds.yMax + 1f));
            await WaitClear();

            Drops().Forget();
            await Delay(360);

            Big(Left);
            Big(Right);
            await Delay(120);

            Drops().Forget();
            await Delay(20);
            Drops().Forget();
            await Delay(360);

            SmallDrop().Forget();
            await Delay(480);

            await WaitClear();
            await BossBattle();
        }

        async UniTask Drops()
        {
            Rect b = Simulation.Bounds;

            for(int i=0; i<8; i++)
            {
                float x = Random.Range(b.xMin + 0.4f, b.xMax - 0.4f);
                Spawn("Gompang_Drop", new Vector2(x, b.yMax + 1f));
                await Delay(40);
            }
        }

        async UniTask Curves(float side)
        {
            for(int i=0; i<5; i++)
            {
                Spawn("Gompang_Curve", Top(side * 3f));
                await Delay(25);
            }
        }

        void Big(float x)
        {
            Spawn("Gompang_Big", Top(x * 2f));
        }

        async UniTask SmallDrop()
        {
            Spawn("Gompang_Small", Top(0));
            await Delay(25);

            for(int i=1; i<5; i++)
            {
                Spawn("Gompang_Small", Top(-i));
                Spawn("Gompang_Small", Top(i));
                await Delay(25);
            }
        }

        async UniTask BossBattle()
        {
            Boss eris = null;
            await Talk(_bossDialogue, ("BossEnter", () => eris = SpawnBoss("Eris", Top(2.5f))));

            await eris.Battle();
            await eris.Defeated();
            await Talk(_clearDialogue);
        }

        Vector2 Top(float x) => new Vector2(x, Simulation.Bounds.yMax + 1f);
    }
}
