using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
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
                //player.TakeDamage(1);
                ReturnToPool();
            }
            /*else
            {
                ReturnToPool();
            }*/
        }
    }
}