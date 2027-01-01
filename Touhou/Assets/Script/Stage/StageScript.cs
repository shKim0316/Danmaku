using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Danmaku
{
    public abstract class StageScript : ScriptableObject
    {
        public abstract UniTask Run();

        protected static FrameWait Delay(int frames) => SimTask.DelayFrame(frames, CancellationToken.None);

        protected static void Spawn(string key, Vector2 position)
        {
            Simulation.Spawn<Enemy>(key, position);
        }

        protected static async UniTask WaitClear()
        {
            while(Simulation.HasEnemy()) await Delay(1);
        }

        protected static async UniTask Talk(Dialogue dialogue, params (string Key, System.Action Run)[] events)
        {
            Simulation.ClearBullets(CollisionLayer.EnemyBullet, true);
            var done = new HashSet<string>();

            if(dialogue != null)
            {
                foreach(DialogueLine line in dialogue.Lines)
                {
                    if(!string.IsNullOrEmpty(line.Event)) Fire(line.Event);

                    Simulation.Line = line;
                    await Delay(10);
                    while(!NextPressed()) await Delay(1);
                }
                Simulation.Line = null;
            }

            foreach(var e in events)
                if(!done.Contains(e.Key)) Fire(e.Key);

            void Fire(string key)
            {
                done.Add(key);
                bool found = false;
                foreach(var e in events)
                {
                    if(e.Key != key) continue;
                    e.Run();
                    found = true;
                }
                if(!found) Debug.LogWarning($"[Talk] 스테이지에 '{key}' 이벤트가 없습니다.");
            }
        }

        protected static Boss SpawnBoss(string key, Vector2 position) => Simulation.Spawn<Boss>(key, position);

        static bool NextPressed() => Keyboard.current != null && Keyboard.current.zKey.wasPressedThisFrame;
    }
}
