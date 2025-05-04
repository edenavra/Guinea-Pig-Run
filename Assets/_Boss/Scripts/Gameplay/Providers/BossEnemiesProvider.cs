using System;
using System.Linq;
using Boss.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Boss.Gameplay.Providers
{
    public class BossEnemiesProvider : BossBaseMono
    {
        [SerializeField] private Transform[] _enemies;
        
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
            return _enemies[Random.Range(0, _enemies.Length)];
        }

        public Transform GetNearestEnemy(Vector3 position)
        {
            if (_enemies == null || _enemies.Length == 0)
            {
                return null;
            }
            //TODO: add action on death
            _enemies = _enemies.Where(enemy => enemy != null).ToArray();
            return _enemies
                .OrderBy(enemy => Vector3.Distance(position, enemy.position))
                .FirstOrDefault();
        }
    }
}

