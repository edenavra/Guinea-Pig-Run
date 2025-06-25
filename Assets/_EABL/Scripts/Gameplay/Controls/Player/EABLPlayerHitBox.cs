using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Health;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerHitBox : EABLBaseMono, IEABLHealthProvider
    {
        private EABLHealth _health;
        
        private void Awake()
        {
            InitializeHP();
        }

        private void InitializeHP()
        {
            _health = new EABLHealth();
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

        public EABLHealth GetHealthComponent()
        {
            return _health;
        }
    }
}