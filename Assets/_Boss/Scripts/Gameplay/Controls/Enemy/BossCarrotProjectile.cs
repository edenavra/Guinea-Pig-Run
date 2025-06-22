using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using _Boss.Scripts.Gameplay.Controls.Player;
using Boss.Gameplay.Controls;
using UnityEngine;
namespace _Boss.Scripts.Gameplay.Controls.Enemy
{
    public class BossCarrotProjectile : BossBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            //if (collision.TryGetComponent(out BossPlayer player))
            if(collision.CompareTag("Player"))
            {
                if(collision.TryGetComponent(out BossPlayerHitBox player))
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