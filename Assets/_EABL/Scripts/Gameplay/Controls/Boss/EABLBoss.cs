using System;
using System.Collections;
using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Health;
using _EABL.Scripts.Gameplay.Controls.Player;
using EABL.Core;
using UnityEngine;
using Pathfinding;
using Unity.VisualScripting;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBoss : EABLHealthHandlerBase
    {
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int Facing = Animator.StringToHash("Facing");
        private static readonly int Hit = Animator.StringToHash("Hit");
        private static readonly int IsHitLocked = Animator.StringToHash("IsHitLocked");

        [SerializeField] private Transform playerTransform;
        [SerializeField] private Transform barnTransform;
        [SerializeField] private Transform ostrichSpawnPoint;

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private Transform _transform;
        private Vector3 _lastPosition;

        private IEABLBossPhase _currentPhase;
        private EABLBossPhaseOne _phaseOne;
        private EABLBossPhaseTwo _phaseTwo;
        private EABLBossPhaseThree _phaseThree;

        private EABLEnemyGun _gun;
        private bool _canShoot;
        
        private AIPath _aiPath;
        private AIDestinationSetter _destinationSetter;
        private int _currentPhaseNumber = 1;
        private bool _reachedBarn = false;
        private const float OstrichSpawnCooldown = 10f;
        private bool _isSpawningOstriches = false;

        private int _facing = 0; // 0=front, 1=back, 2=side

        private void Start()
        {
            _transform = transform;
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _gun = GetComponentInChildren<EABLEnemyGun>();
            _gun?.SetTarget(playerTransform);
            _aiPath = GetComponent<AIPath>();
            _destinationSetter = GetComponent<AIDestinationSetter>();
            Manager.SpawnManager.EnemyProvider.AddEnemy(transform);
            
            if (_aiPath != null) _aiPath.canMove = false;
            if (_destinationSetter != null) _destinationSetter.enabled = false;

            SwitchPhase(1);
        }

        private void Update()
        {
            _currentPhase?.Tick(Time.deltaTime);
            
            if (_currentPhaseNumber == 2 && !_reachedBarn)
            {
                float dist = Vector3.Distance(transform.position, barnTransform.position);
                if (dist < 0.5f)
                {
                    StopMoving();
                    _reachedBarn = true;
                }
            }
            
            Vector2 movement = (transform.position - _lastPosition);
            if (movement.sqrMagnitude > 0.001f)
            {
                UpdateAnimation(movement.normalized);
            }
            else
            {
                _animator?.SetFloat(Speed, 0f);
            }

            _lastPosition = transform.position;
            
            if(Input.GetKeyDown(KeyCode.K))
            {
                TakeDamage(10);
            }
        }

        protected override void InitializeHealth()
        {
            health.InitializeHealth(100);
            health.AddHPAction(70, new EABLHealthAction(() => SwitchPhase(2)));
            health.AddHPAction(20, new EABLHealthAction(() => SwitchPhase(3)));
            health.OnDeathAction += HandleDeath;
        }

        public override void TakeDamage(float amount)
        {
            base.TakeDamage(amount);
            _animator?.SetTrigger(Hit);
            _animator?.SetBool(IsHitLocked, true);
        }

        private void HandleDeath()
        {
            Debug.Log("Boss defeated!");
            _animator?.SetTrigger(Hit);
            _animator?.SetBool(IsHitLocked, true);
            Manager.EventManager.InvokeEvent(EABLEventName.OnBossDeath, this);

            // TODO: crying / end game
        }

        private void SwitchPhase(int phaseNumber)
        {
            _currentPhaseNumber = phaseNumber;
            switch (phaseNumber)
            {
                case 1:
                    _phaseOne = new EABLBossPhaseOne(StopMoving, ShootCarrot);
                    _currentPhase = _phaseOne;
                    break;
                case 2:
                    _phaseTwo = new EABLBossPhaseTwo(MoveToBarnOnce, OpenBarn, TryStartSpawnLoop);
                    _currentPhase = _phaseTwo;
                    break;
                case 3:
                    _phaseThree = new EABLBossPhaseThree(StartChasingPlayer);
                    _currentPhase = _phaseThree;
                    _isSpawningOstriches = false;
                    break;
            }
        }

        private void ShootCarrot()
        {
            if (_gun != null)
            {
                _canShoot = true;
            }
            else
            {
                Debug.LogWarning("Boss has no gun assigned!");
            }
        }

        private void WalkToBarn()
        {
            _transform.position = barnTransform.position;
        }

        private void OpenBarn()
        {
            barnTransform.GetChild(2).gameObject.SetActive(false);
            barnTransform.GetChild(3).gameObject.SetActive(true);
            Debug.Log("Barn opened!");
        }
        
        private void TryStartSpawnLoop()
        {
            if (!_isSpawningOstriches)
            {
                _isSpawningOstriches = true;
                StartCoroutine(SpawnOstrichesLoop());
            }
        }

        private IEnumerator SpawnOstrichesLoop()
        {
            yield return new WaitForSeconds(1f); 

            while (_currentPhaseNumber == 2) 
            {
                SpawnOstriches(2); 
                yield return new WaitForSeconds(OstrichSpawnCooldown);
            }
        }
        private void SpawnOstriches(int count)
        {
            if (ostrichSpawnPoint == null)
            {
                Debug.LogWarning("Ostrich spawn point not assigned!");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                var animal = Manager.SpawnManager.GenericPool.Get<EABLAnimalEnemy>("AnimalEnemy");
                if (animal == null) continue;

                Vector3 spawnOffset = UnityEngine.Random.insideUnitCircle * 0.5f; // פיזור קל
                Vector3 spawnPos = ostrichSpawnPoint.position + (Vector3)spawnOffset;

                animal.transform.position = spawnPos;
                animal.Activate();
            }
        }
        
        private void StopMoving()
        {
            if (_aiPath != null) _aiPath.canMove = false;
            if (_destinationSetter != null) _destinationSetter.enabled = false;
        }

        private void MoveToBarnOnce()
        {
            _reachedBarn = false;
            if (_aiPath != null)
            {
                _aiPath.canMove = true;
                _aiPath.destination = barnTransform.position;
            }
            if (_destinationSetter != null)
                _destinationSetter.enabled = false;
        }

        private void StartChasingPlayer()
        {
            _canShoot = false;
            if (_aiPath != null) _aiPath.canMove = true;
            if (_destinationSetter != null)
            {
                _destinationSetter.enabled = true;
                _destinationSetter.target = playerTransform;
            }
        }

        private void UpdateAnimation(Vector2 direction)
        {
            if (_animator == null) return;

            float speed = direction.magnitude;
            _animator.SetFloat(Speed, speed);

            if (speed < 0.0001f) return;

            int newFacing;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                newFacing = 2; // צד
                _spriteRenderer.flipX = direction.x < 0;
            }
            else
            {
                newFacing = direction.y > 0 ? 1 : 0; // 1=back, 0=front
            }

            if (newFacing != _facing)
            {
                _animator.SetInteger(Facing, newFacing);
                _facing = newFacing;
            }
        }
        
        public void OnHitAnimationEnd()
        {
            if (!_animator) return;
            _animator.SetBool(IsHitLocked, false);
        }

        public bool CanShoot() => _canShoot;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent<EABLPlayerHitBox>(out var player))
            {
                player.TakeDamage(player.GetHealth().GetHP());
            }
        }
    }
}
