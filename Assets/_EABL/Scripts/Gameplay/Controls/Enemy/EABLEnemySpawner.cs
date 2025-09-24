using System.Collections;
using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using UnityEngine;
using EABL.Core;
using _EABL.Scripts.Core.Managers;
using NUnit.Framework;
using Unity.VisualScripting;

namespace _EABL.Scripts.Gameplay.Controls.Enemy
{
    public class EABLEnemySpawner : EABLBaseMono
    {
        [SerializeField] private string enemyPoolKey;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private float spawnInterval = 10f;
        [SerializeField] private int spawnCount = 2;
        [SerializeField] private bool autoStart = false;

        private Coroutine _spawnRoutine;
        private List<EABLAnimalEnemy> _spawnedEnemies = new();
        void OnEnable()
        {
            Manager.EventManager.AddListener(EABLEventName.OnGameReset, ResetSpawner);
        }
        void OnDisable()
        {
            Manager.EventManager.RemoveListener(EABLEventName.OnGameReset, ResetSpawner);
        }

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
                var enemy = Manager.SpawnManager.GenericPool.Get<EABLAnimalEnemy>(enemyPoolKey);
                if (enemy == null) continue;
                
                _spawnedEnemies.Add(enemy);
                Vector3 offset = Random.insideUnitCircle * 0.5f;
                enemy.transform.position = spawnPoint.position + offset;
                enemy.Activate();
            }
        }
        public void ResetSpawner(object obj)
        {
            StopSpawning();

            foreach (var enemy in _spawnedEnemies)
            {
                if (enemy != null)
                {
                    enemy.ResetEnemy();
                }
            }

            _spawnedEnemies.Clear();
        }
    }
}