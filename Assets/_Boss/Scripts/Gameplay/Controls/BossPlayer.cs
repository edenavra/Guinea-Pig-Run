using System;
using Boss.Core;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    public class BossPlayer : BossBaseMono
    {
        [SerializeField] private float _speed;
        [SerializeField] private BossProjectilePool _projectilePool;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private float _fireRate = 0.5f;

        private float _lastFireTime;
        private Vector3 _lastPosition;
        private bool _isMoving;

        public void Update()
        {
            CheckInput();
            CheckShooting();
        }

        private void CheckInput()
        {
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");

            var direction = new Vector3(horizontal, vertical, 0).normalized;

            transform.position += direction * Time.deltaTime * _speed;

            _isMoving = (transform.position != _lastPosition);
            _lastPosition = transform.position;
        }

        private void CheckShooting()
        {
            if (!_isMoving && Time.time > _lastFireTime + _fireRate)
            {
                Shoot();
                _lastFireTime = Time.time;
            }
        }

        private void Shoot()
        {
            GameObject bullet = _projectilePool.GetBullet();
            bullet.transform.position = _firePoint.position;
            bullet.transform.rotation = _firePoint.rotation;
            bullet.GetComponent<Rigidbody2D>().linearVelocity = _firePoint.up * 10f;
        }
    }
}