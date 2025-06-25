using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles
{
    public interface IEABLBaseProjectile
    {
        void FlyTowardsEnemy(Transform target);
    }
}