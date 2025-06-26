using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayerHitBox : EABLHealthHandlerBase
    {
        private int _initialHealth = 10;
        /*private EABLHealth _health;
        
        private void Awake()
        {
            InitializeHP();
        }

        protected override void InitializeHealth()
        {
            throw new System.NotImplementedException();
        }

        private void InitializeHP()
        {
            _health = new EABLHealth();
            _health.OnDeathAction += () =>
            {
                //todo: Implement death logic here, e.g. show game over screen, respawn, etc.
                //Destroy(this.transform.parent.gameObject);
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                EABLDebug.Log("Player is dead");
            };

            _health.InitializeHealth(_initialHealth);
        }

        /*private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("CarrotProjectile") ||
                other.gameObject.CompareTag("Enemy"))
            {
                TakeDamage(1);
                Destroy(other.gameObject);
            }
        }

        public void TakeDamage(float amount)
        {
            _health.ReduceLife(amount);
        }

        public EABLHealth GetHealth()
        {
            return _health;
        }*/
        
        protected override void InitializeHealth()
        {
            health.InitializeHealth(_initialHealth);
            health.OnDeathAction += () =>
            {
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerDeath, this);
                EABLDebug.Log("Player is dead");
            };
        }
    }
}