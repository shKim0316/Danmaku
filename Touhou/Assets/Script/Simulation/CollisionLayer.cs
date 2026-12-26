using System;
using UnityEngine;

namespace Danmaku
{
    [Flags]
    public enum CollisionLayer
    {
        None = 0,
        Player = 1 << 0,
        PlayerShot = 1 << 1,
        Enemy = 1 << 2,
        EnemyBullet = 1 << 3,
    }
}