using System;
using UnityEngine;

/// <summary>
/// Coordinates the ordered objectives of the first Echoing Ravine level.
/// Progress is runtime-only; persistent objective saving is handled separately.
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

    public StageState CurrentState { get; private set; } = StageState.Exploring;
    public event Action<StageState> StateChanged;
    public event Action LevelCompleted;

    private void Awake()
    {
        if (resonanceGate == null)
            resonanceGate = FindFirstObjectByType<ResonanceGate>();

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

        LevelCompleted?.Invoke();
        return true;
    }

    private void HandleMechanismOpened()
    {
        TryTransition(StageState.Exploring, StageState.MechanismActivated);
    }

    private void HandleGuardianDefeated()
    {
        TryTransition(StageState.GuardianEncounter, StageState.GuardianDefeated);
    }

    private void HandleGuardianRevived()
    {
        // If the player died after defeating the Guardian, the encounter
        // becomes active again when the Guardian is reset for respawn.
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
