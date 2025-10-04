using _EABL.Scripts.Gameplay.Controls.Health;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyHitBox : EABLHealthHandlerBase
    {
        private const string PoolKey = "AnimalEnemy";
        private EABLHealth _health;
        private int _initialHealth = 2;

        protected override void InitializeHealth()
        {
            health.InitializeHealth(_initialHealth);
            health.OnDamageAction += (amount, currentHp) =>
            {
                if (amount > 0f)
                {
                    Manager.SoundManager.PlaySound("AnimalHit", transform);
                }
            };
            health.OnDeathAction += HandleDeath;
        }
        
        private void HandleDeath()
        {
            Manager.SpawnManager.EnemyProvider.RemoveEnemy(transform);
            GetComponentInChildren<EABLAnimalEnemy>().ResetEnemy();
            Manager.SpawnManager.GenericPool.Return(PoolKey, this);
        }
        
        public void ResetHealth()
        {
            health.InitializeHealth(_initialHealth);
        }
        
    }
}