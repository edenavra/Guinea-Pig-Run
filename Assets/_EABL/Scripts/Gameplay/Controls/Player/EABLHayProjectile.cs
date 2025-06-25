using _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLHayProjectile : EABLBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            //if (collision.TryGetComponent(out BossEnemy enemy))
            if(collision.CompareTag("Enemy"))
            {
                if(collision.TryGetComponent(out EABLEnemyHitBox enemy))
                {
                    enemy.TakeDamage(1);
                    ReturnToPool();
                }
            }
            /*else
            {
                ReturnToPool();
            }*/
        }
    }
}