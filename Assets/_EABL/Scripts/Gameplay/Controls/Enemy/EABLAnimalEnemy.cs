using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using _EABL.Scripts.Gameplay.Providers;
using Unity.VisualScripting;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLAnimalEnemy : EABLBaseMono
    {
        public enum AnimalState { Idle, Aggressive }

        [Header("Movement")]
        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float damageToPlayer = 10f;
        [SerializeField] private bool rotateTransformToDirection = false;

        [Header("Animation Params (Animator)")]
        [SerializeField] private string speedParam = "Speed";
        [SerializeField] private string frontParam = "Front";
        [SerializeField] private float speedEpsilon = 0.01f;

        private AnimalState _state = AnimalState.Idle;
        private Vector2 _moveDirection = Vector2.right;
        private Vector2 _lastNonZeroMoveDir = Vector2.down; 

        // Animation
        private Animator _anim;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _anim = GetComponent<Animator>();
            _sr = GetComponentInChildren<SpriteRenderer>(); 
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
        }
        
        private void OnEnable()
        {
            var hitBox = GetComponent<EABLEnemyHitBox>();
            hitBox?.ResetHealth();
            _state = AnimalState.Idle;
            _moveDirection = Vector2.right;
            _lastNonZeroMoveDir = Vector2.down;
            UpdateVisuals();
            Activate();
        }
        private void OnDisable()
        {
            if (_state == AnimalState.Aggressive && Manager.SpawnManager.EnemyProvider != null)
            {
                Manager.SpawnManager.EnemyProvider.RemoveEnemy(transform);
            }
        }

        private void Update()
        {
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Activate();
                Debug.Log("Animal activated!");
            }
#endif
            if (_state == AnimalState.Aggressive)
            {
                Move();
            }

            UpdateVisuals(); 
        }

        public void Activate()
        {
            if (_state == AnimalState.Aggressive)
                return;

            _state = AnimalState.Aggressive;
            _moveDirection = GetRandomDirection();
            _lastNonZeroMoveDir = _moveDirection;
            Manager.SpawnManager.EnemyProvider.AddEnemy(transform);
            //GetComponent<Animator>()?.SetTrigger("Angry");
        }

        private void Move()
        {
            transform.position += (Vector3)_moveDirection * moveSpeed * Time.deltaTime;

            if (rotateTransformToDirection && _moveDirection.sqrMagnitude > speedEpsilon)
            {
                transform.up = _moveDirection; 
            }
        }

        private void UpdateVisuals()
        {
            float currentSpeed = (_state == AnimalState.Aggressive) ? _moveDirection.magnitude * moveSpeed : 0f;
            if (_anim != null)
            {
                _anim.SetFloat(speedParam, currentSpeed);
            }

            Vector2 dir = _moveDirection.sqrMagnitude > speedEpsilon ? _moveDirection : _lastNonZeroMoveDir;
            if (_moveDirection.sqrMagnitude > speedEpsilon)
                _lastNonZeroMoveDir = _moveDirection;

            bool isFront = dir.y < 0f;
            if (_anim != null)
            {
                _anim.SetBool(frontParam, isFront);
            }

            if (_sr != null)
            {
                if (Mathf.Abs(dir.x) > 0.001f)
                    _sr.flipX = dir.x < 0f;
            }
        }

        private Vector2 GetRandomDirection()
        {
            float angle = Random.Range(0f, 360f);
            float angleRad = angle * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (_state != AnimalState.Aggressive)
                return;

            GameObject other = collision.gameObject;

            if (other.CompareTag("Player"))
            {
                HandlePlayerCollision(other);
            }
            else 
            //if (other.CompareTag("Obstacle") || other.CompareTag("Wall"))
            {
                ChangeDirectionOnWallHit();
                UpdateVisuals(); 
            }
        }

        private void HandlePlayerCollision(GameObject playerObject)
        {
            var player = playerObject.GetComponent<EABLPlayerHitBox>();
            player?.TakeDamage(damageToPlayer);
        }

        private void ChangeDirectionOnWallHit()
        {
            Vector2 newDir = -_moveDirection;
            var player = FindAnyObjectByType<EABLPlayerHitBox>();
            if (player != null)
            {
                Vector2 toPlayer = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
                float angleToPlayer = Vector2.SignedAngle(newDir, toPlayer);
                float steerAngle = Mathf.Clamp(angleToPlayer, -10f, 10f);
                float finalAngle = Vector2.SignedAngle(Vector2.right, newDir) + steerAngle;
                float finalAngleRad = finalAngle * Mathf.Deg2Rad;
                newDir = new Vector2(Mathf.Cos(finalAngleRad), Mathf.Sin(finalAngleRad)).normalized;
            }

            _moveDirection = newDir;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_state != AnimalState.Aggressive)
                return;

            if (other.CompareTag("HayProjectile"))
            {
                HandleProjectileHit(other);
                UpdateVisuals();
            }
        }

        private void HandleProjectileHit(Collider2D other)
        {
            var proj = other.GetComponent<EABLHayProjectile>();
            if (proj != null && proj.Direction.sqrMagnitude > 0.01f)
            {
                Vector2 bulletDir = proj.Direction.normalized;
                _moveDirection = Vector2.Perpendicular(bulletDir).normalized;
            }
            //proj.ReturnToPool();
        }

        private void OnDestroy()
        {
            if (_state == AnimalState.Aggressive && Manager.SpawnManager.EnemyProvider != null)
            {
                Manager.SpawnManager.EnemyProvider.RemoveEnemy(transform);
            }
        }
        
        public void ResetEnemy()
        {
            var hitBox = GetComponent<EABLEnemyHitBox>();
            hitBox?.ResetHealth();
            
            if (Manager.SpawnManager.EnemyProvider != null)
                Manager.SpawnManager.EnemyProvider.RemoveEnemy(transform);

            Manager.SpawnManager.GenericPool.Return("AnimalEnemy", this);
        }

    }
}
