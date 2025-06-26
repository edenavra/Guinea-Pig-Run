using _EABL.Scripts.Gameplay.Providers;
using UnityEngine;

namespace EABL.Core
{
    public class EABLSpawmManager
    {
        public EABLEnemiesProvider EnemyProvider { get; set; }

        public void Init()
        {
            GameObject go = new GameObject("EnemiesProvider");
            EnemyProvider = go.AddComponent<EABLEnemiesProvider>();
        }
    }
}