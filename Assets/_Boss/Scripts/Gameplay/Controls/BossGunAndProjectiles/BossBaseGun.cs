using Boss.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles
{
    public abstract class BossBaseGun : BossBaseMono
    {
        [FormerlySerializedAs("projectileType")] [SerializeField] protected BossProjectileType bossProjectileType;
        [SerializeField] protected BossProjectilePool pool;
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
                Debug.LogWarning($"{name}: Tried to fire but target is null.");
                return;
            }
            var bullet = pool.GetBullet(bossProjectileType);
            if (bullet == null) return;

            bullet.transform.position = transform.position;
            bullet.Setup(bossProjectileType, pool);
            bullet.FlyTowardsEnemy(target);
            OnAfterFire();
        }
        
        protected virtual void OnAfterFire() { }

        
        protected abstract bool CanShoot();
        protected abstract Transform GetTarget();
        
    }
}