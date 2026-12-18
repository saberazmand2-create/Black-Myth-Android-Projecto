using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Connects Aria's health and energy events to standard Unity UI Sliders.
/// Assign sliders in the Inspector; no TextMeshPro dependency is required.
/// </summary>
public sealed class AriaResourceHUD : MonoBehaviour
{
    [Header("Sources")]
    [SerializeField] private AriaHealth health;
    [SerializeField] private AriaEnergy energy;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider energySlider;

    private void OnEnable()
    {
        if (health != null)
            health.HealthChanged += UpdateHealth;

        if (energy != null)
            energy.EnergyChanged += UpdateEnergy;

        RefreshAll();
    }

    private void OnDisable()
    {
        if (health != null)
            health.HealthChanged -= UpdateHealth;

        if (energy != null)
            energy.EnergyChanged -= UpdateEnergy;
    }

    private void RefreshAll()
    {
        if (health != null)
            UpdateHealth(health.CurrentHealth, health.MaxHealth);

        if (energy != null)
            UpdateEnergy(energy.CurrentEnergy, energy.MaxEnergy);
    }

    private void UpdateHealth(float current, float maximum)
    {
        if (healthSlider == null)
            return;

        healthSlider.minValue = 0f;
        healthSlider.maxValue = maximum;
        healthSlider.value = current;
    }

    private void UpdateEnergy(float current, float maximum)
    {
        if (energySlider == null)
            return;

        energySlider.minValue = 0f;
        energySlider.maxValue = maximum;
        energySlider.value = current;
    }
}
