using System;
using UnityEngine;

/// <summary>
/// Simple gate prototype activated by Aria's resonance pulse.
/// Add a collider and assign a moving/visual gate transform.
/// </summary>
public sealed class ResonanceGate : MonoBehaviour, ResonanceInteractable
{
    [SerializeField] private Transform gateVisual;
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 3f, 0f);
    [SerializeField, Min(0.1f)] private float openSpeed = 2f;

    [Header("Persistence")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string persistentFlagId = "level_01_echoing_ravine.mechanism_open";

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen;

    public bool IsOpen => isOpen;
    public event Action Opened;

    private void Awake()
    {
        if (gateVisual == null) gateVisual = transform;
        closedPosition = gateVisual.localPosition;
        openPosition = closedPosition + openLocalOffset;
    }

    private void OnEnable()
    {
        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

        if (saveService != null)
        {
            saveService.WorldStateLoaded += HandleWorldStateLoaded;
            // Also apply the current snapshot when this object is enabled after
            // the save service has already completed its initial load.
            HandleWorldStateLoaded();
        }
    }

    private void OnDisable()
    {
        if (saveService != null)
            saveService.WorldStateLoaded -= HandleWorldStateLoaded;
    }

    private void HandleWorldStateLoaded()
    {
        if (saveService == null || string.IsNullOrWhiteSpace(persistentFlagId))
            return;

        isOpen = saveService.GetWorldFlag(persistentFlagId);
    }

    private void Update()
    {
        Vector3 target = isOpen ? openPosition : closedPosition;
        gateVisual.localPosition = Vector3.MoveTowards(
            gateVisual.localPosition, target, openSpeed * Time.deltaTime);
    }

    public void ActivateResonance()
    {
        if (isOpen)
            return;

        // A configured persistent gate must commit its world flag before
        // changing runtime state or notifying the level-flow controller.
        if (!string.IsNullOrWhiteSpace(persistentFlagId))
        {
            if (saveService == null)
            {
                Debug.LogWarning("ResonanceGate: Gate was not opened because its save service is unavailable.", this);
                return;
            }

            if (!saveService.SetWorldFlag(persistentFlagId, true))
            {
                Debug.LogWarning("ResonanceGate: Gate was not opened because its world state could not be saved.", this);
                return;
            }
        }

        isOpen = true;
        Opened?.Invoke();
    }
}
