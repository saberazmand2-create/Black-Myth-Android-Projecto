using System;
using UnityEngine;

/// <summary>
/// Coordinates the ordered objectives of the first Echoing Ravine level.
/// Mechanism, Guardian defeat, and completion flags are restored from local save.
/// </summary>
public sealed class LevelFlowController : MonoBehaviour
{
    public enum StageState
    {
        Exploring,
        MechanismActivated,
        GuardianEncounter,
        GuardianDefeated,
        LevelCompleted
    }

    [Header("Level references")]
    [SerializeField] private ResonanceGate resonanceGate;
    [SerializeField] private EnemyHealth guardianHealth;
    [SerializeField] private LocalSaveService saveService;

    [Header("Persistent objective IDs")]
    [SerializeField] private string mechanismOpenFlagId = "level_01_echoing_ravine.mechanism_open";
    [SerializeField] private string guardianDefeatedFlagId = "level_01_echoing_ravine.guardian_defeated";
    [SerializeField] private string levelCompletedFlagId = "level_01_echoing_ravine.level_completed";

    private const string MainMissionId = "level_01_echoing_ravine.main";
    private const string MechanismEventId = "level_01_echoing_ravine.event.mechanism_opened";
    private const string GuardianEventId = "level_01_echoing_ravine.event.guardian_defeated";
    private const string CompletionEventId = "level_01_echoing_ravine.event.level_completed";

    [Header("Persistence retry")]
    [SerializeField, Min(0.1f)] private float guardianDefeatSaveRetryInterval = 1f;

    private bool guardianDefeatCommitPending;
    private bool guardianDefeatSaveWarningShown;
    private float nextGuardianDefeatSaveRetryTime;

    public StageState CurrentState { get; private set; } = StageState.Exploring;
    public event Action<StageState> StateChanged;
    public event Action<StageState> StateRestored;
    public event Action LevelCompleted;

    private void Awake()
    {
        if (resonanceGate == null)
            resonanceGate = FindAnyObjectByType<ResonanceGate>();
        if (saveService == null)
            saveService = FindAnyObjectByType<LocalSaveService>();

        if (guardianHealth == null)
            Debug.LogError("[LevelFlow] Assign the exact Guardian EnemyHealth in the Inspector. Automatic selection is disabled to avoid binding to another enemy.", this);
    }

    private void OnEnable()
    {
        if (resonanceGate != null)
            resonanceGate.Opened += HandleMechanismOpened;

        if (guardianHealth != null)
        {
            guardianHealth.Defeated += HandleGuardianDefeated;
            guardianHealth.Revived += HandleGuardianRevived;
        }

        if (saveService != null)
            saveService.StoryStateLoaded += HandleWorldStateLoaded;
    }

    private void OnDisable()
    {
        if (resonanceGate != null)
            resonanceGate.Opened -= HandleMechanismOpened;

        if (guardianHealth != null)
        {
            guardianHealth.Defeated -= HandleGuardianDefeated;
            guardianHealth.Revived -= HandleGuardianRevived;
        }

        if (saveService != null)
            saveService.StoryStateLoaded -= HandleWorldStateLoaded;
    }

    private void Update()
    {
        if (!guardianDefeatCommitPending ||
            Time.unscaledTime < nextGuardianDefeatSaveRetryTime)
            return;

        nextGuardianDefeatSaveRetryTime =
            Time.unscaledTime + Mathf.Max(0.1f, guardianDefeatSaveRetryInterval);
        TryCommitGuardianDefeat();
    }

    /// <summary>Called by the encounter trigger after the mechanism is activated.</summary>
    public bool NotifyGuardianEncounterStarted()
    {
        return TryTransition(StageState.MechanismActivated, StageState.GuardianEncounter);
    }

    /// <summary>Called by the exit trigger after the Guardian has been defeated.</summary>
    public bool NotifyExitReached()
    {
        if (CurrentState != StageState.GuardianDefeated)
            return false;

        // A configured completion flag is a persistence requirement, not a
        // best-effort side effect. Do not announce completion if it cannot commit.
        if (!string.IsNullOrWhiteSpace(levelCompletedFlagId))
        {
            if (saveService == null)
            {
                Debug.LogWarning("[LevelFlow] Level completion was blocked because the save service is unavailable.", this);
                return false;
            }

            if (!saveService.SetWorldFlag(levelCompletedFlagId, true))
            {
                Debug.LogWarning("[LevelFlow] Level completion was blocked because its persistent flag could not be saved.", this);
                return false;
            }
        }

        if (!TryTransition(StageState.GuardianDefeated, StageState.LevelCompleted))
            return false;

        MarkStoryEvent(CompletionEventId);
        LevelCompleted?.Invoke();
        return true;
    }

