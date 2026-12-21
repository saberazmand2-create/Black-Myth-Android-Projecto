using UnityEngine;

/// <summary>
/// Trigger zone that reports either the Guardian encounter or level exit.
/// Place on a GameObject with a trigger collider.
/// </summary>
[RequireComponent(typeof(Collider))]
public sealed class LevelFlowZone : MonoBehaviour
{
    public enum ZoneType
    {
        GuardianEncounter,
        LevelExit
    }

    [SerializeField] private LevelFlowController levelFlow;
    [SerializeField] private ZoneType zoneType;
    [SerializeField] private string playerTag = "Player";

    private bool activated;

    private void Reset()
    {
        Collider zoneCollider = GetComponent<Collider>();
        zoneCollider.isTrigger = true;
    }

    private void Awake()
    {
        if (levelFlow == null)
            levelFlow = FindFirstObjectByType<LevelFlowController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        TryActivate(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Keep checking while the player remains inside. This handles entering
        // the zone before its prerequisite objective has been completed.
        TryActivate(other);
    }

    private void TryActivate(Collider other)
    {
        if (activated || levelFlow == null || !other.CompareTag(playerTag))
            return;

        bool accepted = zoneType == ZoneType.GuardianEncounter
            ? levelFlow.NotifyGuardianEncounterStarted()
            : levelFlow.NotifyExitReached();

        if (accepted)
            activated = true;
    }
}
