using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    public interface IEABLBaseProjectile
    {
        void FlyTowardsEnemy(Transform target);
    }
}