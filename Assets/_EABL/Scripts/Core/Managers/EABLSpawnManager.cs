using _EABL.Scripts.Core.Managers;
using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;

namespace EABL.Core
{
    public class EABLSpawnManager
    {
        public EABLEnemiesProvider EnemyProvider { get; set; }
        public EABLGenericPoolManager GenericPool { get; private set; }
        public void Init()
        {
            GameObject enemiesGO = new("EnemiesProvider");
            EnemyProvider = enemiesGO.AddComponent<EABLEnemiesProvider>();
            Object.DontDestroyOnLoad(enemiesGO);
            
            GenericPool = new EABLGenericPoolManager("");
            
        }
    }
}