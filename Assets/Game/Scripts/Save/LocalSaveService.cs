using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Offline, single-slot save service with backup recovery and inventory persistence.
/// Version 1 saves are migrated in memory to version 2 without losing player data.
/// </summary>
public sealed class LocalSaveService : MonoBehaviour
{
    private const int CurrentSchemaVersion = 2;
    private const int LegacySchemaVersion = 1;

    [Header("Player references")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private AriaHealth playerHealth;
    [SerializeField] private AriaEnergy playerEnergy;

    [Header("Inventory")]
    [SerializeField] private ItemCatalog itemCatalog;

    [Header("Save settings")]
    [SerializeField] private string initialLevelId = "level_01_echoing_ravine";

    private string SavePath => Path.Combine(Application.persistentDataPath, "aria_save.json");
    private string BackupPath => SavePath + ".bak";
    private InventoryService inventoryService;
    private bool lastReadUsedBackup;

    public bool HasValidSave { get; private set; }
    public string CurrentCheckpointId { get; private set; } = "ravine_start";
    public InventoryService Inventory => inventoryService;

    private void Awake()
    {
        if (playerRoot == null)
            Debug.LogWarning("LocalSaveService: Player Root is not assigned.", this);
        if (playerHealth == null && playerRoot != null)
            playerHealth = playerRoot.GetComponent<AriaHealth>();
        if (playerEnergy == null && playerRoot != null)
            playerEnergy = playerRoot.GetComponent<AriaEnergy>();

        BindInventory(new InventorySaveData());
    }

    private void Start()
    {
        LoadAndApply();
    }

    private void OnDestroy()
    {
        if (inventoryService != null)
            inventoryService.InventoryChanged -= HandleInventoryChanged;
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
            savedAtUtc = DateTime.UtcNow.ToString("o"),
            inventory = GetInventorySnapshot()
        };

        if (!WriteSave(data))
            return false;

        CurrentCheckpointId = checkpointId;
        HasValidSave = true;
        return true;
    }

    /// <summary>
    /// Saves only the current inventory while preserving the saved checkpoint and resources.
    /// If no save exists yet, creates a baseline snapshot from the current player state.
    /// </summary>
    public bool SaveInventory()
    {
        if (inventoryService == null || playerRoot == null ||
            playerHealth == null || playerEnergy == null)
            return false;

        GameSaveData data = ReadSaveWithBackup();
        if (data == null)
        {
            data = new GameSaveData
            {
                levelId = initialLevelId,
                checkpointId = CurrentCheckpointId,
                checkpointPosition = playerRoot.position,
                checkpointRotation = playerRoot.rotation,
                playerHealth = playerHealth.CurrentHealth,
                playerEnergy = playerEnergy.CurrentEnergy
            };
        }

        data.schemaVersion = CurrentSchemaVersion;
        data.inventory = GetInventorySnapshot();
        data.savedAtUtc = DateTime.UtcNow.ToString("o");

        if (!WriteSave(data))
            return false;

        HasValidSave = true;
        return true;
    }

    public bool LoadAndApply()
    {
        GameSaveData data = ReadSaveWithBackup();
        if (data == null)
        {
            HasValidSave = false;
            BindInventory(new InventorySaveData());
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
        BindInventory(data.inventory);
        HasValidSave = true;
        return true;
    }

    /// <summary>
    /// Restores the saved checkpoint and replenishes player resources for a respawn.
    /// Inventory remains bound to the loaded save data.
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
            BindInventory(new InventorySaveData());
        }
        catch (Exception exception)
        {
            Debug.LogError("LocalSaveService: Could not delete save: " + exception.Message, this);
        }
    }

    private void BindInventory(InventorySaveData data)
    {
        if (inventoryService != null)
            inventoryService.InventoryChanged -= HandleInventoryChanged;

        inventoryService = new InventoryService(itemCatalog, data ?? new InventorySaveData());
        inventoryService.InventoryChanged += HandleInventoryChanged;
    }

    private InventorySaveData GetInventorySnapshot()
    {
        return inventoryService != null
            ? inventoryService.GetDataSnapshot()
            : new InventorySaveData();
    }

    private void HandleInventoryChanged()
    {
        if (!SaveInventory())
            Debug.LogWarning("LocalSaveService: Inventory changed in memory but could not be saved.", this);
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

            // Validate the staged file before touching the current save or backup.
            // This catches serialization or write problems while the last known-good
            // files are still untouched.
            if (TryRead(temporaryPath) == null)
            {
                Debug.LogError("LocalSaveService: Temporary save validation failed; existing save files were preserved.", this);
                TryDeleteTemporaryFile(temporaryPath);
                return false;
            }

            if (File.Exists(SavePath))
            {
                // Preserve an existing valid backup if the main file is corrupt.
                // SaveCheckpoint can call WriteSave without reading the old save first,
                // so lastReadUsedBackup alone is not sufficient to protect the backup.
                if (!lastReadUsedBackup)
                {
                    bool mainSaveIsValid = TryRead(SavePath) != null;
                    bool backupSaveIsValid = File.Exists(BackupPath) &&
                        TryRead(BackupPath) != null;

                    if (mainSaveIsValid)
                        File.Copy(SavePath, BackupPath, true);
                    else if (!backupSaveIsValid)
                        Debug.LogWarning("LocalSaveService: Existing main save is invalid and no valid backup was found; preserving files until the new save is ready.", this);
                }

                File.Delete(SavePath);
            }

            File.Move(temporaryPath, SavePath);
            lastReadUsedBackup = false;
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
        lastReadUsedBackup = false;
        GameSaveData data = TryRead(SavePath);
        if (data != null)
            return data;

        data = TryRead(BackupPath);
        if (data != null)
        {
            lastReadUsedBackup = true;
            Debug.LogWarning("LocalSaveService: Main save was invalid; loaded backup.", this);
        }

        return data;
    }

    private GameSaveData TryRead(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
            if (data == null ||
                (data.schemaVersion != LegacySchemaVersion && data.schemaVersion != CurrentSchemaVersion) ||
                string.IsNullOrWhiteSpace(data.checkpointId) ||
                !IsFinite(data.playerHealth) || !IsFinite(data.playerEnergy) ||
                !IsFinite(data.checkpointPosition.x) ||
                !IsFinite(data.checkpointPosition.y) ||
                !IsFinite(data.checkpointPosition.z) ||
                !IsValidRotation(data.checkpointRotation))
                return null;

            // Version 1 did not contain inventory. Migration starts with an empty inventory
            // and retains all checkpoint/resource fields from the old save.
            if (data.schemaVersion == LegacySchemaVersion)
            {
                data.inventory = new InventorySaveData();
                data.schemaVersion = CurrentSchemaVersion;
            }
            else if (data.inventory == null)
            {
                data.inventory = new InventorySaveData();
            }

            string inventoryError;
            if (!data.inventory.TryValidateStructure(out inventoryError))
            {
                Debug.LogWarning("LocalSaveService: Inventory data is invalid: " + inventoryError, this);
                return null;
            }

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
