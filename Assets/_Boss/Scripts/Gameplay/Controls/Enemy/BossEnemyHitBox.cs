using _Boss.Scripts.Gameplay.Controls.Health;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls.Enemy
{
    public class BossEnemyHitBox : MonoBehaviour, IBossHealthProvider
    {
        private BossHealth _health;

        private void Awake()
        {
            _health = new BossHealth();
            _health.InitializeHealth(5); 

            _health.OnDeathAction += () =>
            {
                Destroy(gameObject);
                Debug.Log("Enemy died");
            };
        }

        public void TakeDamage(float damage)
        {
            _health.ReduceLife(damage);
        }

        public BossHealth GetHealthComponent()
        {
            return _health;
        }

        /*private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("BulletPlayer"))
            {
                TakeDamage(1);
                Destroy(other.gameObject);
            }
        }*/
        
    }
}