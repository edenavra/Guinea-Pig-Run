using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLCarrotProjectile : EABLBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            if(collision.CompareTag("Player"))
            {
                if(collision.TryGetComponent(out EABLPlayerHitBox player))
                {
                    player.TakeDamage(5);
                    ReturnToPool();
                }
            }
        }
    }
}