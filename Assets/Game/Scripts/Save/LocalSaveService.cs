using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Small, offline, single-slot save service with a backup recovery file.
/// Add one instance to the gameplay scene and assign the player references.
/// </summary>
public sealed class LocalSaveService : MonoBehaviour
{
    private const int CurrentSchemaVersion = 1;

    [Header("Player references")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private AriaHealth playerHealth;
    [SerializeField] private AriaEnergy playerEnergy;

    [Header("Save settings")]
    [SerializeField] private string initialLevelId = "level_01_echoing_ravine";

    private string SavePath => Path.Combine(Application.persistentDataPath, "aria_save.json");
    private string BackupPath => SavePath + ".bak";

    public bool HasValidSave { get; private set; }
    public string CurrentCheckpointId { get; private set; } = "ravine_start";

    private void Awake()
    {
        if (playerRoot == null)
            Debug.LogWarning("LocalSaveService: Player Root is not assigned.", this);
        if (playerHealth == null && playerRoot != null)
            playerHealth = playerRoot.GetComponent<AriaHealth>();
        if (playerEnergy == null && playerRoot != null)
            playerEnergy = playerRoot.GetComponent<AriaEnergy>();
    }

    private void Start()
    {
        LoadAndApply();
    }

    public bool SaveCheckpoint(string checkpointId, Transform spawnPoint)
    {
        if (string.IsNullOrWhiteSpace(checkpointId) || spawnPoint == null ||
            playerRoot == null || playerHealth == null || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Checkpoint save is missing required references.", this);
            return false;
        }

        GameSaveData data = new GameSaveData
        {
            schemaVersion = CurrentSchemaVersion,
            levelId = initialLevelId,
            checkpointId = checkpointId,
            checkpointPosition = spawnPoint.position,
            checkpointRotation = spawnPoint.rotation,
            playerHealth = playerHealth.CurrentHealth,
            playerEnergy = playerEnergy.CurrentEnergy,
            savedAtUtc = DateTime.UtcNow.ToString("o")
        };

        if (!WriteSave(data))
            return false;

        CurrentCheckpointId = checkpointId;
        HasValidSave = true;
        return true;
    }

    public bool LoadAndApply()
    {
        GameSaveData data = ReadSaveWithBackup();
        if (data == null)
        {
            HasValidSave = false;
            return false;
        }

        if (playerRoot == null || playerHealth == null || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Cannot apply save until player references are assigned.", this);
            return false;
        }

        playerRoot.SetPositionAndRotation(data.checkpointPosition, data.checkpointRotation);
        playerHealth.SetHealthFromSave(data.playerHealth);
        playerEnergy.SetEnergyFromSave(data.playerEnergy);
        CurrentCheckpointId = data.checkpointId;
        HasValidSave = true;
        return true;
    }

    /// <summary>
    /// Restores the saved checkpoint and replenishes player resources for a respawn.
    /// </summary>
    public bool RestoreCheckpointForRespawn(float healthFraction, float energyFraction)
    {
        GameSaveData data = ReadSaveWithBackup();
        if (data == null || playerRoot == null || playerHealth == null || playerEnergy == null)
            return false;

        CharacterController characterController = playerRoot.GetComponent<CharacterController>();
        if (characterController != null)
            characterController.enabled = false;

        playerRoot.SetPositionAndRotation(data.checkpointPosition, data.checkpointRotation);

        if (characterController != null)
            characterController.enabled = true;

        playerHealth.SetHealthFromSave(playerHealth.MaxHealth * Mathf.Clamp01(healthFraction));
        playerEnergy.SetEnergyFromSave(playerEnergy.MaxEnergy * Mathf.Clamp01(energyFraction));
        CurrentCheckpointId = data.checkpointId;
        HasValidSave = true;
        return true;
    }

    public void DeleteLocalSave()
    {
        try
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
            if (File.Exists(BackupPath)) File.Delete(BackupPath);
            HasValidSave = false;
            CurrentCheckpointId = "ravine_start";
        }
        catch (Exception exception)
        {
            Debug.LogError("LocalSaveService: Could not delete save: " + exception.Message, this);
        }
    }

    private bool WriteSave(GameSaveData data)
    {
        string temporaryPath = SavePath + ".tmp";
        try
        {
            string directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(temporaryPath, json);

            if (File.Exists(SavePath))
            {
                File.Copy(SavePath, BackupPath, true);
                File.Delete(SavePath);
            }

            File.Move(temporaryPath, SavePath);
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError("LocalSaveService: Save failed: " + exception.Message, this);
            TryDeleteTemporaryFile(temporaryPath);
            return false;
        }
    }

    private GameSaveData ReadSaveWithBackup()
    {
        GameSaveData data = TryRead(SavePath);
        if (data != null)
            return data;

        data = TryRead(BackupPath);
        if (data != null)
            Debug.LogWarning("LocalSaveService: Main save was invalid; loaded backup.", this);

        return data;
    }

    private GameSaveData TryRead(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
            if (data == null || data.schemaVersion != CurrentSchemaVersion ||
                string.IsNullOrWhiteSpace(data.checkpointId) ||
                !IsFinite(data.playerHealth) || !IsFinite(data.playerEnergy) ||
                !IsFinite(data.checkpointPosition.x) ||
                !IsFinite(data.checkpointPosition.y) ||
                !IsFinite(data.checkpointPosition.z) ||
                !IsValidRotation(data.checkpointRotation))
                return null;

            data.checkpointRotation = data.checkpointRotation.normalized;
            data.playerHealth = Mathf.Clamp(data.playerHealth, 0f, playerHealth != null ? playerHealth.MaxHealth : 100f);
            data.playerEnergy = Mathf.Clamp(data.playerEnergy, 0f, playerEnergy != null ? playerEnergy.MaxEnergy : 100f);
            return data;
        }
        catch (Exception exception)
        {
            Debug.LogWarning("LocalSaveService: Could not read save file: " + exception.Message, this);
            return null;
        }
    }

    private static bool IsValidRotation(Quaternion rotation)
    {
        if (!IsFinite(rotation.x) || !IsFinite(rotation.y) ||
            !IsFinite(rotation.z) || !IsFinite(rotation.w))
            return false;

        float magnitudeSquared = rotation.x * rotation.x +
            rotation.y * rotation.y + rotation.z * rotation.z +
            rotation.w * rotation.w;
        return IsFinite(magnitudeSquared) && magnitudeSquared > 0.000001f;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private static void TryDeleteTemporaryFile(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch { }
    }
}
