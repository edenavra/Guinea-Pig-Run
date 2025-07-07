using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.Player;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;
using UnityEngine.Serialization;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    //TODO: DELETE THIS CLASS AND USE BossBaseGun INSTEAD
    public class EABLGun : EABLBaseMono
    {
        /*[SerializeField] private float fireRate;
        [FormerlySerializedAs("eablProjectilleProjectilleId")] [FormerlySerializedAs("eablPoolPoolId")] [FormerlySerializedAs("eablProjectilePoolId")] [SerializeField] private EABLProjectileType eablProjectileProjectileId;
        [SerializeField] private EABLProjectilePool _pool;
        [SerializeField] private EABLEnemiesProvider _provider; //todo:maybe pass trough manager
        
        private float _timer;
        private EABLPlayer _player;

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
            var projectile = _pool.GetBullet(eablProjectileProjectileId);
            if (projectile == null)
            {
                return;
            }
            projectile.transform.position = transform.position;
            projectile.transform.rotation = transform.rotation;
            projectile.Setup(eablProjectileProjectileId, _pool);
            
            //var enemy = BossEnemiesProvider.Instance.GetNearestEnemy(transform.position);
            var enemy = _provider.GetNearestEnemy(transform.position);
            if (enemy == null)
            {
                var boss = FindAnyObjectByType<EABLBaseEnemy>();
                if (boss != null)
                {
                    enemy = boss.transform;
                }
                else
                {
                    _pool.ReturnBullet(eablProjectileProjectileId, projectile);
                    //Destroy(projectile.gameObject);
                    return;
                }
            }
            
            projectile.FlyTowardsEnemy(enemy);
        }

        public void Init(EABLPlayer player)
        {
            _player = player;
        }*/
    }
        
}
