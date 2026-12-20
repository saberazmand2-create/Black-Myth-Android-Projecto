using UnityEngine;

/// <summary>
/// One-time world pickup that restores a configured amount of crystal energy.
/// </summary>
public sealed class CrystalEnergyPickup : MonoBehaviour, IPlayerInteractable
{
    [SerializeField] private AriaEnergy energyTarget;
    [SerializeField, Min(1f)] private float energyAmount = 25f;
    [SerializeField] private string prompt = "Collect energy";

    public string InteractionPrompt => prompt;

    private void Awake()
    {
        if (energyTarget == null)
            energyTarget = FindFirstObjectByType<AriaEnergy>();
    }

    public bool CanInteract(Transform interactor)
    {
        return energyTarget != null &&
               energyTarget.CurrentEnergy < energyTarget.MaxEnergy;
    }

    public void Interact(Transform interactor)
    {
        if (!CanInteract(interactor))
            return;

        energyTarget.Restore(energyAmount);
        Destroy(gameObject);
    }
}
