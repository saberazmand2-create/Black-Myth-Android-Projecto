using System;
using UnityEngine;

/// <summary>Health component for prototype enemies.</summary>
public sealed class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Min(1f)] private float maxHealth = 180f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDefeated => CurrentHealth <= 0f;

    public event Action<float, float> HealthChanged;
    public event Action HitReceived;
    public event Action Defeated;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ResetForRespawn()
    {
        gameObject.SetActive(true);
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ReceiveDamage(float amount)
    {
        if (amount <= 0f || IsDefeated) return;

        float previousHealth = CurrentHealth;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDefeated)
        {
            Defeated?.Invoke();
            gameObject.SetActive(false);
        }
        else if (CurrentHealth < previousHealth)
        {
            HitReceived?.Invoke();
        }
    }
}
