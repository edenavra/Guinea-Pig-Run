using System.Collections;
using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.GunAndProjectiles
{
    // Base projectile logic: movement, lifetime, and returning to the pool.
    public abstract class EABLBaseProjectile : EABLBaseMono, IEABLBaseProjectile
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private float lifeTime = 5f;

        private Transform _target;
        private Coroutine _flyRoutine;
        private string _poolKey;
        private float _initialLifeTime;

        public Vector2 Direction { get; private set; }
        public EABLProjectileType ProjectileType { get; private set; }

        protected virtual void OnEnable() =>
            Manager.EventManager.AddListener(EABLEventName.OnGameReset, OnGameReset);

        protected virtual void OnDisable() =>
            Manager.EventManager.RemoveListener(EABLEventName.OnGameReset, OnGameReset);
        
        private void Awake()
        {
            _initialLifeTime = lifeTime;
        }

        public void Setup(EABLProjectileType projectileType)
        {
            ProjectileType = projectileType;
            _poolKey = $"{projectileType}Projectile";
        }

        // Starts moving the projectile toward the given target.
        public void FlyTowardsEnemy(Transform target)
        {
            if (target == null)
            {
                EABLDebug.LogWarning($"{name}: Cannot fly, target is null.");
                return;
            }

            _target = target;
            SetInitialDirection();
            _flyRoutine = StartCoroutine(FlyCoroutine());
            Invoke(nameof(ReturnToPool), lifeTime);
        }

        private void SetInitialDirection()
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
                MoveStep();
            }
        }

        private void MoveStep()
        {
            transform.position += transform.up * speed * Time.deltaTime;
        }

        // Returns the projectile to the pool.
        protected internal void ReturnToPool()
        {
            if (_flyRoutine != null)
                StopCoroutine(_flyRoutine);
            
            lifeTime = _initialLifeTime;
            Manager.SpawnManager.GenericPool.Return(_poolKey, this);
        }

        private void OnGameReset(object obj) => ReturnToPool();
        protected abstract void OnTriggerEnter2D(Collider2D collision);
    }
}
