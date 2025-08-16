using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    public abstract class EABLBaseGun : EABLBaseMono
    {
        [SerializeField] protected EABLProjectileType projectileType;
        //[SerializeField] protected EABLProjectilePool pool;
        [SerializeField] protected float fireRate = 1f;
        
        private float _timer;

        protected virtual void Update()
        {
            _timer += Time.deltaTime;
            if (_timer >= fireRate && CanShoot())
            {
                var target = GetTarget();
                if (target != null)
                {
                    Fire(target);
                    _timer = 0;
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
            //var bullet = pool.GetBullet(projectileType);
            var bullet = Manager.SpawnManager.GenericPool.Get<EABLBaseProjectile>(projectileType + "Projectile");
            if (bullet == null) return;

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