    private void HandleWorldStateLoaded()
    {
        if (saveService == null)
            return;

        StageState restoredState;
        if (!string.IsNullOrWhiteSpace(levelCompletedFlagId) &&
            saveService.GetWorldFlag(levelCompletedFlagId))
        {
            restoredState = StageState.LevelCompleted;
        }
        else if (!string.IsNullOrWhiteSpace(guardianDefeatedFlagId) &&
                 saveService.GetWorldFlag(guardianDefeatedFlagId))
        {
            restoredState = StageState.GuardianDefeated;
        }
        else if (!string.IsNullOrWhiteSpace(mechanismOpenFlagId) &&
                 saveService.GetWorldFlag(mechanismOpenFlagId))
        {
            restoredState = StageState.MechanismActivated;
        }
        else if (saveService.TryGetMissionProgress(MainMissionId, out MissionProgressEntry mission))
        {
            if (mission.status == (int)MissionProgressStatus.Completed)
            {
                restoredState = StageState.LevelCompleted;
            }
            else
            {
                switch (mission.objectiveId)
                {
                    case "reach_guardian_arena":
                        restoredState = StageState.MechanismActivated;
                        break;
                    case "defeat_ironstone_guardian":
                        restoredState = StageState.GuardianEncounter;
                        break;
                    case "reach_ravine_exit":
                        restoredState = StageState.GuardianDefeated;
                        break;
                    default:
                        restoredState = StageState.Exploring;
                        break;
                }
            }
        }
        else
        {
            restoredState = StageState.Exploring;
        }

        // Notify restoration before the general state event so transient UI can
        // synchronize without presenting a false "new objective" notification.
        CurrentState = restoredState;
        StateRestored?.Invoke(CurrentState);
        StateChanged?.Invoke(CurrentState);

        // Older schema saves may have world flags but no mission record yet.
        // Mirror the already-restored objective state without replaying story events.
        if (saveService.HasValidSave)
            PersistMissionProgress(restoredState);
    }

    private void HandleMechanismOpened()
    {
        if (TryTransition(StageState.Exploring, StageState.MechanismActivated))
            MarkStoryEvent(MechanismEventId);
    }

    private void HandleGuardianDefeated()
    {
        guardianDefeatCommitPending = true;
        nextGuardianDefeatSaveRetryTime =
            Time.unscaledTime + Mathf.Max(0.1f, guardianDefeatSaveRetryInterval);
        TryCommitGuardianDefeat();
    }

    private bool TryCommitGuardianDefeat()
    {
        if (!guardianDefeatCommitPending)
            return false;

        if (CurrentState != StageState.GuardianEncounter ||
            guardianHealth == null || !guardianHealth.IsDefeated)
        {
            guardianDefeatCommitPending = false;
            return false;
        }

        if (!string.IsNullOrWhiteSpace(guardianDefeatedFlagId))
        {
            if (saveService == null)
                saveService = FindAnyObjectByType<LocalSaveService>();

            if (saveService == null ||
                !saveService.SetWorldFlag(guardianDefeatedFlagId, true))
            {
                if (!guardianDefeatSaveWarningShown)
                {
                    guardianDefeatSaveWarningShown = true;
                    Debug.LogWarning("[LevelFlow] Guardian defeat is pending: its persistent flag could not be saved. A retry will be attempted.", this);
                }
                return false;
            }
        }

        guardianDefeatCommitPending = false;
        guardianDefeatSaveWarningShown = false;
        if (!TryTransition(StageState.GuardianEncounter, StageState.GuardianDefeated))
            return false;

        MarkStoryEvent(GuardianEventId);
        return true;
    }

    private void HandleGuardianRevived()
    {
        // Cancel a pending defeat commit if this was a non-persistent encounter reset.
        if (saveService != null && !string.IsNullOrWhiteSpace(guardianDefeatedFlagId) &&
            saveService.GetWorldFlag(guardianDefeatedFlagId))
            return;

        guardianDefeatCommitPending = false;
        guardianDefeatSaveWarningShown = false;
        TryTransition(StageState.GuardianDefeated, StageState.GuardianEncounter);
    }

    private bool TryTransition(StageState expected, StageState next)
    {
        if (CurrentState != expected)
            return false;

        CurrentState = next;
        StateChanged?.Invoke(CurrentState);
        PersistMissionProgress(next);
        return true;
    }

    private void PersistMissionProgress(StageState state)
    {
        if (saveService == null)
            return;

        MissionProgressStatus status = state == StageState.LevelCompleted
            ? MissionProgressStatus.Completed
            : MissionProgressStatus.Active;

        string objectiveId;
        switch (state)
        {
            case StageState.Exploring:
                objectiveId = "activate_resonance_gate";
                break;
            case StageState.MechanismActivated:
                objectiveId = "reach_guardian_arena";
                break;
            case StageState.GuardianEncounter:
                objectiveId = "defeat_ironstone_guardian";
                break;
            case StageState.GuardianDefeated:
                objectiveId = "reach_ravine_exit";
                break;
            default:
                objectiveId = string.Empty;
                break;
        }

        if (!saveService.SetMissionProgress(MainMissionId, status, objectiveId))
            Debug.LogWarning("[LevelFlow] Mission progress could not be saved.", this);
    }

    private void MarkStoryEvent(string eventId)
    {
        if (saveService != null && !saveService.MarkStoryEventHandled(eventId))
            Debug.LogWarning("[LevelFlow] Story event marker could not be saved: " + eventId, this);
    }
}
