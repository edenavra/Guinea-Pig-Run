using System;
using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Managers;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EABL.Core
{
    public class EABLSpawnManager : IDisposable
    {
        public EABLEnemiesProvider EnemyProvider { get; set; }
        public EABLGenericPoolManager GenericPool { get; private set; }
        
        private readonly List<EABLEnemySpawner> _spawners = new();
        public LevelConfig CurrentLevelConfig { get; set; }
        public void Init()
        {
            var existingProvider = GameObject.Find("EnemiesProvider");
            if (existingProvider != null)
            {
                EABLDebug.Log("[SpawnManager] Destroying old EnemiesProvider");
                Object.Destroy(existingProvider);
            }

            GameObject enemiesGo = new("EnemiesProvider");
            EnemyProvider = enemiesGo.AddComponent<EABLEnemiesProvider>();
            Object.DontDestroyOnLoad(enemiesGo);

            var existingPools = GameObject.Find("Pools");
            if (existingPools != null)
            {
                EABLDebug.Log("[SpawnManager] Destroying old Pools root");
                Object.Destroy(existingPools);
            }

            GenericPool = new EABLGenericPoolManager("");
            
            EABLCoreManager.Instance.EventManager.AddListener(EABLEventName.OnGameOver, obj => StopAllSpawners());
            EABLCoreManager.Instance.EventManager.AddListener(EABLEventName.OnVictory, obj => StopAllSpawners());
            EABLCoreManager.Instance.EventManager.AddListener(EABLEventName.OnGameReset, obj => Reset());
        }
        
        public void Dispose()
        {
            Reset();
            EnemyProvider = null;
            GenericPool = null;
            EABLCoreManager.Instance.EventManager.RemoveListener(EABLEventName.OnGameOver, obj => StopAllSpawners());
            EABLCoreManager.Instance.EventManager.RemoveListener(EABLEventName.OnVictory, obj => StopAllSpawners());
            EABLCoreManager.Instance.EventManager.RemoveListener(EABLEventName.OnGameReset, obj => Reset());
        }
        
        public EABLEnemySpawner CreateSpawner(string name, Transform spawnPoint, string poolKey, int count, float interval)
        {
            GameObject go = new(name);
            var spawner = go.AddComponent<EABLEnemySpawner>();
            spawner.Configure(poolKey, spawnPoint, count, interval);
            _spawners.Add(spawner);
            return spawner;
        }

        public void RemoveSpawner(EABLEnemySpawner spawner)
        {
            if (_spawners.Contains(spawner))
            {
                _spawners.Remove(spawner);
                if (spawner != null)
                {
                    Object.Destroy(spawner.gameObject);
                }
            }
        }

        public void StopAllSpawners()
        {
            if (_spawners.Count == 0) return;
            foreach (var spawner in _spawners)
            {
                if (spawner != null)
                {
                    spawner.StopSpawning();
                }
            }
        }
        
        public List<GameObject> SpawnInitialLevel(LevelConfig config, UnityEngine.SceneManagement.Scene targetScene, bool activate = false)
        {
            var levelSpawner = new EABLLevelSpawner(targetScene, this, activate);
            return levelSpawner.SpawnLevel(config);
        }

        public void Reset()
        {
            StopAllSpawners();
            _spawners.Clear();
            EnemyProvider.ClearAll();
        }

        
    }
}