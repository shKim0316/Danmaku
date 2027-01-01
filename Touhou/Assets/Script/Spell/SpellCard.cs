using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    public abstract class SpellCard : ScriptableObject
    {
        public virtual int InvincibleTicks => 48;
        public abstract UniTask Run(Enemy owner);
    }
}
