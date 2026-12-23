using System;
using UnityEngine;

/// <summary>
/// Serializable snapshot for the offline prototype save slot.
/// Schema version 3 adds world progress while retaining earlier fields.
/// </summary>
[Serializable]
public sealed class GameSaveData
{
    public int schemaVersion = 3;
    public string levelId = "level_01_echoing_ravine";
    public string checkpointId = "ravine_start";
    public Vector3 checkpointPosition;
    public Quaternion checkpointRotation = Quaternion.identity;
    public float playerHealth = 100f;
    public float playerEnergy = 100f;
    public string savedAtUtc;
    public InventorySaveData inventory = new InventorySaveData();
    public WorldProgressData worldProgress = new WorldProgressData();
}
