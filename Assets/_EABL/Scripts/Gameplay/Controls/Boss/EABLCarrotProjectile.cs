using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    // Carrot projectile fired by the boss.
    // Damages the player on contact and returns to the object pool.
    public class EABLCarrotProjectile : EABLBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player") &&
                collision.TryGetComponent(out EABLPlayerHitBox player))
            {
                player.TakeDamage(5);
                ReturnToPool();
            }
        }
    }
}