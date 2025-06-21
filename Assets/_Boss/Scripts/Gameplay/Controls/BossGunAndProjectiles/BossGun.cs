using _Boss.Scripts.Gameplay.Controls.Enemy;
using _Boss.Scripts.Gameplay.Controls.Player;
using Boss.Core;
using Boss.Gameplay.Controls;
using Boss.Gameplay.Providers;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles
{
    //TODO: DELETE THIS CLASS AND USE BossBaseGun INSTEAD
    public class BossGun : BossBaseMono
    {
        [SerializeField] private float fireRate;
        [SerializeField] private ProjectileType _projectilePoolId;
        [SerializeField] private BossProjectilePool _pool;
        [SerializeField] private BossEnemiesProvider _provider; //todo:maybe pass trough manager
        
        private float _timer;
        private BossPlayer _player;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= fireRate && _player.IsStatic)
            {
                Fire();
                _timer = 0;
            }   
        }

        public void Fire()
        {
            //var projectile = Instantiate(bullet, transform.position, Quaternion.identity);
            var projectile = _pool.GetBullet(_projectilePoolId);
            if (projectile == null)
            {
                return;
            }
            projectile.transform.position = transform.position;
            projectile.transform.rotation = transform.rotation;
            projectile.Setup(_projectilePoolId, _pool);
            
            //var enemy = BossEnemiesProvider.Instance.GetNearestEnemy(transform.position);
            var enemy = _provider.GetNearestEnemy(transform.position);
            if (enemy == null)
            {
                var boss = FindAnyObjectByType<BossBaseEnemy>();
                if (boss != null)
                {
                    enemy = boss.transform;
                }
                else
                {
                    _pool.ReturnBullet(_projectilePoolId, projectile);
                    //Destroy(projectile.gameObject);
                    return;
                }
            }
            
            projectile.FlyTowardsEnemy(enemy);
        }

        public void Init(BossPlayer player)
        {
            _player = player;
        }
    }
        
}
