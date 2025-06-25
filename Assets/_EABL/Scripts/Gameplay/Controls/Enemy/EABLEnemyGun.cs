using _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyGun : EABLBaseGun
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