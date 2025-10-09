using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    // Interface for all projectile behaviors.
    public interface IEABLBaseProjectile
    {
        void FlyTowardsEnemy(Transform target);
    }
}