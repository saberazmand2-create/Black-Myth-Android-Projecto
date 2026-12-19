using System;
using UnityEngine;

/// <summary>
/// Serializable snapshot for the first offline prototype save slot.
/// </summary>
[Serializable]
public sealed class GameSaveData
{
    public int schemaVersion = 1;
    public string levelId = "level_01_echoing_ravine";
    public string checkpointId = "ravine_start";
    public Vector3 checkpointPosition;
    public Quaternion checkpointRotation = Quaternion.identity;
    public float playerHealth = 100f;
    public float playerEnergy = 100f;
    public string savedAtUtc;
}
