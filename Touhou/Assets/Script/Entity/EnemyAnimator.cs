using System.Collections;
using UnityEngine;

namespace Danmaku
{
    [RequireComponent(typeof(Enemy))]
    public class EnemyAnimator : MonoBehaviour
    {
        const int Idle = 0;
        const int Move = 1;
        const int Cast = 2;

        static readonly int StateId = Animator.StringToHash("State");

        [SerializeField] Animator _animator;
        [SerializeField] SpriteRenderer _sprite;
        [SerializeField] Transform _root;

        [SerializeField] float _floatHeight = 0f;
        [SerializeField] int _floatPeriod = 120;
        [SerializeField] int _blendTicks = 20;

        Enemy _enemy;
        Vector2 _last;
        float _floatWeight;
        int _floatTick;

        void Awake()
        {
            _enemy = GetComponent<Enemy>();
        }

        void OnEnable()
        {
            _last = _enemy.Position;
            _floatWeight = 0f;
            _root.localPosition = Vector3.zero;
        }

        void Update()
        {
            if(Time.timeScale == 0f) return;

            Vector2 delta = _enemy.Position - _last;
            _last = _enemy.Position;
            bool moving = delta.sqrMagnitude > 1e-8f;

            _animator.SetInteger(StateId, moving ? Move : _enemy.Casting ? Cast : Idle);
            _sprite.flipX = moving && delta.x < -0.0001f;
            Float(moving);
        }

        void Float(bool moving)
        {
            _floatWeight = Mathf.MoveTowards(_floatWeight, moving ? 0f : 1f, 1f / _blendTicks);
            _floatTick = _floatWeight > 0f ? _floatTick + 1 : 0;

            float y = Mathf.Sin(_floatTick * Mathf.PI * 2f / _floatPeriod) * _floatHeight * _floatWeight;
            _root.localPosition = new Vector3(0f, y, 0f);
        }
    }
}
