using System;
using EABL.Core;
using UnityEngine;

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

            EventManager = new EABLEventManager();
            SpawnManager = new EABLSpawnManager();
            SpawnManager.Init();
            SoundManager = new EABLSoundManager();
            SoundManager.Init();
            GameStateManager = new EABLGameStateManager();
            GameStateManager.Init(null);

            onComplete?.Invoke();
        }
        
    }
}