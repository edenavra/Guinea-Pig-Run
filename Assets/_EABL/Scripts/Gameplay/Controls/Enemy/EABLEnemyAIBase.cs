using System;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Providers;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemyAIBase : EABLBaseMono
    {
        [SerializeField] private Vector2 _radiusRange = new Vector2(1f, 2f);
        [SerializeField] private Vector2 _idleTimeRangeSeconds = new Vector2(1f, 2f);
        [SerializeField] private float _walkSpeed = 2f;
        
        private EABLEnemyStates _enemyState = EABLEnemyStates.Idle;
        private Vector2 _nextLocation = Vector2.zero;
        private float _idleTime = 0f;
        private float _nextIdleLength = 1f;
        //[SerializeField] private BossEnemiesProvider _provider; //todo:maybe pass trough manager
        
        /*public void Init(BossEnemiesProvider provider)
        {
            _provider = provider;
            _provider.AddEnemy(this.transform);
        }*/

        private void Awake()
        {
            Manager.SpawnManager.EnemyProvider.AddEnemy(this.transform);
        }

        private void Start()
        {
            if(Manager.SpawnManager == null)
            {
                EABLDebug.LogError("SpawnManager is not initialized.");
                return;
            }
            if(Manager.SpawnManager.EnemyProvider == null)
            {
                EABLDebug.LogError("EnemyProvider is not initialized in SpawnManager.");
                return;
            }
            Manager.SpawnManager.EnemyProvider.AddEnemy(this.transform);
            /*if (_provider != null)
            {
                _provider.AddEnemy(this.transform);
            }*/
        }
        private void Update()
        {
            CheckState();
            DoAccordingToState();
            //Walk();
        }

        private void CheckState()
        {
            if (_enemyState == EABLEnemyStates.Idle)
            {
                CheckExitIdle();
            }
            else if (_enemyState == EABLEnemyStates.Walk)
            {
                CheckArrive();
            }
        }

        private void CheckArrive()
        {
            var distance = Vector2.Distance(transform.position, _nextLocation);
            if (distance < 0.1f)
            {
                GotoIdle();
            }
        }

        private void GotoIdle()
        {
            _enemyState = EABLEnemyStates.Idle;
            _nextIdleLength = UnityEngine.Random.Range(_idleTimeRangeSeconds.x, _idleTimeRangeSeconds.y);
        }

        private void CheckExitIdle()
        {
            _idleTime += Time.deltaTime;
            if (_idleTime >= _nextIdleLength)
            {
                ExitIdle();
            }
        }

        private void ExitIdle()
        {
            _enemyState = EABLEnemyStates.Walk;
            _idleTime = 0f;
            CalculateNextWalk();
        }

        private void CalculateNextWalk()
        {
            var randomCircle = UnityEngine.Random.insideUnitCircle;
            var radius = UnityEngine.Random.Range(_radiusRange.x, _radiusRange.y);
            _nextLocation = transform.position + (Vector3)randomCircle * radius;
        }

        private void DoAccordingToState()
        {
            switch (_enemyState)
            {
                case EABLEnemyStates.Idle:
                    Idle();
                    break;
                case EABLEnemyStates.Walk:
                    Walk();
                    break;
                case EABLEnemyStates.Attack:
                    break;
                case EABLEnemyStates.Dead:
                    break;
            }
        }

        private void Idle()
        {
            //TODO: Implement idle behavior if needed
        }

        private void Walk()
        {
            var direction = _nextLocation - (Vector2)transform.position;
            direction.Normalize();
            transform.position += (Vector3)direction * (_walkSpeed * Time.deltaTime);
            transform.up = direction;
        }

        private void OnDrawGizmos()
        {
            var color = _enemyState == EABLEnemyStates.Idle ? Color.green : Color.red;
            Gizmos.color = color;
            Gizmos.DrawSphere(transform.position, 0.21f);

            if (_enemyState == EABLEnemyStates.Walk)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawLine(transform.position, _nextLocation);
                Gizmos.DrawWireSphere(_nextLocation, 0.21f);
            }
        }
        /*private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.CompareTag("HayProjectile"))
            {//todo: here
                // Instantiate VFX on death
                var vfxPrefab = Resources.Load<GameObject>("Enemy");
                if (vfxPrefab != null)
                {
                    var vfxInstance = Instantiate(vfxPrefab, transform.position, Quaternion.identity);
                    var ps = vfxInstance.GetComponent<ParticleSystem>();
                    if (ps != null)
                    {
                        Destroy(vfxInstance, ps.main.duration + ps.main.startLifetime.constantMax);
                    }
                    else
                    {
                        Destroy(vfxInstance, 2f); // fallback
                    }
                }
                
                Destroy(this.gameObject);
                //Destroy(other.gameObject);
            }
        }*/
    
        private void OnDestroy()
        {
            //EABLEnemiesProvider.Instance.RemoveEnemy(this.transform);
            //Manager.SpawmManager.EnemyProvider.RemoveEnemy(this.transform);
            if (Manager?.SpawnManager?.EnemyProvider != null)
            {
                Manager.SpawnManager.EnemyProvider.RemoveEnemy(this.transform);
            }
            /*if (_provider != null)
            {
                _provider.RemoveEnemy(this.transform);
            }*/
        }
        public enum EABLEnemyStates
        {
            Idle,
            Walk,
            Attack,
            Dead
        }
    }
}