using UnityEngine;

/// <summary>
/// One-time world pickup that restores crystal energy and can persist its collected state.
/// Each placed pickup must have its own stable world flag ID.
/// </summary>
public sealed class CrystalEnergyPickup : MonoBehaviour, IPlayerInteractable
{
    [Header("Pickup")]
    [SerializeField] private AriaEnergy energyTarget;
    [SerializeField, Min(1f)] private float energyAmount = 25f;
    [SerializeField] private string prompt = "Collect energy";

    [Header("Persistence")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string worldFlagId = "level_01_echoing_ravine.crystal_energy_pickup_01";

    public string InteractionPrompt => prompt;

    private bool PersistenceConfigured => !string.IsNullOrWhiteSpace(worldFlagId);

    private void Awake()
    {
        if (energyTarget == null)
            energyTarget = FindFirstObjectByType<AriaEnergy>();

        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();
    }

    private void OnEnable()
    {
        if (saveService != null)
        {
            saveService.WorldStateLoaded += ApplySavedState;
            ApplySavedState();
        }
    }

    private void OnDisable()
    {
        if (saveService != null)
            saveService.WorldStateLoaded -= ApplySavedState;
    }

    public bool CanInteract(Transform interactor)
    {
        return energyTarget != null &&
               (!PersistenceConfigured || saveService != null) &&
               energyTarget.CurrentEnergy < energyTarget.MaxEnergy;
    }

    public void Interact(Transform interactor)
    {
        if (!CanInteract(interactor))
            return;

        float previousEnergy = energyTarget.CurrentEnergy;
        energyTarget.Restore(energyAmount);

        if (PersistenceConfigured &&
            !saveService.SetWorldFlagAndEnergy(worldFlagId, true, energyTarget.CurrentEnergy))
        {
            // Do not consume the pickup if its persistent transaction failed.
            energyTarget.SetEnergyFromSave(previousEnergy);
            Debug.LogWarning("CrystalEnergyPickup: Collection was cancelled because it could not be saved.", this);
            return;
        }

        gameObject.SetActive(false);
    }

    private void ApplySavedState()
    {
        if (saveService != null && PersistenceConfigured &&
            saveService.GetWorldFlag(worldFlagId))
        {
            gameObject.SetActive(false);
        }
    }
}
