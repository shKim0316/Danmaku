using UnityEngine;

namespace Danmaku
{
    public readonly struct SimRef<T> where T : SimObject
    {
        readonly T _target;
        readonly int _id;

        public SimRef(T target)
        {
            _target = target;
            _id = target != null ? target.Id : 0;
        }
        
        public T Value => _target != null && _target.Id == _id && _target.IsAlive ? _target : null;
    }
}
