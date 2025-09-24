using _EABL.Scripts.Gameplay.Controls.Boss;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyGun : EABLBaseGun
    {
        [SerializeField] private Transform playerTarget;
        
        private void Start()
        {
            if (playerTarget == null)
            {
                playerTarget = FindAnyObjectByType<EABLPlayer>().transform;
            }
        }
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