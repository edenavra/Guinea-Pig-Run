using _EABL.Scripts.Gameplay.Controls.Boss;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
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
            if(collision.CompareTag("Boss"))
            {
                if(collision.TryGetComponent(out EABLBoss boss))
                {
                    boss.TakeDamage(10);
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