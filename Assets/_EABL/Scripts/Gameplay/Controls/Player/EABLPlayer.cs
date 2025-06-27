using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.Player
{
    public class EABLPlayer : EABLBaseMono
    {
        [SerializeField] private float speed;
        private float _baseSpeed;
        //[SerializeField] private BossProjectilePool _projectilePool;
        //[SerializeField] private Transform _firePoint;
        //[SerializeField] private float _fireRate = 1.5f;
        private EABLPlayerGun _gun;
        
        public bool IsStatic => _direction == Vector3.zero;
        
        private float _lastFireTime;
        //private Vector3 _lastPosition;
        //private bool _isMoving;
        private float _boostEndTime = 0f;
        private Vector3 _direction;
        //private float _timer;
        
        private void Start()
        {
            if (_gun == null)
            {
                _gun = GetComponentInChildren<EABLPlayerGun>();
            }
            if (_gun != null)
            {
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
            //CheckShooting();
        }

        private void CheckInput()
        {
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");

            _direction = new Vector3(horizontal, vertical, 0).normalized;

            transform.position += _direction * (Time.deltaTime * speed);

            //_isMoving = (transform.position != _lastPosition);
            //_lastPosition = transform.position;
        }
        public void BoostSpeed(float factor, float duration)
        {
            speed = _baseSpeed * factor;
            _boostEndTime = Time.time + duration;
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