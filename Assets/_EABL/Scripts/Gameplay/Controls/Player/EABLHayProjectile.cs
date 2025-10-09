using _EABL.Scripts.Gameplay.Controls.Boss;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    // Projectile fired by the player.
    // Damages enemies and the boss on impact and returns to the pool.
    public class EABLHayProjectile : EABLBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy") &&
                collision.TryGetComponent(out EABLEnemyHitBox enemy))
            {
                enemy.TakeDamage(1);
                ReturnToPool();
            }

            if (collision.CompareTag("Boss") &&
                collision.TryGetComponent(out EABLBoss boss))
            {
                boss.TakeDamage(10);
                ReturnToPool();
            }
        }
    }
}