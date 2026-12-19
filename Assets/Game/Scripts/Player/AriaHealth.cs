using System;
using UnityEngine;

/// <summary>
/// Basic local health component for the player prototype.
/// </summary>
public sealed class AriaHealth : MonoBehaviour
{
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField] private ReflectiveGuardController reflectiveGuard;
    [SerializeField] private AriaPlayerMotor playerMotor;
    [SerializeField] private bool dodgeGrantsInvulnerability = true;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDefeated => CurrentHealth <= 0f;

    public event Action<float, float> HealthChanged;
    public event Action HitReceived;
    public event Action ParrySucceeded;
    public event Action Defeated;

    private void Awake()
    {
        if (reflectiveGuard == null)
            reflectiveGuard = GetComponent<ReflectiveGuardController>();
        if (playerMotor == null)
            playerMotor = GetComponent<AriaPlayerMotor>();
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void ReceiveDamage(float amount)
    {
        ReceiveDamage(amount, null);
    }

    /// <summary>Receives damage with the attacking transform so a timed parry can react to its source.</summary>
    public void ReceiveDamage(float amount, Transform attacker)
    {
        if (amount <= 0f || IsDefeated)
            return;

        if (dodgeGrantsInvulnerability && playerMotor != null && playerMotor.IsDodging)
            return;

        if (attacker != null && reflectiveGuard != null)
        {
            IParryReactive parryReactive = attacker.GetComponentInParent<IParryReactive>();
            if (parryReactive != null && reflectiveGuard.TryConsumeParryWindow())
            {
                parryReactive.OnParried(transform);
                ParrySucceeded?.Invoke();
                return;
            }
        }

        float multiplier = reflectiveGuard != null ? reflectiveGuard.DamageMultiplier : 1f;
        float previousHealth = CurrentHealth;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount * multiplier);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDefeated)
            Defeated?.Invoke();
        else if (CurrentHealth < previousHealth)
            HitReceived?.Invoke();
    }

    public void RestoreHealth(float amount)
    {
        if (amount <= 0f || IsDefeated)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    /// <summary>Restores a validated value from the local save system.</summary>
    public void SetHealthFromSave(float value)
    {
        CurrentHealth = Mathf.Clamp(value, 0f, maxHealth);
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        if (IsDefeated)
            Defeated?.Invoke();
    }

    public void RestoreFullHealth()
    {
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
