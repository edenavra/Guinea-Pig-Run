using System;
using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using _Boss.Scripts.Gameplay.Controls.Player;
using Boss.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Boss.Gameplay.Controls
{
    public class BossPlayer : BossBaseMono
    {
        [SerializeField] private float speed;
        //[SerializeField] private BossProjectilePool _projectilePool;
        //[SerializeField] private Transform _firePoint;
        //[SerializeField] private float _fireRate = 1.5f;
        [SerializeField] private BossPlayerGun gun;
        
        public bool IsStatic => _direction == Vector3.zero;
        
        private float _lastFireTime;
        //private Vector3 _lastPosition;
        //private bool _isMoving;
        
        private Vector3 _direction;
        //private float _timer;
        
        private void Start()
        {
            if (gun == null)
            {
                gun = GetComponentInChildren<BossPlayerGun>();
            }
            gun.Init(this);
        }
        public void Update()
        {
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