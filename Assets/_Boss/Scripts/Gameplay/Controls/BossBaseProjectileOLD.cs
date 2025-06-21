using System.Collections;
using Boss.Core;
using UnityEngine;

namespace Boss.Gameplay.Controls
{
    /*public class BossBaseProjectileOLD : BossBaseMono, IBossBaseProjectile
    {
       
        [SerializeField] private float speed = 5f;
        private virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Enemy"))
            {
                collision.gameObject.SetActive(false);
                gameObject.SetActive(false);
            }
        }
    
        private Transform _target;
        public void FlyTowardsEnemy(Transform target)
        {
            _target = target;
            transform.up = _target.position - transform.position;
            StartCoroutine(FlyCoroutine());
        }
        
        private IEnumerator FlyCoroutine()
        {
            while (_target != null)
            {
                //transform.position = Vector3.MoveTowards(transform.position, _target.position, 5f * Time.deltaTime);
                yield return null;
                MoveStepTowardsTarget();
                
            }
        }

        private void OnBecameInvisible()
        {
            gameObject.SetActive(false);
        }

        private void MoveStepTowardsTarget()
        {
            if (_target != null)
            {
                transform.position += transform.up * (speed * Time.deltaTime);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        private void CheckHit()
        {
            var  distance = Vector3.Distance(transform.position, _target.position);
            if(distance < 0.1f)
            {
                Hit();
            }
        }

        private void Hit()
        {
            Destroy(_target.gameObject);
            Destroy(gameObject);
        }
    }*/
}