using _EABL.Scripts.Gameplay.Controls.Health;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    // Handles enemy health and death logic.
    // Plays sounds and returns the enemy to the pool when killed.
    public class EABLEnemyHitBox : EABLHealthHandlerBase
    {
        private const string PoolKey = "AnimalEnemy";
        private int _initialHealth = 2;

        protected override void InitializeHealth()
        {
            Health.InitializeHealth(_initialHealth);
            Health.OnDamageAction += (amount, currentHp) =>
            {
                if (amount > 0f)
                    Manager.SoundManager.PlaySound("AnimalHit", transform);
            };
            Health.OnDeathAction += HandleDeath;
        }

        private void HandleDeath()
        {
            Manager.SpawnManager.EnemyProvider.RemoveEnemy(transform);
            GetComponentInChildren<EABLAnimalEnemy>().ResetEnemy();
            Manager.SpawnManager.GenericPool.Return(PoolKey, this);
        }

        public void ResetHealth()
        {
            Health.InitializeHealth(_initialHealth);
        }
    }
}