using System.Collections.Generic;
using _Boss.Scripts.Gameplay.Controls.BossGunAndProjectiles;
using Boss.Core;
using Unity.VisualScripting;
using UnityEngine;

namespace _Boss.Scripts.Gameplay.Controls
{
    public class BossProjectilePool: BossBaseMono
    {
        [System.Serializable]
        protected class ProjectilePoolEntry
        {
            public ProjectileType poolId;
            public BossBaseProjectile prefab;
            public int poolSize;
        }
        
        [SerializeField] private ProjectilePoolEntry[] projectileTypes;
        
        private readonly Dictionary<ProjectileType, Queue<BossBaseProjectile>> _pools = new();
        private readonly Dictionary<ProjectileType, BossBaseProjectile> _loadedPrefabs = new();

        private void Awake()
        {
            foreach (var entry in projectileTypes)
            {
                var queue = new Queue<BossBaseProjectile>();
                for (int i = 0; i < entry.poolSize; i++)
                {
                    var bullet = Instantiate(entry.prefab);
                    bullet.gameObject.SetActive(false);
                    queue.Enqueue(bullet);
                }

                _pools[entry.poolId] = queue;
                _loadedPrefabs[entry.poolId] = entry.prefab;
            }
        }
        public BossBaseProjectile GetBullet(ProjectileType poolId)
        {
            if (!_pools.ContainsKey(poolId))
            {
                Debug.LogWarning($"No pool found for id: {poolId}");
                return null;
            }

            var queue = _pools[poolId];
            if (queue.Count > 0)
            {
                var bullet = queue.Dequeue();
                bullet.gameObject.SetActive(true);
                return bullet;
            }

            if (_loadedPrefabs.TryGetValue(poolId, out var prefab))
            {
                var newBullet = Instantiate(prefab);
                return newBullet;
            }

            Debug.LogWarning($"Prefab not found for type: {poolId}");
            return null;
        }

        public void ReturnBullet(ProjectileType poolId, BossBaseProjectile bullet)
        {
            bullet.gameObject.SetActive(false);
            if (_pools.ContainsKey(poolId))
            {
                _pools[poolId].Enqueue(bullet);
            }
            else
            {
                Destroy(bullet.gameObject);
            }
        }
    }
}