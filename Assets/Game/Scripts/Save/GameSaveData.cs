using System;
using UnityEngine;

/// <summary>
/// Serializable snapshot for the offline prototype save slot.
/// Schema version 5 adds mission and one-time story-event progress.
/// </summary>
[Serializable]
public sealed class GameSaveData
{
    public int schemaVersion = 5;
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
    public StoryProgressData storyProgress = new StoryProgressData();
}
