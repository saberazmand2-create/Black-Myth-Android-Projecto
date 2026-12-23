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

    public StageState CurrentState { get; private set; } = StageState.Exploring;
    public event Action<StageState> StateChanged;
    public event Action LevelCompleted;

    private void Awake()
    {
        if (resonanceGate == null)
            resonanceGate = FindFirstObjectByType<ResonanceGate>();
        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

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
            saveService.WorldStateLoaded += HandleWorldStateLoaded;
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
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
    }

    /// <summary>Called by the encounter trigger after the mechanism is activated.</summary>
    public bool NotifyGuardianEncounterStarted()
    {
        return TryTransition(StageState.MechanismActivated, StageState.GuardianEncounter);
    }

    /// <summary>Called by the exit trigger after the Guardian has been defeated.</summary>
    public bool NotifyExitReached()
    {
        if (!TryTransition(StageState.GuardianDefeated, StageState.LevelCompleted))
            return false;

        if (saveService != null && !string.IsNullOrWhiteSpace(levelCompletedFlagId) &&
            !saveService.SetWorldFlag(levelCompletedFlagId, true))
        {
            Debug.LogWarning("[LevelFlow] Level completion could not be saved.", this);
        }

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
        else
        {
            restoredState = StageState.Exploring;
        }

        if (CurrentState == restoredState)
            return;

        CurrentState = restoredState;
        StateChanged?.Invoke(CurrentState);
    }

    private void HandleMechanismOpened()
    {
        TryTransition(StageState.Exploring, StageState.MechanismActivated);
    }

    private void HandleGuardianDefeated()
    {
        if (saveService != null && !string.IsNullOrWhiteSpace(guardianDefeatedFlagId) &&
            !saveService.SetWorldFlag(guardianDefeatedFlagId, true))
        {
            Debug.LogWarning("[LevelFlow] Guardian defeat could not be saved.", this);
        }

        TryTransition(StageState.GuardianEncounter, StageState.GuardianDefeated);
    }

    private void HandleGuardianRevived()
    {
        // Only non-persistent encounter resets should revive the objective.
        if (saveService != null && !string.IsNullOrWhiteSpace(guardianDefeatedFlagId) &&
            saveService.GetWorldFlag(guardianDefeatedFlagId))
            return;

        TryTransition(StageState.GuardianDefeated, StageState.GuardianEncounter);
    }

    private bool TryTransition(StageState expected, StageState next)
    {
        if (CurrentState != expected)
            return false;

        CurrentState = next;
        StateChanged?.Invoke(CurrentState);
        return true;
    }
}
