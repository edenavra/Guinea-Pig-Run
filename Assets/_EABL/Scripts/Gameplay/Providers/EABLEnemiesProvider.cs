using System.Collections.Generic;
using System.Linq;
using _EABL.Scripts.Core.BaseMono;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Providers
{
    // Provides global access to all active enemies in the scene.
    // Used for targeting and AI logic.
    public class EABLEnemiesProvider : EABLBaseMono
    {
        private List<Transform> _enemies = new();
        public Transform BossTransform { get; set; }

        private void Awake()
        {
            Manager.SpawnManager.EnemyProvider = this;
        }

        // Returns the nearest enemy to a given position.
        public Transform GetNearestEnemy(Vector3 position)
        {
            CleanNullEnemies();
            if (_enemies.Count == 0) return null;

            return _enemies
                .OrderBy(enemy => Vector3.Distance(position, enemy.position))
                .FirstOrDefault();
        }

        public void AddEnemy(Transform enemy)
        {
            if (!_enemies.Contains(enemy))
                _enemies.Add(enemy);
        }

        public void RemoveEnemy(Transform enemy)
        {
            if (_enemies.Contains(enemy))
                _enemies.Remove(enemy);
        }

        public void ClearAll() => _enemies.Clear();

        // Removes any destroyed or null enemy references.
        private void CleanNullEnemies()
        {
            _enemies.RemoveAll(enemy => enemy == null);
        }
    }
}