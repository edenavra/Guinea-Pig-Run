using _EABL.Scripts.Gameplay.Controls.Boss;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyGun : EABLBaseGun
    {
        [SerializeField] private Transform playerTarget; //TODO: maybe pass this trough manager
        protected override bool CanShoot()
        {
            var boss = GetComponentInParent<EABLBoss>();
            return boss != null && boss.CanShoot();
        }
        protected override Transform GetTarget()
        {
            return playerTarget; 
        }

        protected internal void SetTarget(Transform target)
        {
            playerTarget = target;
        }
    }
}