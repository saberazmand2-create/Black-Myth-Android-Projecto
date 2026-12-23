using System;
using UnityEngine;

/// <summary>
/// Optional boss-only poise system. EnemyHealth forwards stagger power here
/// when this component is present on the same GameObject.
/// </summary>
public sealed class BossPoiseController : MonoBehaviour
{
    [Header("Poise")]
    [SerializeField, Min(1f)] private float maxPoise = 240f;
    [SerializeField, Min(0f)] private float poiseRecoveryPerSecond = 12f;
    [SerializeField, Range(0f, 1f)] private float poiseAfterBreak = 0.35f;

    [Header("Break")]
    [SerializeField, Min(0.1f)] private float breakDuration = 2.0f;
    [SerializeField, Min(0f)] private float breakRecoveryLockout = 1.5f;

    public float CurrentPoise { get; private set; }
    public float MaxPoise => maxPoise;
    public bool IsBroken { get; private set; }
    public float BreakDuration => breakDuration;

    public event Action<float, float> PoiseChanged;
    public event Action PoiseBroken;
    public event Action PoiseRecovered;

    private float breakTimer;
    private float recoveryLockoutTimer;
    private float lastPublishedPoise;

    private void Awake()
    {
        CurrentPoise = maxPoise;
        lastPublishedPoise = CurrentPoise;
        PoiseChanged?.Invoke(CurrentPoise, maxPoise);
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if (IsBroken)
        {
            breakTimer -= dt;
            if (breakTimer <= 0f)
            {
                IsBroken = false;
                CurrentPoise = maxPoise * Mathf.Clamp01(poiseAfterBreak);
                recoveryLockoutTimer = breakRecoveryLockout;
                PublishPoiseChanged();
                PoiseRecovered?.Invoke();
            }
            return;
        }

        if (recoveryLockoutTimer > 0f)
        {
            recoveryLockoutTimer = Mathf.Max(0f, recoveryLockoutTimer - dt);
            return;
        }

        if (poiseRecoveryPerSecond <= 0f || CurrentPoise >= maxPoise)
            return;

        CurrentPoise = Mathf.Min(maxPoise, CurrentPoise + poiseRecoveryPerSecond * dt);
        if (Mathf.Abs(CurrentPoise - lastPublishedPoise) >= 0.5f || CurrentPoise >= maxPoise)
            PublishPoiseChanged();
    }

    public void ApplyPoiseDamage(float amount)
    {
        if (amount <= 0f || IsBroken)
            return;

        CurrentPoise = Mathf.Max(0f, CurrentPoise - amount);
        PublishPoiseChanged();

        if (CurrentPoise <= 0f)
        {
            IsBroken = true;
            breakTimer = breakDuration;
            PoiseBroken?.Invoke();
        }
    }

    /// <summary>Restores a saved poise snapshot without carrying stale timers across sessions.</summary>
    public void RestoreState(float savedPoise, bool wasBroken)
    {
        CurrentPoise = Mathf.Clamp(savedPoise, 0f, maxPoise);
        IsBroken = wasBroken;
        breakTimer = wasBroken ? breakDuration : 0f;
        recoveryLockoutTimer = wasBroken ? breakRecoveryLockout : 0f;
        PublishPoiseChanged();
        if (wasBroken)
            PoiseBroken?.Invoke();
    }

    public void ResetPoise()
    {
        IsBroken = false;
        breakTimer = 0f;
        recoveryLockoutTimer = 0f;
        CurrentPoise = maxPoise;
        PublishPoiseChanged();
    }

    private void PublishPoiseChanged()
    {
        lastPublishedPoise = CurrentPoise;
        PoiseChanged?.Invoke(CurrentPoise, maxPoise);
    }
}
