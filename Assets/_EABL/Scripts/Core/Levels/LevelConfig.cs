using System.Collections.Generic;
using UnityEngine;

// ScriptableObject that stores level setup and spawn positions.
// Used by the loader and spawn manager to build each level.
[CreateAssetMenu(fileName = "LevelConfig", menuName = "Configs/LevelConfig")]
public class LevelConfig : ScriptableObject
{
    [Header("Spawns")]
    public Vector3 playerSpawn;
    public Vector3 bossSpawn;
    public Vector3 barnPosition;
    public Vector3 ostrichSpawnPoint;
    public List<Vector3> waterSpawnPoints;
    public List<Vector3> haySpawnPoints;
    
    [Header("Resource Keys (match prefab names in Resources folder)")]
    public string playerKey = "Player";
    public string bossKey = "Boss";
    public string barnKey = "Barn";
    public string uiKey = "UIRoot";
    public string worldKey = "World";
    public string waterKey = "Water";
    public string hayKey = "Hay";
}