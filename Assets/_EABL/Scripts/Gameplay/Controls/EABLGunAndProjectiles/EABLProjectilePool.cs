using System.Collections.Generic;
using _EABL.Scripts.Core.BaseMono;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Gameplay.Controls.EABLGunAndProjectiles
{
    public class EABLProjectilePool: EABLBaseMono
    {
        [System.Serializable]
        protected class ProjectilePoolEntry
        {
            public EABLProjectileType poolId;
            public EABLBaseProjectile prefab;
            public int poolSize;
        }
        
        [SerializeField] private ProjectilePoolEntry[] projectileTypes;
        
        private readonly Dictionary<EABLProjectileType, Queue<EABLBaseProjectile>> _pools = new();
        private readonly Dictionary<EABLProjectileType, EABLBaseProjectile> _loadedPrefabs = new();

        private void Awake()
        {
            foreach (var entry in projectileTypes)
            {
                var queue = new Queue<EABLBaseProjectile>();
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
        public EABLBaseProjectile GetBullet(EABLProjectileType poolId)
        {
            if (!_pools.ContainsKey(poolId))
            {
                EABLDebug.LogWarning($"No pool found for id: {poolId}");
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

            EABLDebug.LogWarning($"Prefab not found for type: {poolId}");
            return null;
        }

        public void ReturnBullet(EABLProjectileType poolId, EABLBaseProjectile bullet)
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