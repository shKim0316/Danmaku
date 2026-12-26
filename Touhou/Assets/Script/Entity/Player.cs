using UnityEngine;
using UnityEngine.InputSystem;

namespace Danmaku
{
    public class Player : SimObject
    {
        [SerializeField] float _speed = 0.08f;
        [SerializeField] float _focusSpeed = 0.035f;
        [SerializeField] int _shotInterval = 4;
        [SerializeField] int _invincibleTicks = 120;
        [SerializeField] Rect _body = new Rect(-0.25f, -0.4f, 0.5f, 0.8f);

        int _invincibleUntil;

        protected override void OnSpawn()
        {
            _invincibleUntil = 0;
        }

        protected override void Tick()
        {
            Keyboard key = Keyboard.current;
            if(key == null) return;

            Vector2 move = Vector2.zero;
            if(key.leftArrowKey.isPressed) move.x -= 1f;
            if(key.rightArrowKey.isPressed) move.x += 1f;
            if(key.downArrowKey.isPressed) move.y -= 1f;
            if(key.upArrowKey.isPressed) move.y += 1f;

            float speed = key.leftShiftKey.isPressed ? _focusSpeed : _speed;
            Vector2 p = Position + move.normalized * speed;
            Rect b = Simulation.Bounds;
            Position = new Vector2(Mathf.Clamp(p.x, b.xMin - _body.xMin, b.xMax - _body.xMax), Mathf.Clamp(p.y, b.yMin - _body.yMin, b.yMax - _body.yMax));
        }
    }
}
