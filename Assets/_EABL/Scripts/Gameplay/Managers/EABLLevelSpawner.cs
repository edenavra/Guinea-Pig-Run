using System.Collections.Generic;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Boss;
using EABL.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _EABL.Scripts.Gameplay.Managers
{
    // Handles spawning and setup of the entire level:
    // player, boss, environment, and interactable objects.
    public class EABLLevelSpawner
    {
        private readonly Scene _targetScene;
        private readonly bool _activate;
        private readonly List<GameObject> _spawnedObjects = new();
        private readonly EABLSpawnManager _spawnManager;

        public EABLLevelSpawner(Scene targetScene, EABLSpawnManager spawnManager, bool activate = false)
        {
            _targetScene = targetScene;
            _spawnManager = spawnManager;
            _activate = activate;
        }

        // Instantiates a prefab by key and assigns it to the scene.
        private GameObject Spawn(string key, Vector3 pos)
        {
            var prefab = Resources.Load<GameObject>(key);
            if (prefab == null) return null;

            var obj = Object.Instantiate(prefab, pos, Quaternion.identity);
            SceneManager.MoveGameObjectToScene(obj, _targetScene);
            obj.SetActive(_activate);
            _spawnedObjects.Add(obj);
            return obj;
        }

        // Spawns all level components according to the given configuration.
        public List<GameObject> SpawnLevel(LevelConfig config)
        {
            _spawnManager.CurrentLevelConfig = config;

            // World
            Spawn(config.worldKey, Vector3.zero);

            // Barn
            var barn = Spawn(config.barnKey, config.barnPosition);

            // Player
            var player = Spawn(config.playerKey, config.playerSpawn);
            if (player != null)
                EABLCoreManager.Instance.EventManager.InvokeEvent(EABLEventName.OnPlayerSpawned, player);

            // Boss setup
            var boss = Spawn(config.bossKey, config.bossSpawn);
            if (boss != null)
            {
                var ostrichSpawnGO = new GameObject("OstrichSpawnPoint");
                ostrichSpawnGO.transform.position = config.ostrichSpawnPoint;
                SceneManager.MoveGameObjectToScene(ostrichSpawnGO, _targetScene);
                ostrichSpawnGO.SetActive(_activate);

                var bossScript = boss.GetComponent<EABLBoss>();
                if (bossScript != null)
                {
                    bossScript.SetReferences(
                        player?.transform,
                        barn?.transform,
                        ostrichSpawnGO.transform
                    );
                }
            }

            // UI
            Spawn(config.uiKey, Vector3.zero);

            // Water and Hay power-ups
            foreach (var pos in config.waterSpawnPoints)
                Spawn(config.waterKey, pos);
            foreach (var pos in config.haySpawnPoints)
                Spawn(config.hayKey, pos);

            return _spawnedObjects;
        }
    }
}
