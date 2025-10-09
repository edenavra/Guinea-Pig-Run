using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.Health;
using _EABL.Scripts.Gameplay.Controls.Player;
using EABL.Core;
using UnityEngine;
using Pathfinding;

namespace _EABL.Scripts.Gameplay.Controls.Boss
{
    public class EABLBoss : EABLHealthHandlerBase
    {
        // Animator parameters
        private static readonly int Speed = Animator.StringToHash("Speed");
        private static readonly int Facing = Animator.StringToHash("Facing");
        private static readonly int Hit = Animator.StringToHash("Hit");
        private static readonly int IsHitLocked = Animator.StringToHash("IsHitLocked");
        
        // Components and references
        private Transform _transform;
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private EABLBossGun _gun;
        private AIPath _aiPath;
        private AIDestinationSetter _destinationSetter;
        
        // Game objects and transforms
        private Transform _barnTransform;
        private Transform _ostrichSpawnPoint;
        public Transform playerTransform;
        
        // Phases
        private IEABLBossPhase _currentPhase;
        private EABLBossPhaseOne _phaseOne;
        private EABLBossPhaseTwo _phaseTwo;
        private EABLBossPhaseThree _phaseThree;
        private int _currentPhaseNumber = 1;
        
        // State
        private Vector3 _lastPosition;
        private int _facing = 0; // 0=front, 1=back, 2=side
        private bool _canShoot;
        private bool _reachedBarn;
        
        // Spawning
        private EABLEnemySpawner _ostrichSpawner;
        
        private void Start()
        {
            _transform = transform;
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            _gun = GetComponentInChildren<EABLBossGun>();
            _aiPath = GetComponent<AIPath>();
            _destinationSetter = GetComponent<AIDestinationSetter>();

            Manager.SpawnManager.EnemyProvider.AddEnemy(transform);
            Manager.SpawnManager.EnemyProvider.BossTransform = transform;

            if (_aiPath != null) _aiPath.canMove = false;
            if (_destinationSetter != null) _destinationSetter.enabled = false;

            _lastPosition = _transform.position;
            SwitchPhase(1);
        }

        private void Update()
        {
            _currentPhase?.Tick(Time.deltaTime);

            if (_currentPhaseNumber == 2 && !_reachedBarn)
            {
                if (Vector3.Distance(_transform.position, _barnTransform.position) < 0.5f)
                {
                    StopMoving();
                    _reachedBarn = true;
                }
            }

            Vector2 movement = (Vector2)(_transform.position - _lastPosition);

            if (movement.sqrMagnitude > 0.001f)
            {
                UpdateAnimation(movement.normalized);
            }
            else
            {
                _animator?.SetFloat(Speed, 0f);
            }

            _lastPosition = _transform.position;
        }
        
        public void SetReferences(Transform player, Transform barn, Transform ostrichSpawn)
        {
            SetPlayer(player);
            _barnTransform = barn;
            _ostrichSpawnPoint = ostrichSpawn;
        }
        
        public void SetPlayer(Transform player)
        {
            playerTransform = player;
            _gun?.SetTarget(playerTransform);

            if (_destinationSetter != null)
                _destinationSetter.target = playerTransform;
        }
        
        protected override void InitializeHealth()
        {
            Health.InitializeHealth(100);
            Health.AddHPAction(70, new EABLHealthAction(() => SwitchPhase(2)));
            Health.AddHPAction(30, new EABLHealthAction(() => SwitchPhase(3)));
            Health.OnDeathAction += HandleDeath;
        }

        public override void TakeDamage(float amount)
        {
            base.TakeDamage(amount);
            if (_animator)
            {
                _animator.SetTrigger(Hit);
                _animator.SetBool(IsHitLocked, true);
            }
            Manager.SoundManager.PlaySound("BossHit", transform);
        }

        private void HandleDeath()
        {
            if (_animator)
            {
                _animator.SetTrigger(Hit);
                _animator.SetBool(IsHitLocked, true);
            }

            Manager.EventManager.InvokeEvent(EABLEventName.OnBossDeath, this);
            StopSpawnLoop();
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
                    _phaseThree = new EABLBossPhaseThree(StopSpawnLoop, StartChasingPlayer);
                    _currentPhase = _phaseThree;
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
                EABLDebug.LogWarning("Boss has no gun assigned!");
            }
        }

        private void OpenBarn()
        {
            if (_barnTransform != null)
            {
                _barnTransform.GetChild(2).gameObject.SetActive(false);
                _barnTransform.GetChild(3).gameObject.SetActive(true);
            }
        }
        
        private void TryStartSpawnLoop()
        {
            if (_ostrichSpawner == null && _ostrichSpawnPoint != null)
            {
                _ostrichSpawner = Manager.SpawnManager.CreateSpawner(
                    "OstrichSpawner",
                    _ostrichSpawnPoint,
                    "AnimalEnemy",  
                    2,               
                    5f             
                );
            }

            _ostrichSpawner?.StartSpawning();
        }

        private void StopSpawnLoop()
        {
            if (_ostrichSpawner != null)
            {
                _ostrichSpawner.StopSpawning();
            }
        }
        private void MoveToBarnOnce()
        {
            _reachedBarn = false;
            if (_aiPath != null)
            {
                _aiPath.canMove = true;
                _aiPath.destination = _barnTransform.position;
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
        private void StopMoving()
        {
            if (_aiPath != null) _aiPath.canMove = false;
            if (_destinationSetter != null) _destinationSetter.enabled = false;
        }
        
        private void UpdateAnimation(Vector2 direction)
        {
            if (_animator == null) return;
            
            float speed = direction.magnitude;
            _animator.SetFloat(Speed, speed);
            
            if(_currentPhaseNumber == 1)
            {
                _facing = 0;
            }

            if (speed < 0.0001f) return;

            int newFacing;

            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                newFacing = 2; // side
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
