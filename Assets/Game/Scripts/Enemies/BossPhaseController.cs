using System;
using UnityEngine;

/// <summary>
/// Three-phase boss difficulty controller driven by EnemyHealth.
/// It exposes tuning multipliers; the boss AI decides how to apply them.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(EnemyHealth))]
public sealed class BossPhaseController : MonoBehaviour
{
    [Header("Health thresholds")]
    [SerializeField, Range(0.1f, 0.95f)] private float phaseTwoHealthThreshold = 0.70f;
    [SerializeField, Range(0.05f, 0.9f)] private float phaseThreeHealthThreshold = 0.35f;

    [Header("Phase 2 multipliers")]
    [SerializeField, Min(0.1f)] private float phaseTwoMoveSpeed = 1.2f;
    [SerializeField, Min(0.1f)] private float phaseTwoAttackDamage = 1.15f;
    [SerializeField, Min(0.1f)] private float phaseTwoAttackCooldown = 0.85f;
    [SerializeField, Min(0.1f)] private float phaseTwoAttackWindup = 0.9f;

    [Header("Phase 3 multipliers")]
    [SerializeField, Min(0.1f)] private float phaseThreeMoveSpeed = 1.4f;
    [SerializeField, Min(0.1f)] private float phaseThreeAttackDamage = 1.3f;
    [SerializeField, Min(0.1f)] private float phaseThreeAttackCooldown = 0.7f;
    [SerializeField, Min(0.1f)] private float phaseThreeAttackWindup = 0.8f;

    private EnemyHealth enemyHealth;

    /// <summary>Starts at 1; changes to 2 or 3 as health thresholds are crossed.</summary>
    public int CurrentPhase { get; private set; } = 1;

    public float MoveSpeedMultiplier => CurrentPhase == 3 ? phaseThreeMoveSpeed :
        CurrentPhase == 2 ? phaseTwoMoveSpeed : 1f;

    public float AttackDamageMultiplier => CurrentPhase == 3 ? phaseThreeAttackDamage :
        CurrentPhase == 2 ? phaseTwoAttackDamage : 1f;

    public float AttackCooldownMultiplier => CurrentPhase == 3 ? phaseThreeAttackCooldown :
        CurrentPhase == 2 ? phaseTwoAttackCooldown : 1f;

    public float AttackWindupMultiplier => CurrentPhase == 3 ? phaseThreeAttackWindup :
        CurrentPhase == 2 ? phaseTwoAttackWindup : 1f;

    public event Action<int, int> PhaseChanged;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyHealth != null)
            enemyHealth.HealthChanged += HandleHealthChanged;
    }

    private void Start()
    {
        EvaluatePhase();
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.HealthChanged -= HandleHealthChanged;
    }

    private void OnValidate()
    {
        phaseThreeHealthThreshold = Mathf.Min(
            phaseThreeHealthThreshold,
            Mathf.Max(0.05f, phaseTwoHealthThreshold - 0.05f));
    }

    private void HandleHealthChanged(float currentHealth, float maximumHealth)
    {
        EvaluatePhase(currentHealth, maximumHealth);
    }

    /// <summary>Restores the saved phase after health has been restored.</summary>
    public void RestorePhase(int savedPhase)
    {
        int nextPhase = Mathf.Clamp(savedPhase, 1, 3);
        if (nextPhase == CurrentPhase)
            return;

        int previousPhase = CurrentPhase;
        CurrentPhase = nextPhase;
        PhaseChanged?.Invoke(previousPhase, CurrentPhase);
    }

    private void EvaluatePhase()
    {
        if (enemyHealth == null)
            return;

        EvaluatePhase(enemyHealth.CurrentHealth, enemyHealth.MaxHealth);
    }

    private void EvaluatePhase(float currentHealth, float maximumHealth)
    {
        if (maximumHealth <= 0f)
            return;

        float healthPercent = currentHealth / maximumHealth;
        int nextPhase = healthPercent <= phaseThreeHealthThreshold ? 3 :
            healthPercent <= phaseTwoHealthThreshold ? 2 : 1;

        if (nextPhase == CurrentPhase)
            return;

        int previousPhase = CurrentPhase;
        CurrentPhase = nextPhase;
        PhaseChanged?.Invoke(previousPhase, CurrentPhase);
    }
}
