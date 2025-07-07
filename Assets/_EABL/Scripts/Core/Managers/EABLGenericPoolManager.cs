using System.Collections.Generic;
using UnityEngine;
using _EABL.Scripts.Core.BaseMono;
using EABL.Core;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLGenericPoolManager
    {
        private class PoolData
        {
            public Queue<MonoBehaviour> Pool = new();
            public MonoBehaviour Prefab;
            public Transform PoolParent;
        }

        private readonly Dictionary<string, PoolData> _pools = new();
        private readonly string _resourceRoot;

        private readonly Transform _globalPoolRoot;

        public EABLGenericPoolManager(string resourceRoot)
        {
            _resourceRoot = resourceRoot;

            var rootGO = new GameObject("Pools");
            Object.DontDestroyOnLoad(rootGO);
            _globalPoolRoot = rootGO.transform;
        }

        public T Get<T>(string prefabName) where T : MonoBehaviour
        {
            if (!_pools.TryGetValue(prefabName, out var poolData))
            {
                var prefab = Resources.Load<T>($"{_resourceRoot}{prefabName}");
                if (prefab == null)
                {
                    EABLDebug.LogWarning($"[GenericPool] Prefab not found at path: {_resourceRoot}{prefabName}");
                    return null;
                }

                var poolGO = new GameObject($"Pool_{prefabName}");
                poolGO.transform.SetParent(_globalPoolRoot);

                poolData = new PoolData
                {
                    Prefab = prefab,
                    PoolParent = poolGO.transform
                };

                _pools[prefabName] = poolData;
            }

            if (poolData.Pool.Count > 0)
            {
                var instance = poolData.Pool.Dequeue();
                instance.gameObject.SetActive(true);
                return instance as T;
            }

            var newInstance = Object.Instantiate(poolData.Prefab, poolData.PoolParent);
            return newInstance as T;
        }

        public void Return(string prefabName, MonoBehaviour instance)
        {
            if (!_pools.TryGetValue(prefabName, out var poolData))
            {
                EABLDebug.LogWarning($"[GenericPool] Trying to return unknown prefab: {prefabName}");
                Object.Destroy(instance.gameObject);
                return;
            }

            instance.transform.SetParent(poolData.PoolParent);
            instance.gameObject.SetActive(false);
            poolData.Pool.Enqueue(instance);
        }

        public void Preload<T>(string prefabName, int amount) where T : MonoBehaviour
        {
            for (int i = 0; i < amount; i++)
            {
                var instance = Get<T>(prefabName);
                Return(prefabName, instance);
            }
        }
    }
}
