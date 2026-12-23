using System;
using System.Collections;
using UnityEngine;

/// <summary>Health plus normal-enemy stagger or optional boss poise forwarding.</summary>
public sealed class EnemyHealth : MonoBehaviour, IDamageable, IStaggerable
{
    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 180f;

    [Header("Normal Enemy Stagger")]
    [SerializeField, Min(1f)] private float staggerThreshold = 100f;
    [SerializeField, Min(0f)] private float staggerDecayPerSecond = 18f;

    [Header("Defeat lifecycle")]
    [SerializeField, Min(0.1f)] private float defeatDeactivationDelay = 2.5f;

    private BossPoiseController bossPoise;
    private Coroutine deactivationRoutine;

    public float MaxHealth => maxHealth;
    public float CurrentHealth { get; private set; }
    public bool IsDefeated => CurrentHealth <= 0f;
    public float StaggerMeter { get; private set; }
    public float StaggerThreshold => bossPoise != null ? bossPoise.MaxPoise : staggerThreshold;

    public event Action<float, float> HealthChanged;
    public event Action HitReceived;
    public event Action<float> HitReceivedWithDamage;
    public event Action StaggerChanged;
    public event Action StaggerTriggered;
    public event Action Defeated;
    public event Action Revived;

    private void Awake()
    {
        bossPoise = GetComponent<BossPoiseController>();
        CurrentHealth = maxHealth;

        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();
    }

    private void OnEnable()
    {
        if (bossPoise == null)
            bossPoise = GetComponent<BossPoiseController>();

        if (bossPoise != null)
        {
            bossPoise.PoiseChanged -= HandleBossPoiseChanged;
            bossPoise.PoiseBroken -= HandleBossPoiseBroken;
            bossPoise.PoiseChanged += HandleBossPoiseChanged;
            bossPoise.PoiseBroken += HandleBossPoiseBroken;
        }
    }

    private void OnDisable()
    {
        if (bossPoise != null)
        {
            bossPoise.PoiseChanged -= HandleBossPoiseChanged;
            bossPoise.PoiseBroken -= HandleBossPoiseBroken;
        }
    }

    private void Update()
    {
        if (bossPoise != null || IsDefeated ||
            StaggerMeter <= 0f || staggerDecayPerSecond <= 0f)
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

        if (bossPoise != null)
        {
            bossPoise.ApplyPoiseDamage(amount);
            return;
        }

        StaggerMeter = Mathf.Min(staggerThreshold, StaggerMeter + amount);
        StaggerChanged?.Invoke();

        if (StaggerMeter >= staggerThreshold)
        {
            StaggerMeter = 0f;
            StaggerChanged?.Invoke();
            StaggerTriggered?.Invoke();
        }
    }

    private void HandleBossPoiseChanged(float current, float maximum)
    {
        StaggerChanged?.Invoke();
    }

    private void HandleBossPoiseBroken()
    {
        StaggerTriggered?.Invoke();
    }

    /// <summary>
    /// Applies a defeat already recorded in the save file. The Defeated event
    /// keeps AI and animation listeners in sync before the object is hidden.
    /// </summary>
    public void ApplyPersistentDefeatFromSave()
    {
        if (deactivationRoutine != null)
        {
            StopCoroutine(deactivationRoutine);
            deactivationRoutine = null;
        }

        bool wasDefeated = IsDefeated;
        CurrentHealth = 0f;
        StaggerMeter = 0f;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();

        if (!wasDefeated)
            Defeated?.Invoke();

        if (gameObject.activeSelf)
            gameObject.SetActive(false);
    }

    /// <summary>Restores health saved during an unfinished boss encounter.</summary>
    public void RestoreHealthFromEncounterSave(float savedHealth)
    {
        if (IsDefeated)
            return;

        CurrentHealth = Mathf.Clamp(savedHealth, 1f, maxHealth);
        StaggerMeter = 0f;
        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();
    }

    public void ResetForRespawn()
    {
        bool wasDefeated = IsDefeated;

        if (deactivationRoutine != null)
        {
            StopCoroutine(deactivationRoutine);
            deactivationRoutine = null;
        }

        gameObject.SetActive(true);
        CurrentHealth = maxHealth;
        StaggerMeter = 0f;
        if (bossPoise != null)
            bossPoise.ResetPoise();

        HealthChanged?.Invoke(CurrentHealth, maxHealth);
        StaggerChanged?.Invoke();

        if (wasDefeated)
            Revived?.Invoke();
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
            deactivationRoutine = StartCoroutine(DeactivateAfterDefeat());
        }
        else if (CurrentHealth < previousHealth)
        {
            HitReceived?.Invoke();
            HitReceivedWithDamage?.Invoke(amount);
        }
    }

    private IEnumerator DeactivateAfterDefeat()
    {
        yield return new WaitForSeconds(defeatDeactivationDelay);
        deactivationRoutine = null;
        gameObject.SetActive(false);
    }
}
