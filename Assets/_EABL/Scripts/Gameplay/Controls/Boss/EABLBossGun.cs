using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Boss weapon controller. Fires projectiles toward the player when allowed.
    public class EABLBossGun : EABLBaseGun
    {
        [SerializeField] private Transform playerTarget;
        
        private void Start()
        {
            if (playerTarget == null)
                playerTarget = FindAnyObjectByType<EABLPlayer>()?.transform;
        }

        protected override bool CanShoot()
        {
            var boss = GetComponentInParent<EABLBoss>();
            return boss != null && boss.CanShoot();
        }

        protected override Transform GetTarget() => playerTarget;

        protected internal void SetTarget(Transform target)
        {
            playerTarget = target;
        }
    }
}