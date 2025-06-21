using System.Collections.Generic;
using _Boss.Scripts.Gameplay.Controls.Enemy;
using Boss.Gameplay.Controls;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Managers
{
    public class BossEnemyFetcher
    {
        private List<string> _enemyNames = new()
        {
            "Enemy1",
            "Enemy2",
            "Enemy3",
            "Enemy4",
            "Enemy5"
        };

        private Dictionary<string, List<BossBaseEnemy>> _enemyPool = new();

        public BossBaseEnemy GetRandomEnemy()
        {
            var enemyName = _enemyNames[Random.Range(0, _enemyNames.Count)];
            return GetEnemy(enemyName);
        }

        private BossBaseEnemy GetEnemy(string enemyName)
        {
            if(_enemyPool.TryGetValue(enemyName, out var enemyList) && enemyList.Count > 0)
            {
                var enemy = enemyList[0];
                enemyList.RemoveAt(0);
                return enemy;
            }
            else
            {
                var newEnemy = CreatEnemy(enemyName);
                return newEnemy;
            }
        }

        public BossBaseEnemy CreatEnemy(string enemyName)
        {
            var enemy = Resources.Load<BossBaseEnemy>(enemyName);
            if(_enemyPool.TryGetValue(enemyName, out var enemyList))
            {
                enemyList.Add(enemy);
            }
            else
            {
                _enemyPool.Add(enemyName, new List<BossBaseEnemy> { enemy });
            }

            return enemy;
        }
    }
}