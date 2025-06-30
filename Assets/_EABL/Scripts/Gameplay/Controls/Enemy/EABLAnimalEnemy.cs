using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Controls.Player;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLAnimalEnemy : EABLBaseMono
    {
        public enum AnimalState { Idle, Aggressive }

        [SerializeField] private float moveSpeed = 3f;
        [SerializeField] private float damageToPlayer = 3f;

        private AnimalState _state = AnimalState.Idle;
        private Vector2 _moveDirection = Vector2.right;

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
        }

        public void Activate()
        {
            if (_state == AnimalState.Aggressive)
                return;

            _state = AnimalState.Aggressive;
            _moveDirection = GetRandomDirection();
            Manager.SpawmManager.EnemyProvider.AddEnemy(transform);
            //GetComponent<Animator>()?.SetTrigger("Angry");
        }

        private void Move()
        {
            transform.position += (Vector3)_moveDirection * moveSpeed * Time.deltaTime;
            transform.up = _moveDirection;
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
            else if (other.CompareTag("Obstacle") || other.CompareTag("Wall"))
            {
                ChangeDirectionOnWallHit();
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

            //Destroy(other);
            //TODO: Return to pool instead of destroying
        }

        private void OnDestroy()
        {
            if (_state == AnimalState.Aggressive && Manager.SpawmManager.EnemyProvider != null)
            {
                Manager.SpawmManager.EnemyProvider.RemoveEnemy(transform);
            }
        }
    }
}
