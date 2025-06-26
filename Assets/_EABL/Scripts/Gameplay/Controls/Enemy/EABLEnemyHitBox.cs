using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyHitBox : EABLHealthHandlerBase
    {
        private EABLHealth _health;
        private int _initialHealth = 5;

        /*private void Awake()
        {
            _health = new EABLHealth();
            _health.InitializeHealth(5); 

            _health.OnDeathAction += () =>
            {
                Destroy(gameObject);
                EABLDebug.Log("Enemy died");
            };
        }*/

        protected override void InitializeHealth()
        {
            health.InitializeHealth(_initialHealth);
            health.OnDeathAction += () =>
            {
                Destroy(gameObject);
                EABLDebug.Log("Enemy died");
            };
        }

        /*public void TakeDamage(float damage)
        {
            _health.ReduceLife(damage);
        }

        public EABLHealth GetHealth()
        {
            return _health;
        }*/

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