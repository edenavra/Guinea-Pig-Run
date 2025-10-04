using System;
using _EABL.Scripts.Gameplay.Providers;
using EABL.Core;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLCoreManager
    {
        public static EABLCoreManager Instance { get; private set; }

        public EABLEventManager EventManager;
        public EABLSpawnManager SpawnManager;
        public EABLGameStateManager GameStateManager;
        public EABLSoundManager SoundManager;

        public EABLCoreManager()
        {
            Instance = this;
        }

        public void LoadManagers(Action onComplete)
        {
            var existingCore = GameObject.Find("CoreManagers");
            if (existingCore != null)
            {
                EABLDebug.Log("[CoreManager] Destroying old CoreManagers");
                UnityEngine.Object.Destroy(existingCore);
            }

            EABLDebug.Log("[CoreManager] Init Managers");

            var go = new GameObject("CoreManagers");
            UnityEngine.Object.DontDestroyOnLoad(go);

            go.AddComponent<EABLMonoManagerObject>();

            EventManager = new EABLEventManager();
            SpawnManager = go.AddComponent<EABLSpawnManager>();
            SpawnManager.Init();
            SoundManager = go.AddComponent<EABLSoundManager>();
            GameStateManager = go.AddComponent<EABLGameStateManager>();

            onComplete?.Invoke();
        }
        
    }
}