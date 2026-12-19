using System;
using UnityEngine;

/// <summary>Health and balance/stagger component for prototype enemies.</summary>
public sealed class EnemyHealth : MonoBehaviour, IDamageable, IStaggerable
{
    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 180f;

    [Header("Stagger")]
    [SerializeField, Min(1f)] private float staggerThreshold = 100f;
    [SerializeField, Min(0f)] private float staggerDecayPerSecond = 18f;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDefeated => CurrentHealth <= 0f;
    public float StaggerMeter { get; private set; }
    public float StaggerThreshold => staggerThreshold;

    public event Action<float, float> HealthChanged;
    public event Action HitReceived;
    public event Action StaggerChanged;
    public event Action StaggerTriggered;
    public event Action Defeated;

    private void Awake()
    {
        CurrentHealth = maxHealth;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();
    }

    private void Update()
    {
        if (IsDefeated || StaggerMeter <= 0f || staggerDecayPerSecond <= 0f)
            return;

        float previous = StaggerMeter;
        StaggerMeter = Mathf.Max(0f, StaggerMeter - staggerDecayPerSecond * Time.deltaTime);
        if (!Mathf.Approximately(previous, StaggerMeter))
            StaggerChanged?.Invoke();
    }

    public void ApplyStagger(float amount)
    {
        if (amount <= 0f || IsDefeated)
            return;

        StaggerMeter = Mathf.Min(staggerThreshold, StaggerMeter + amount);
        StaggerChanged?.Invoke();

        if (StaggerMeter >= staggerThreshold)
        {
            StaggerMeter = 0f;
            StaggerChanged?.Invoke();
            StaggerTriggered?.Invoke();
        }
    }

    public void ResetForRespawn()
    {
        gameObject.SetActive(true);
        CurrentHealth = maxHealth;
        StaggerMeter = 0f;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();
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
