using _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLCarrotProjectile : EABLBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            //if (collision.TryGetComponent(out BossPlayer player))
            if(collision.CompareTag("Player"))
            {
                if(collision.TryGetComponent(out EABLPlayerHitBox player))
                {
                    player.TakeDamage(1);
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