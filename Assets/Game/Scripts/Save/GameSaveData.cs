using System;
using UnityEngine;

/// <summary>
/// Serializable snapshot for the offline prototype save slot.
/// Schema version 4 adds resumable boss encounter snapshots.
/// </summary>
[Serializable]
public sealed class GameSaveData
{
    public int schemaVersion = 4;
    public string levelId = "level_01_echoing_ravine";
    public string checkpointId = "ravine_start";
    public Vector3 checkpointPosition;
    public Quaternion checkpointRotation = Quaternion.identity;
    public float playerHealth = 100f;
    public float playerEnergy = 100f;
    public string savedAtUtc;
    public InventorySaveData inventory = new InventorySaveData();
    public WorldProgressData worldProgress = new WorldProgressData();
    public BossEncounterSaveData bossEncounters = new BossEncounterSaveData();
}
