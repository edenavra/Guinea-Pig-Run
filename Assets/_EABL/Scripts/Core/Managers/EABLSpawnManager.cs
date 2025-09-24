using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace EABL.Core
{
    public class EABLSpawnManager : EABLBaseMono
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
        }

        
        public EABLEnemySpawner CreateSpawner(
            string name,
            Transform spawnPoint,
            string poolKey,
            int count,
            float interval)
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

        public List<GameObject> SpawnInitialLevel(LevelConfig config, Scene targetScene, bool activate = false)
        {
            if (config == null)
            {
                EABLDebug.LogError("[SpawnManager] LevelConfig is null!");
                return null;
            }
            CurrentLevelConfig = config;
            List<GameObject> spawnedObjects = new();

            GameObject Spawn(string key, Vector3 pos)
            {
                var prefab = Resources.Load<GameObject>(key);
                if (prefab == null) return null;

                var obj = Object.Instantiate(prefab, pos, Quaternion.identity);
                SceneManager.MoveGameObjectToScene(obj, targetScene);
                obj.SetActive(activate); 
                spawnedObjects.Add(obj);
                return obj;
            }

            // World
            Spawn(config.worldKey, Vector3.zero);

            // Barn
            var barn = Spawn(config.barnKey, config.barnPosition);

            // Player
            var player = Spawn(config.playerKey, config.playerSpawn);
            if (player != null)
                Manager.EventManager.InvokeEvent(EABLEventName.OnPlayerSpawned, player);

            // Boss
            var boss = Spawn(config.bossKey, config.bossSpawn);
            if (boss != null)
            {
                var ostrichSpawnGO = new GameObject("OstrichSpawnPoint");
                ostrichSpawnGO.transform.position = config.ostrichSpawnPoint;
                SceneManager.MoveGameObjectToScene(ostrichSpawnGO, targetScene);
                ostrichSpawnGO.SetActive(activate);

                var bossScript = boss.GetComponent<_EABL.Scripts.Gameplay.Controls.Boss.EABLBoss>();
                if (bossScript != null)
                {
                    bossScript.SetReferences(
                        player != null ? player.transform : null,
                        barn != null ? barn.transform : null,
                        ostrichSpawnGO.transform
                    );
                }
            }

            // UI
            var ui = Spawn(config.uiKey, Vector3.zero);
            if (ui != null)
            {
                SceneManager.MoveGameObjectToScene(ui, targetScene);
            }
            
            // Water
            foreach (var pos in config.waterSpawnPoints)
                Spawn(config.waterKey, pos);

            // Hay
            foreach (var pos in config.haySpawnPoints)
                Spawn(config.hayKey, pos);

            return spawnedObjects;
        }

        public void Reset()
        {
            StopAllSpawners();
            _spawners.Clear();
            EnemyProvider.ClearAll();
        }

    }
}