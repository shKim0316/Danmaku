using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Danmaku
{
    [DefaultExecutionOrder(-100)]
    public sealed class SimulationRunner : MonoBehaviour
    {
        [SerializeField] StageScript _currentStage;
        [SerializeField] List<StageScript> _stages;

        int _stageIndex;
        const float TickDuration = 1f / 60f;
        const int MaxStep = 4;
        float _accumulator;
        
        [SerializeField] Rect _bounds = new Rect(-30f / 7f, -5f, 60f / 7f, 10f);

        void Start()
        {
            Simulation.Begin(_bounds);

            Simulation.Spawn<Player>("Arisa_A", new Vector2(0f, -4f));

            _currentStage = _stages[_stageIndex];
            if(_currentStage != null) _currentStage.Run().Forget();
        }

        void OnDestroy()
        {
            Simulation.End();
        }

        void Update()
        {
            if(Time.timeScale == 0f) return;
            Simulation.Step();
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(_bounds.center, _bounds.size);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(_bounds.center, _bounds.size + Vector2.one * 1f);
        }
    }
}
