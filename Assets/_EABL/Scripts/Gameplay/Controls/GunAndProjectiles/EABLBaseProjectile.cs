using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    public abstract class EABLBaseProjectile : EABLBaseMono, IEABLBaseProjectile
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float lifeTime = 5f;
        
        private Transform _target;
        private Coroutine _flyRoutine;
        //private EABLProjectilePool _pool;
        public EABLProjectileType _projectileType;
        private string _poolKey;
        
        public Vector2 Direction { get; private set; }

        public void Setup(EABLProjectileType projectileType)
        {
            _projectileType = projectileType;
            _poolKey = projectileType+"Projectile";
            //_pool = pool;
        }

        public void FlyTowardsEnemy(Transform target)
        {
            _target = target;
            Initialize();

            _flyRoutine = StartCoroutine(FlyCoroutine());
            Invoke(nameof(ReturnToPool), lifeTime);
        }

        private void Initialize()
        {
            Vector2 dir = (_target.position - transform.position).normalized;
            Direction = dir;
            transform.up = dir;
        }

        private IEnumerator FlyCoroutine()
        {
            while (_target != null)
            {
                yield return null;
                MoveStepTowardsTarget();
            }
        }

        private void MoveStepTowardsTarget()
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }

        protected internal void ReturnToPool()
        {
            if (_flyRoutine != null) StopCoroutine(_flyRoutine);
            Manager.SpawnManager.GenericPool.Return(_poolKey, this);
            //_pool.ReturnBullet(_projectilleType, this);
        }

        protected abstract void OnTriggerEnter2D(Collider2D collision);
    }
    
    
}