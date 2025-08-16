using System;
using _EABL.Scripts.Core.BaseMono;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLBaseEnemy: EABLBaseMono
    {
        [SerializeField] private float speed = 2f;
        private Vector3 _initialPosition;
        private Vector3 _targetPosition;

        private void Awake()
        {
            Manager.SpawnManager.EnemyProvider.AddEnemy(transform);
        }

        private void Start()
        {
            _initialPosition = transform.position;
            SetNewTargetPosition();
        }

        private void Update()
        {
            // תנועה לעבר היעד
            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, speed * Time.deltaTime);

            // אם האויב הגיע ליעד, קבע יעד חדש
            if (Vector3.Distance(transform.position, _targetPosition) < 0.1f)
            {
                SetNewTargetPosition();
            }
        }

        private void SetNewTargetPosition()
        {
            float randomX = Random.Range(-2f, 2f);
            float randomY = Random.Range(-2f, 2f);
            _targetPosition = _initialPosition + new Vector3(randomX, randomY, 0);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            /*if (other.CompareTag("Projectile"))
            {
                // מחיקת האויב והחזרת הכדור לבריכה
                other.gameObject.SetActive(false);
                Destroy(gameObject);
            }*/
        }
        
        private void OnDestroy()
        {
            if (Manager?.SpawnManager?.EnemyProvider != null)
            {
                Manager.SpawnManager.EnemyProvider.RemoveEnemy(this.transform);
            }
        }

    }
}