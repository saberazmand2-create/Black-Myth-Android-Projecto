using System;
using System.IO;
using System.Globalization;
using UnityEngine;

/// <summary>
/// Offline, single-slot save service with validated migrations and persistent gameplay progress.
/// Legacy schemas are migrated in memory without discarding existing player data.
/// </summary>
public sealed class LocalSaveService : MonoBehaviour
{
    private const int CurrentSchemaVersion = 5;
    private const int LegacySchemaVersion = 1;
    private const int InventorySchemaVersion = 2;
    private const int WorldProgressSchemaVersion = 3;
    private const int BossEncounterSchemaVersion = 4;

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
    private WorldProgressData worldProgress = new WorldProgressData();
    private BossEncounterSaveData bossEncounters = new BossEncounterSaveData();
    private StoryProgressData storyProgress = new StoryProgressData();
    private bool lastReadUsedRecoverySource;

    public bool HasValidSave { get; private set; }
    public string CurrentCheckpointId { get; private set; } = "ravine_start";
    public InventoryService Inventory => inventoryService;
    public event Action WorldStateLoaded;
    public event Action StoryStateLoaded;
    public event Action StoryProgressChanged;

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
            inventory = GetInventorySnapshot(),
            worldProgress = GetWorldProgressSnapshot(),
            bossEncounters = GetBossEncounterSnapshot(),
            storyProgress = GetStoryProgressSnapshot()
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
        data.worldProgress = GetWorldProgressSnapshot();
        data.bossEncounters = GetBossEncounterSnapshot();
        data.storyProgress = GetStoryProgressSnapshot();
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
            worldProgress = new WorldProgressData();
            bossEncounters = new BossEncounterSaveData();
            storyProgress = new StoryProgressData();
            WorldStateLoaded?.Invoke();
            StoryStateLoaded?.Invoke();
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
        worldProgress = data.worldProgress != null ? data.worldProgress.CreateSnapshot() : new WorldProgressData();
        bossEncounters = data.bossEncounters != null ? data.bossEncounters.CreateSnapshot() : new BossEncounterSaveData();
        storyProgress = data.storyProgress != null ? data.storyProgress.CreateSnapshot() : new StoryProgressData();
        HasValidSave = true;
        WorldStateLoaded?.Invoke();
        StoryStateLoaded?.Invoke();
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
        // The backup file may be older than the in-memory inventory. Rebind the
        // service to the exact snapshot selected for this respawn restore.
        BindInventory(data.inventory);
        worldProgress = data.worldProgress != null ? data.worldProgress.CreateSnapshot() : new WorldProgressData();
        bossEncounters = data.bossEncounters != null ? data.bossEncounters.CreateSnapshot() : new BossEncounterSaveData();
        storyProgress = data.storyProgress != null ? data.storyProgress.CreateSnapshot() : new StoryProgressData();
        HasValidSave = true;
        WorldStateLoaded?.Invoke();
        StoryStateLoaded?.Invoke();
        return true;
    }

    public void DeleteLocalSave()
    {
        try
        {
            if (File.Exists(SavePath)) File.Delete(SavePath);
            if (File.Exists(BackupPath)) File.Delete(BackupPath);
            string temporaryPath = SavePath + ".tmp";
            if (File.Exists(temporaryPath)) File.Delete(temporaryPath);

            lastReadUsedRecoverySource = false;
            HasValidSave = false;
            CurrentCheckpointId = "ravine_start";
            BindInventory(new InventorySaveData());
            worldProgress = new WorldProgressData();
            bossEncounters = new BossEncounterSaveData();
            storyProgress = new StoryProgressData();
            WorldStateLoaded?.Invoke();
            StoryStateLoaded?.Invoke();
        }
        catch (Exception exception)
        {
            Debug.LogError("LocalSaveService: Could not delete save: " + exception.Message, this);
        }
    }

    /// <summary>Returns the saved state of a stable world object or objective flag.</summary>
    public bool GetWorldFlag(string flagId)
    {
        if (!InventoryIdRules.IsValid(flagId) || worldProgress == null || worldProgress.flags == null)
            return false;

        for (int i = 0; i < worldProgress.flags.Count; i++)
        {
            WorldProgressEntry entry = worldProgress.flags[i];
            if (entry != null && string.Equals(entry.id, flagId, StringComparison.Ordinal))
                return entry.isActive;
        }

        return false;
    }

    /// <summary>Persists one world flag without replacing checkpoint, resources or inventory.</summary>
    public bool SetWorldFlag(string flagId, bool isActive)
    {
        WorldProgressData updated;
        if (!TryBuildWorldProgressUpdate(flagId, isActive, out updated))
            return false;

        for (int i = 0; i < updated.flags.Count; i++)
        {
            if (string.Equals(updated.flags[i].id, flagId, StringComparison.Ordinal) &&
                updated.flags[i].isActive == isActive &&
                GetWorldFlag(flagId) == isActive)
                return true;
        }

        return SaveWorldProgress(updated);
    }

    /// <summary>
    /// Atomically saves a world flag together with the energy value after a pickup.
    /// This prevents a collected energy crystal from being remembered while its energy
    /// reward is lost when the player reloads an older checkpoint snapshot.
    /// </summary>
    public bool SetWorldFlagAndEnergy(string flagId, bool isActive, float energyValue)
    {
        if (!IsFinite(energyValue) || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Cannot save world flag with an invalid energy value.", this);
            return false;
        }

        WorldProgressData updated;
        if (!TryBuildWorldProgressUpdate(flagId, isActive, out updated))
            return false;

        float clampedEnergy = Mathf.Clamp(energyValue, 0f, playerEnergy.MaxEnergy);
        return SaveWorldProgress(updated, clampedEnergy);
    }

    private bool TryBuildWorldProgressUpdate(string flagId, bool isActive, out WorldProgressData updated)
    {
        updated = null;
        if (!InventoryIdRules.IsValid(flagId))
        {
            Debug.LogWarning("LocalSaveService: Invalid world flag ID: " + flagId, this);
            return false;
        }

        if (worldProgress == null)
            worldProgress = new WorldProgressData();
        if (worldProgress.flags == null)
            worldProgress.flags = new System.Collections.Generic.List<WorldProgressEntry>();

        updated = worldProgress.CreateSnapshot();
        for (int i = 0; i < updated.flags.Count; i++)
        {
            if (string.Equals(updated.flags[i].id, flagId, StringComparison.Ordinal))
            {
                updated.flags[i].isActive = isActive;
                return true;
            }
        }

        updated.flags.Add(new WorldProgressEntry(flagId, isActive));
        return true;
    }

    private bool SaveWorldProgress(WorldProgressData updated, float? energyOverride = null)
    {
        if (playerRoot == null || playerHealth == null || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Cannot save world progress without player references.", this);
            return false;
        }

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
        data.worldProgress = updated.CreateSnapshot();
        data.bossEncounters = GetBossEncounterSnapshot();
        data.storyProgress = GetStoryProgressSnapshot();
        if (energyOverride.HasValue)
            data.playerEnergy = energyOverride.Value;
        data.savedAtUtc = DateTime.UtcNow.ToString("o");

        if (!WriteSave(data))
            return false;

        worldProgress = updated.CreateSnapshot();
        HasValidSave = true;
        return true;
    }

    /// <summary>Returns a defensive copy of one saved boss encounter.</summary>
    public bool TryGetBossEncounter(string encounterId, out BossEncounterEntry entry)
    {
        entry = null;
        if (!InventoryIdRules.IsValid(encounterId) || bossEncounters == null ||
            bossEncounters.encounters == null)
            return false;

        for (int i = 0; i < bossEncounters.encounters.Count; i++)
        {
            BossEncounterEntry candidate = bossEncounters.encounters[i];
            if (candidate != null && string.Equals(candidate.id, encounterId, StringComparison.Ordinal))
            {
                entry = new BossEncounterEntry(candidate.id, candidate.health, candidate.poise,
                    candidate.phase, candidate.poiseBroken);
                return true;
            }
        }
        return false;
    }

    /// <summary>Saves one boss snapshot without replacing checkpoint, resources, inventory or world flags.</summary>
    public bool SaveBossEncounter(string encounterId, float health, float poise, int phase, bool poiseBroken)
    {
        if (!InventoryIdRules.IsValid(encounterId) || !IsFinite(health) || !IsFinite(poise) ||
            health < 0f || poise < 0f || phase < 1 || phase > 3 ||
            playerRoot == null || playerHealth == null || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Boss encounter snapshot is invalid or required player references are missing.", this);
            return false;
        }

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
                playerEnergy = playerEnergy.CurrentEnergy,
                inventory = GetInventorySnapshot(),
                worldProgress = GetWorldProgressSnapshot()
            };
        }

        BossEncounterSaveData updated = data.bossEncounters != null
            ? data.bossEncounters.CreateSnapshot()
            : new BossEncounterSaveData();
        if (updated.encounters == null)
            updated.encounters = new System.Collections.Generic.List<BossEncounterEntry>();

        bool replaced = false;
        for (int i = 0; i < updated.encounters.Count; i++)
        {
            if (string.Equals(updated.encounters[i].id, encounterId, StringComparison.Ordinal))
            {
                updated.encounters[i] = new BossEncounterEntry(encounterId, health, poise, phase, poiseBroken);
                replaced = true;
                break;
            }
        }
        if (!replaced)
            updated.encounters.Add(new BossEncounterEntry(encounterId, health, poise, phase, poiseBroken));

        data.schemaVersion = CurrentSchemaVersion;
        data.inventory = GetInventorySnapshot();
        data.worldProgress = GetWorldProgressSnapshot();
        data.bossEncounters = updated.CreateSnapshot();
        data.storyProgress = GetStoryProgressSnapshot();
        data.savedAtUtc = DateTime.UtcNow.ToString("o");

        if (!WriteSave(data))
            return false;

        bossEncounters = updated.CreateSnapshot();
        HasValidSave = true;
        return true;
    }

    private BossEncounterSaveData GetBossEncounterSnapshot()
    {
        return bossEncounters != null ? bossEncounters.CreateSnapshot() : new BossEncounterSaveData();
    }

    /// <summary>Returns a defensive array of all saved mission records.</summary>
    public MissionProgressEntry[] GetMissionProgressSnapshot()
    {
        if (storyProgress == null || storyProgress.missions == null)
            return new MissionProgressEntry[0];

        System.Collections.Generic.List<MissionProgressEntry> copy =
            new System.Collections.Generic.List<MissionProgressEntry>();
        for (int i = 0; i < storyProgress.missions.Count; i++)
        {
            MissionProgressEntry entry = storyProgress.missions[i];
            if (entry != null)
                copy.Add(new MissionProgressEntry(entry.missionId, entry.status, entry.objectiveId));
        }
        return copy.ToArray();
    }

    /// <summary>Returns a defensive array of handled one-time story event IDs.</summary>
    public string[] GetHandledStoryEventSnapshot()
    {
        if (storyProgress == null || storyProgress.handledStoryEventIds == null)
            return new string[0];

        return storyProgress.handledStoryEventIds.ToArray();
    }

    /// <summary>Reads a defensive copy of one mission's saved progress.</summary>
    public bool TryGetMissionProgress(string missionId, out MissionProgressEntry entry)
    {
        entry = null;
        if (!InventoryIdRules.IsValid(missionId) || storyProgress == null || storyProgress.missions == null)
            return false;

        for (int i = 0; i < storyProgress.missions.Count; i++)
        {
            MissionProgressEntry candidate = storyProgress.missions[i];
            if (candidate != null && string.Equals(candidate.missionId, missionId, StringComparison.Ordinal))
            {
                entry = new MissionProgressEntry(candidate.missionId, candidate.status, candidate.objectiveId);
                return true;
            }
        }
        return false;
    }

    /// <summary>Persists a mission lifecycle state and its current objective.</summary>
    public bool SetMissionProgress(string missionId, MissionProgressStatus status, string objectiveId)
    {
        int statusValue = (int)status;
        if (!InventoryIdRules.IsValid(missionId) || statusValue < 0 || statusValue > 3 ||
            (!string.IsNullOrEmpty(objectiveId) && !InventoryIdRules.IsValid(objectiveId)))
        {
            Debug.LogWarning("LocalSaveService: Mission progress contains an invalid ID or status.", this);
            return false;
        }

        StoryProgressData updated = GetStoryProgressSnapshot();
        if (updated.missions == null)
            updated.missions = new System.Collections.Generic.List<MissionProgressEntry>();

        for (int i = 0; i < updated.missions.Count; i++)
        {
            MissionProgressEntry entry = updated.missions[i];
            if (entry != null && string.Equals(entry.missionId, missionId, StringComparison.Ordinal))
            {
                if (entry.status == statusValue &&
                    string.Equals(entry.objectiveId ?? string.Empty, objectiveId ?? string.Empty, StringComparison.Ordinal))
                    return true;

                updated.missions[i] = new MissionProgressEntry(missionId, statusValue, objectiveId);
                return SaveStoryProgress(updated);
            }
        }

        updated.missions.Add(new MissionProgressEntry(missionId, statusValue, objectiveId));
        return SaveStoryProgress(updated);
    }

    /// <summary>Checks whether a one-time story event has already been handled.</summary>
    public bool HasHandledStoryEvent(string eventId)
    {
        if (!InventoryIdRules.IsValid(eventId) || storyProgress == null ||
            storyProgress.handledStoryEventIds == null)
            return false;

        return storyProgress.handledStoryEventIds.Contains(eventId);
    }

    /// <summary>Marks a one-time story event after its gameplay action succeeds.</summary>
    public bool MarkStoryEventHandled(string eventId)
    {
        if (!InventoryIdRules.IsValid(eventId))
        {
            Debug.LogWarning("LocalSaveService: Invalid story event ID: " + eventId, this);
            return false;
        }

        if (HasHandledStoryEvent(eventId))
            return true;

        StoryProgressData updated = GetStoryProgressSnapshot();
        if (updated.handledStoryEventIds == null)
            updated.handledStoryEventIds = new System.Collections.Generic.List<string>();
        updated.handledStoryEventIds.Add(eventId);
        return SaveStoryProgress(updated);
    }

    private bool SaveStoryProgress(StoryProgressData updated)
    {
        if (playerRoot == null || playerHealth == null || playerEnergy == null)
        {
            Debug.LogWarning("LocalSaveService: Cannot save story progress without player references.", this);
            return false;
        }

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
        data.worldProgress = GetWorldProgressSnapshot();
        data.bossEncounters = GetBossEncounterSnapshot();
        data.storyProgress = updated.CreateSnapshot();
        data.savedAtUtc = DateTime.UtcNow.ToString("o");

        if (!WriteSave(data))
            return false;

        storyProgress = updated.CreateSnapshot();
        HasValidSave = true;
        StoryProgressChanged?.Invoke();
        return true;
    }


    private WorldProgressData GetWorldProgressSnapshot()
    {
        return worldProgress != null ? worldProgress.CreateSnapshot() : new WorldProgressData();
    }

    private StoryProgressData GetStoryProgressSnapshot()
    {
        return storyProgress != null ? storyProgress.CreateSnapshot() : new StoryProgressData();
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
                // so lastReadUsedRecoverySource alone is not sufficient to protect the backup.
                if (!lastReadUsedRecoverySource)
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
            lastReadUsedRecoverySource = false;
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
        lastReadUsedRecoverySource = false;

        // A valid main file is the committed save and always has first priority.
        GameSaveData mainData = TryRead(SavePath);
        if (mainData != null)
            return mainData;

        // If main is missing/corrupt, consider both recovery candidates. A validated
        // temporary file may represent a completed write interrupted before promotion.
        GameSaveData temporaryData = TryRead(SavePath + ".tmp");
        GameSaveData backupData = TryRead(BackupPath);

        if (temporaryData == null && backupData == null)
            return null;

        bool useTemporary = temporaryData != null && backupData == null;
        if (temporaryData != null && backupData != null)
        {
            DateTime temporaryTime;
            DateTime backupTime;
            bool temporaryHasTime = TryGetSaveTimestamp(temporaryData, out temporaryTime);
            bool backupHasTime = TryGetSaveTimestamp(backupData, out backupTime);

            // Prefer the newer timestamp when both candidates have usable timestamps.
            // If timestamps are equal or either is missing/invalid, prefer the backup:
            // it is the previously committed recovery point.
            if (temporaryHasTime && backupHasTime)
                useTemporary = temporaryTime > backupTime;
            else if (temporaryHasTime != backupHasTime)
                useTemporary = temporaryHasTime;
        }

        lastReadUsedRecoverySource = true;
        if (useTemporary)
        {
            Debug.LogWarning("LocalSaveService: Main save was unavailable; recovered the validated temporary save.", this);
            TryPromoteTemporarySave();
            return temporaryData;
        }

        Debug.LogWarning("LocalSaveService: Main save was unavailable; loaded the backup save.", this);
        return backupData;
    }

    private static bool TryGetSaveTimestamp(GameSaveData data, out DateTime timestamp)
    {
        timestamp = DateTime.MinValue;
        return data != null && !string.IsNullOrWhiteSpace(data.savedAtUtc) &&
            DateTime.TryParse(data.savedAtUtc, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out timestamp);
    }

    private void TryPromoteTemporarySave()
    {
        string temporaryPath = SavePath + ".tmp";
        try
        {
            // Copy rather than delete-then-move: if promotion is interrupted, the
            // validated temporary candidate and the backup remain available.
            File.Copy(temporaryPath, SavePath, true);
            TryDeleteTemporaryFile(temporaryPath);
        }
        catch (Exception exception)
        {
            // The caller can still use the already parsed in-memory candidate.
            // Keep the temporary file for another recovery attempt on next launch.
            Debug.LogWarning("LocalSaveService: Recovered temporary save could not be promoted; the temporary file was retained. " +
                exception.Message, this);
        }
    }

    private GameSaveData TryRead(string path)
    {
        if (!File.Exists(path))
            return null;

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
            if (data == null ||
                (data.schemaVersion != LegacySchemaVersion && data.schemaVersion != InventorySchemaVersion && data.schemaVersion != WorldProgressSchemaVersion && data.schemaVersion != BossEncounterSchemaVersion && data.schemaVersion != CurrentSchemaVersion) ||
                string.IsNullOrWhiteSpace(data.checkpointId) ||
                !IsFinite(data.playerHealth) || !IsFinite(data.playerEnergy) ||
                !IsFinite(data.checkpointPosition.x) ||
                !IsFinite(data.checkpointPosition.y) ||
                !IsFinite(data.checkpointPosition.z) ||
                !IsValidRotation(data.checkpointRotation))
                return null;

            // Preserve the on-disk version before normalizing it so each migration is applied correctly.
            int loadedSchemaVersion = data.schemaVersion;

            // Version 1 did not contain inventory; retain all player/checkpoint fields.
            if (loadedSchemaVersion == LegacySchemaVersion || data.inventory == null)
                data.inventory = new InventorySaveData();

            // Schemas 1 and 2 predate persistent world flags. Schema 3 already has them.
            if (loadedSchemaVersion < WorldProgressSchemaVersion || data.worldProgress == null)
                data.worldProgress = new WorldProgressData();

            // Schemas 1-3 predate resumable boss encounter snapshots.
            if (loadedSchemaVersion < BossEncounterSchemaVersion || data.bossEncounters == null)
                data.bossEncounters = new BossEncounterSaveData();

            // Schemas 1-4 predate mission and one-time story-event progress.
            if (loadedSchemaVersion < CurrentSchemaVersion || data.storyProgress == null)
                data.storyProgress = new StoryProgressData();

            // Normalize accepted legacy saves in memory; disk is updated on the next save.
            data.schemaVersion = CurrentSchemaVersion;

            string inventoryError;
            if (!data.inventory.TryValidateStructure(out inventoryError))
            {
                Debug.LogWarning("LocalSaveService: Inventory data is invalid: " + inventoryError, this);
                return null;
            }

            string worldProgressError;
            if (!data.worldProgress.TryValidate(out worldProgressError))
            {
                Debug.LogWarning("LocalSaveService: World progress data is invalid: " + worldProgressError, this);
                return null;
            }

            string bossEncounterError;
            if (!data.bossEncounters.TryValidate(out bossEncounterError))
            {
                Debug.LogWarning("LocalSaveService: Boss encounter data is invalid: " + bossEncounterError, this);
                return null;
            }

            string storyProgressError;
            if (!data.storyProgress.TryValidate(out storyProgressError))
            {
                Debug.LogWarning("LocalSaveService: Story progress data is invalid: " + storyProgressError, this);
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
