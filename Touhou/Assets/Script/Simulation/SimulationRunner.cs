using UnityEngine;

namespace Danmaku
{
    [DefaultExecutionOrder(-100)]
    public sealed class SimulationRunner : MonoBehaviour
    {
        const float TickDuration = 1f / 60f;
        const int MaxStep = 4;
        float _accumulator;
        
        [SerializeField] Rect _bounds = new Rect(-4f, -5f, 8f, 10f);

        void Start()
        {
            Simulation.Begin(_bounds);
        }

        void OnDestroy()
        {
            Simulation.End();
        }

        void Update()
        {
            _accumulator += Time.deltaTime;
            if(_accumulator < TickDuration) return;

            _accumulator -= TickDuration;
            if(_accumulator > TickDuration) _accumulator = 0f;
            Simulation.Step();
        }
    }
}
