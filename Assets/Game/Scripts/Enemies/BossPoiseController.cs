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

    private void Awake()
    {
        CurrentPoise = maxPoise;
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
                PoiseChanged?.Invoke(CurrentPoise, maxPoise);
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
        PoiseChanged?.Invoke(CurrentPoise, maxPoise);
    }

    public void ApplyPoiseDamage(float amount)
    {
        if (amount <= 0f || IsBroken)
            return;

        CurrentPoise = Mathf.Max(0f, CurrentPoise - amount);
        PoiseChanged?.Invoke(CurrentPoise, maxPoise);

        if (CurrentPoise <= 0f)
        {
            IsBroken = true;
            breakTimer = breakDuration;
            PoiseBroken?.Invoke();
        }
    }

    public void ResetPoise()
    {
        IsBroken = false;
        breakTimer = 0f;
        recoveryLockoutTimer = 0f;
        CurrentPoise = maxPoise;
        PoiseChanged?.Invoke(CurrentPoise, maxPoise);
    }
}
