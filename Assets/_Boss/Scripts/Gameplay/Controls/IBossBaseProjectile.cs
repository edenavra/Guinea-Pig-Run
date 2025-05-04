using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public interface IBossBaseProjectile
    {
        void FlyTowardsEnemy(Transform target);
    }
}