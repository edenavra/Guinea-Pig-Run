using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    // Base class for all guns (player and boss).
    // Handles fire rate and projectile spawning logic.
    public abstract class EABLBaseGun : EABLBaseMono
    {
        [SerializeField] protected EABLProjectileType projectileType;
        [SerializeField] protected float fireRate = 1f;
        private float _fireTimer;

        protected virtual void Update()
        {
            _fireTimer += Time.deltaTime;
            if (_fireTimer >= fireRate && CanShoot())
            {
                var target = GetTarget();
                if (target != null)
                {
                    Fire(target);
                    _fireTimer = 0;
                }
            }
        }

        private void Fire(Transform target)
        {
            if (target == null)
            {
                EABLDebug.LogWarning($"{name}: Tried to fire but target is null.");
                return;
            }

            var bullet = Manager.SpawnManager.GenericPool.Get<EABLBaseProjectile>(projectileType + "Projectile");
            if (bullet == null)
            {
                EABLDebug.LogWarning($"{name}: Failed to spawn projectile of type {projectileType}");
                return;
            }

            bullet.transform.position = transform.position;
            bullet.Setup(projectileType);
            bullet.FlyTowardsEnemy(target);
            OnAfterFire();
        }

        protected virtual void OnAfterFire() { }
        protected abstract bool CanShoot();
        protected abstract Transform GetTarget();
    }
}