using _Boss.Scripts.Gameplay.Controls.Health;
using Boss.Core;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.Player
{
    public class BossPlayerHitBox : BossBaseMono, IBossHealthProvider
    {
        private BossHealth _health;
        
        private void Awake()
        {
            InitializeHP();
        }

        private void InitializeHP()
        {
            _health = new BossHealth();
            _health.OnDeathAction += () =>
            {
                //todo: Implement death logic here, e.g. show game over screen, respawn, etc.
                //Destroy(this.transform.parent.gameObject);
                Debug.Log("Player is dead");
            };

            _health.InitializeHealth(10);
        }

        /*private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("CarrotProjectile") ||
                other.gameObject.CompareTag("Enemy"))
            {
                TakeDamage(1);
                Destroy(other.gameObject);
            }
        }*/

        public void TakeDamage(int i)
        {
            _health.ReduceLife(i);
        }

        public BossHealth GetHealthComponent()
        {
            return _health;
        }
    }
}