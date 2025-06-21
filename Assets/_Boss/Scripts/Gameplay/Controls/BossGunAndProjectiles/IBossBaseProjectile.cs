using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles
{
    public interface IBossBaseProjectile
    {
        void FlyTowardsEnemy(Transform target);
    }
}