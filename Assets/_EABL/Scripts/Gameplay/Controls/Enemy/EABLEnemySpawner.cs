using System.Collections;
using UnityEngine;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Enemy;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemySpawner : MonoBehaviour
    {
        [SerializeField] private string enemyPoolKey;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float spawnInterval = 10f;
        [SerializeField] private int spawnCount = 2;
        [SerializeField] private bool autoStart = false;

        private Coroutine _spawnRoutine;

        private void Start()
        {
            if (autoStart)
            {
                StartSpawning();
            }
        }

        public void StartSpawning()
        {
            if (_spawnRoutine == null)
            {
                _spawnRoutine = StartCoroutine(SpawnLoop());
            }
        }
        
        public void Configure(string poolKey, Transform point, int count, float interval)
        {
            enemyPoolKey = poolKey;
            spawnPoint = point;
            spawnCount = count;
            spawnInterval = interval;
        }

        public void StopSpawning()
        {
            if (_spawnRoutine != null)
            {
                StopCoroutine(_spawnRoutine);
                _spawnRoutine = null;
            }
        }

        private IEnumerator SpawnLoop()
        {
            yield return new WaitForSeconds(1f);
            while (true)
            {
                SpawnWave();
                yield return new WaitForSeconds(spawnInterval);
            }
        }

        private void SpawnWave()
        {
            if (spawnPoint == null)
            {
                Debug.LogWarning("Spawner has no spawnPoint!");
                return;
            }

            for (int i = 0; i < spawnCount; i++)
            {
                var enemy = EABLCoreManager.Instance.SpawnManager.GenericPool.Get<EABLAnimalEnemy>(enemyPoolKey);
                if (enemy == null) continue;

                Vector3 offset = Random.insideUnitCircle * 0.5f;
                enemy.transform.position = spawnPoint.position + offset;
                enemy.Activate();
            }
        }
    }
}