using System;
using UnityEngine;

/// <summary>
/// Basic local health component for the player prototype.
/// </summary>
public sealed class AriaHealth : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDefeated => CurrentHealth <= 0f;

    public event Action<float, float> HealthChanged;
    public event Action Defeated;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ReceiveDamage(float amount)
    {
        if (amount <= 0f || IsDefeated)
            return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDefeated)
            Defeated?.Invoke();
    }

    public void RestoreHealth(float amount)
    {
        if (amount <= 0f || IsDefeated)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void RestoreFullHealth()
    {
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
