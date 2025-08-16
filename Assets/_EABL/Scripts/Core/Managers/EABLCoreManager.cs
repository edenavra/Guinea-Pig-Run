using System;
using _EABL.Scripts.Gameplay.Providers;
using EABL.Core;
using UnityEngine;

namespace _EABL.Scripts.Core.Managers
{
    public class EABLCoreManager
    {
        public static EABLCoreManager Instance { get; private set; }

        public EABLEventManager EventManager;

        public EABLSpawnManager SpawnManager;//spawn data
        
        public EABLGameStateManager GameStateManager; // game state manager

        public EABLCoreManager()
        {
            Instance = this;
        }

        public void LoadManagers(Action onComplete)
        {
            EABLDebug.Log("InitManagers");

            GameObject temp = new GameObject("MonoManager");
            temp.AddComponent<EABLMonoManagerObject>();

            EventManager = new();
            SpawnManager = new();
            SpawnManager.Init();
            GameStateManager = new();
            
            
            onComplete?.Invoke();
        }
    }
}