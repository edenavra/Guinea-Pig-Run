using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.Player
{
    public class BossHayProjectile : BossBaseProjectile
    {
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            //if (collision.TryGetComponent(out BossEnemy enemy))
            if(collision.CompareTag("Enemy"))
            {
                //enemy.TakeDamage(1);
                ReturnToPool();
            }
            /*else
            {
                ReturnToPool();
            }*/
        }
    }
}