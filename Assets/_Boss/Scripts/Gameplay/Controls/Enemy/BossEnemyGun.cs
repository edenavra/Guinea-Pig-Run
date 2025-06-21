using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.Enemy
{
    public class BossEnemyGun : BossBaseGun
    {
        [SerializeField] private Transform playerTarget; //TODO: maybe pass this trough manager
        protected override bool CanShoot()
        {
            return true;//TODO: Change this according to enemy state
        }
        protected override Transform GetTarget()
        {
            return playerTarget; 
        }
    }
}