using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Controls.Enemy;
using _EABL.Scripts.Gameplay.Controls.GunAndProjectiles;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;

namespace EABL.Core
{
    public class EABLSpawnManager : EABLBaseMono
    {
        public EABLEnemiesProvider EnemyProvider { get; set; }
        public EABLGenericPoolManager GenericPool { get; private set; }
        
        private readonly List<EABLEnemySpawner> _spawners = new();
        public void Init()
        {
            GameObject enemiesGo = new("EnemiesProvider");
            EnemyProvider = enemiesGo.AddComponent<EABLEnemiesProvider>();
            Object.DontDestroyOnLoad(enemiesGo);
            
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
            foreach (var spawner in _spawners)
            {
                if (spawner != null)
                {
                    spawner.StopSpawning();
                }
            }
        }
        
        public void Reset()
        {
            _spawners.Clear();

            EnemyProvider.ClearAll();
        }

    }
}