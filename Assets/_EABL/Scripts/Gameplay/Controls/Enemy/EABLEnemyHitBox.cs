using _EABL.Scripts.Gameplay.Controls.Health;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyHitBox : MonoBehaviour, IEABLHealthProvider
    {
        private EABLHealth _health;

        private void Awake()
        {
            _health = new EABLHealth();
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

        public EABLHealth GetHealthComponent()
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