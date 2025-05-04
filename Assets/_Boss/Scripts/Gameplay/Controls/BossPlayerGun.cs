using Boss.Core;
using Boss.Gameplay.Providers;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossPlayerGun : BossBaseMono
    {
        [SerializeField] private BossBaseProjectile _bullet;
        [SerializeField] private float fireRate = 1.5f;
        [SerializeField] private BossProjectilePool _projectilePool;
        //[SerializeField] private Transform _firePoint;

        private BossPlayer _player;
        
        private bool _canShoot;
        private float _timer;

        void Update()
        {
            _timer += Time.deltaTime;
            /*if(_timer >= fireRate && _canShoot)
            {
                Fire();
                _timer = 0;
            }*/
        }

        public void Fire()
        {
            if (_timer >= fireRate)
            {
                BossBaseProjectile bullet = _projectilePool.GetBullet();
                /*bullet.transform.position = transform.position;
                bullet.transform.rotation = transform.rotation;
                bullet.GetComponent<Rigidbody2D>().linearVelocity = transform.up * 10f;
                */
                var enemy = BossEnemiesProvider.Instance.GetNearestEnemy(transform.position);
                bullet.FlyTowardsEnemy(enemy);
            }
            
        }
        
        /*public void Init(BossPlayer player)
        {
            _canShoot = true;
        }*/
    }
  
}