using Boss.Core;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossBaseProjectile : BossBaseMono
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                collision.gameObject.SetActive(false);
                gameObject.SetActive(false);
            }
        }

        private void OnBecameInvisible()
        {
            gameObject.SetActive(false);
        }
    }
    
}