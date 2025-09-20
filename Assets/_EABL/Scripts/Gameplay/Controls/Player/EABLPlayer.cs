using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayer : EABLBaseMono
    {
        [SerializeField] private float speed;
        private float _baseSpeed;

        [Header("Animation")]
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject frontModel;
        [SerializeField] private GameObject backModel;
        [SerializeField] private GameObject sideModel;
        [SerializeField] private string speedParam = "Speed"; 
        [SerializeField] private string facingParam = "Facing"; // int: 0=front, 1=back, 2=side

        private int _speedHash, _facingHash;
        private int currentFacing = 0;
        private float _lastFireTime;
        private float _boostEndTime = 0f;
        private Vector3 _direction;
        private EABLPlayerGun _gun;
        public Vector2 Direction2D => new Vector2(_direction.x, _direction.y);
        public float CurrentSpeed => speed;
        public float BaseSpeed => _baseSpeed;
        public bool IsStatic => _direction == Vector3.zero;
        public bool IsHitLocked { get; private set; } = false;
        private void Start()
        {
            // Animation param hashes
            _speedHash = Animator.StringToHash(speedParam);
            _facingHash = Animator.StringToHash(facingParam);

            if (animator != null)
            {
                animator.SetFloat(_speedHash, 0f);
                animator.SetInteger(_facingHash, 0); // Front
            }

            // Gun setup
            if (_gun == null)
            {
                _gun = GetComponentInChildren<EABLPlayerGun>();
                _gun.Init(this);
            }
            else
            {
                EABLDebug.LogError("Player is missing gun!");
            }

            _baseSpeed = speed;
        }

        public void Update()
        {
            if (_boostEndTime > 0 && Time.time > _boostEndTime)
            {
                speed = _baseSpeed;
                _boostEndTime = 0f;
            }

            CheckInput();
            HandleAnimation();  
        }

        private void CheckInput()
        {
            if (IsHitLocked) return;
            
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");

            _direction = new Vector3(horizontal, vertical, 0).normalized;
            transform.position += _direction * (Time.deltaTime * speed);
        }

        private void HandleAnimation()
        {
            if (animator == null) return;

            float spd = _direction.sqrMagnitude * (speed / _baseSpeed);
            animator.SetFloat(_speedHash, spd);
            
            if (_direction.sqrMagnitude < 0.001f)
                return;
            
            int newFacing;
            if (Mathf.Abs(_direction.x) > Mathf.Abs(_direction.y))
            {
                newFacing = 2;
                FlipSideModel(_direction.x);
            }
            else
            {
                newFacing = _direction.y > 0 ? 1 : 0;
            }

            if (newFacing != currentFacing)
            {
                SetFacing(newFacing);
            }
        }

        private void SetFacing(int facing)
        {
            animator.SetInteger(_facingHash, facing);
            ShowOnlyModel(facing);
            currentFacing = facing;
        }
        
        private void FlipSideModel(float dirX)
        {
            if (!sideModel) return;
            Vector3 ls = sideModel.transform.localScale;
            ls.x = Mathf.Abs(ls.x) * (dirX > 0 ? 1 : -1);
            sideModel.transform.localScale = ls;
        }
        
        private void ShowOnlyModel(int facing)
        {
            frontModel?.SetActive(facing == 0);
            backModel?.SetActive(facing == 1);
            sideModel?.SetActive(facing == 2);
        }
        public void BoostSpeed(float factor, float duration)
        {
            speed = _baseSpeed * factor;
            _boostEndTime = Time.time + duration;
        }
        public void ForceShowCurrentModel()
        {
            ShowOnlyModel(currentFacing);
        }

        /*private void CheckShooting()
        {
            _timer += Time.deltaTime;
            if (IsStatic && _timer >= _fireRate)
            {
                gun.Fire();
                _timer = 0;
                //_lastFireTime = Time.time;
            }
        }*/

        /*private void Shoot()
        {
            GameObject bullet = _projectilePool.GetBullet();
            bullet.transform.position = _firePoint.position;
            bullet.transform.rotation = _firePoint.rotation;
            bullet.GetComponent<Rigidbody2D>().linearVelocity = _firePoint.up * 10f;
        }*/
    }
}
