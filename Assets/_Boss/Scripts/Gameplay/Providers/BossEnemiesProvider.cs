using System;
using System.Collections.Generic;
using System.Linq;
using Boss.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Boss.Gameplay.Providers
{
    public class BossEnemiesProvider : BossBaseMono
    {
        [SerializeField] private List<Transform> _enemies;
        
        //TODO: remove singeltone
        public static BossEnemiesProvider Instance;
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        
        public Transform GetRandomEnemy()
        {
            if (_enemies == null || _enemies.Count == 0)
            {
                return null;
            }
            return _enemies[Random.Range(0, _enemies.Count)];
        }

        public Transform GetNearestEnemy(Vector3 position)
        {
            if (_enemies == null || _enemies.Count == 0)
            {
                return null;
            }
            //TODO: add action on death
            _enemies = _enemies.Where(enemy => enemy != null).ToList();
            return _enemies
                .OrderBy(enemy => Vector3.Distance(position, enemy.position))
                .FirstOrDefault();
        }
        public void AddEnemy(Transform enemy)
        {
            if (_enemies == null)
            {
                _enemies = new List<Transform>();
            }
            
            if (!_enemies.Contains(enemy))
            {
                _enemies.Add(enemy);
            }
        }
        
        public void RemoveEnemy(Transform enemy)
        {
            if (_enemies == null)
            {
                return;
            }
            
            if (_enemies.Contains(enemy))
            {
                _enemies.Remove(enemy);
            }
        }
    }
}

