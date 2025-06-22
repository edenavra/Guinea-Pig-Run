using System.Collections;
using Boss.Core;
using Boss.Gameplay.Controls;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles
{
    public abstract class BossBaseProjectile : BossBaseMono, IBossBaseProjectile
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float lifeTime = 5f;
        
        private Transform _target;
        private Coroutine _flyRoutine;
        private BossProjectilePool _pool;
        private BossProjectileType _poolId;
        
        public void Setup(BossProjectileType poolId, BossProjectilePool pool)
        {
            _poolId = poolId;
            _pool = pool;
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
            transform.up = _target.position - transform.position;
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

        protected void ReturnToPool()
        {
            if (_flyRoutine != null) StopCoroutine(_flyRoutine);
            _pool.ReturnBullet(_poolId, this);
        }

        protected abstract void OnTriggerEnter2D(Collider2D collision);
    }
}