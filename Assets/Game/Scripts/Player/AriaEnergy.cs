using System;
using UnityEngine;

/// <summary>
/// Energy pool for crystal abilities. Regeneration is intentionally modest
/// and can be tuned in the Inspector after device testing.
/// </summary>
public sealed class AriaEnergy : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxEnergy = 100f;
    [SerializeField, Min(0f)] private float regenerationPerSecond = 4f;

    public float MaxEnergy => maxEnergy;
    public float CurrentEnergy { get; private set; }

    public event Action<float, float> EnergyChanged;

    private void Awake()
    {
        CurrentEnergy = maxEnergy;
        EnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }

    private void Update()
    {
        if (regenerationPerSecond <= 0f || CurrentEnergy >= maxEnergy)
            return;

        ChangeEnergy(regenerationPerSecond * Time.deltaTime);
    }

    public bool TrySpend(float amount)
    {
        if (amount <= 0f)
            return true;

        if (CurrentEnergy < amount)
            return false;

        ChangeEnergy(-amount);
        return true;
    }

    /// <summary>Restores a validated value from the local save system.</summary>
    public void SetEnergyFromSave(float value)
    {
        CurrentEnergy = Mathf.Clamp(value, 0f, maxEnergy);
        EnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }

    public void Restore(float amount)
    {
        if (amount > 0f)
            ChangeEnergy(amount);
    }

    private void ChangeEnergy(float delta)
    {
        CurrentEnergy = Mathf.Clamp(CurrentEnergy + delta, 0f, maxEnergy);
        EnergyChanged?.Invoke(CurrentEnergy, maxEnergy);
    }
}
