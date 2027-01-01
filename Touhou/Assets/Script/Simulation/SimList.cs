using System.Collections.Generic;
using UnityEngine;

namespace Danmaku
{
    internal sealed class SimList
    {
        readonly List<SimObject> _items;
        int _tickCount;

        public int Count => _items.Count;
        public SimObject this[int index] => _items[index];

        public SimList(int capacity) {_items = new List<SimObject>(capacity);}

        const float DepthStep = 0.001f;

        public void Add(SimObject item) => _items.Add(item);

        public void BeginFrame() => _tickCount = _items.Count;

        public void Tick()
        {
            for(int i=0; i< _tickCount; i++)
            {
                if(_items[i].IsAlive) _items[i].RunTick();
            }
        }

        public void ApplyToTransforms()
        {
            for(int i=0; i<_items.Count; i++)
            {
                if(_items[i].IsAlive) _items[i].ApplyToTransform(-i * DepthStep);
            }
        }

        public void Sweep()
        {
            int write = 0;
            for(int i=0; i<_items.Count; i++)
            {
                SimObject item = _items[i];
                if(item.IsAlive)
                {
                    _items[write++] = item;
                    continue;
                }
                item.ExitSimulation();
                ObjectPool.Despawn(item);
            }
            _items.RemoveRange(write, _items.Count - write);
        }
    }
}
