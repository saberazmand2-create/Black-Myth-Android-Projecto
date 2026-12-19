using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Event-driven HUD for a boss: normalized health/poise bars, phase label,
/// and a timed special-attack warning. Attach this to a persistent Canvas
/// object and assign references in the Inspector.
/// </summary>
[DisallowMultipleComponent]
public sealed class BossHUDController : MonoBehaviour
{
    [Header("Boss references")]
    [SerializeField] private EnemyHealth bossHealth;
    [SerializeField] private BossPoiseController bossPoise;
    [SerializeField] private BossPhaseController bossPhases;
    [SerializeField] private IronstoneGuardianAI bossAI;

    [Header("HUD elements")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider poiseSlider;
    [SerializeField] private Text phaseText;
    [SerializeField] private GameObject specialAttackAlertRoot;
    [SerializeField] private Text specialAttackAlertText;

    private float warningTimeRemaining;
    private bool warningActive;

    private void OnEnable()
    {
        SubscribeToBossEvents();
        RefreshAll();
        HideSpecialAttackAlert();
    }

    private void OnDisable()
    {
        UnsubscribeFromBossEvents();
        HideSpecialAttackAlert();
    }

    private void Update()
    {
        if (!warningActive)
            return;

        warningTimeRemaining = Mathf.Max(0f, warningTimeRemaining - Time.deltaTime);

        if (specialAttackAlertText != null)
        {
            int seconds = Mathf.CeilToInt(warningTimeRemaining);
            specialAttackAlertText.text = GetAttackLabel(activeAttackType) +
                " ـ آماده‌باش: " + seconds;
        }

        if (warningTimeRemaining <= 0f)
            HideSpecialAttackAlert();
    }

    private BossSpecialAttackType activeAttackType;

    private void SubscribeToBossEvents()
    {
        if (bossHealth != null)
            bossHealth.HealthChanged += HandleHealthChanged;

        if (bossPoise != null)
            bossPoise.PoiseChanged += HandlePoiseChanged;

        if (bossPhases != null)
            bossPhases.PhaseChanged += HandlePhaseChanged;

        if (bossAI != null)
        {
            bossAI.AttackTelegraphed += HandleNormalAttackTelegraphed;
            bossAI.AttackResolved += HandleNormalAttackFinished;
            bossAI.AttackCancelled += HandleNormalAttackFinished;
            bossAI.SpecialAttackTelegraphed += HandleSpecialAttackTelegraphed;
            bossAI.SpecialAttackResolved += HandleSpecialAttackFinished;
            bossAI.SpecialAttackCancelled += HandleSpecialAttackFinished;
        }
    }

    private void UnsubscribeFromBossEvents()
    {
        if (bossHealth != null)
            bossHealth.HealthChanged -= HandleHealthChanged;

        if (bossPoise != null)
            bossPoise.PoiseChanged -= HandlePoiseChanged;

        if (bossPhases != null)
            bossPhases.PhaseChanged -= HandlePhaseChanged;

        if (bossAI != null)
        {
            bossAI.AttackTelegraphed -= HandleNormalAttackTelegraphed;
            bossAI.AttackResolved -= HandleNormalAttackFinished;
            bossAI.AttackCancelled -= HandleNormalAttackFinished;
            bossAI.SpecialAttackTelegraphed -= HandleSpecialAttackTelegraphed;
            bossAI.SpecialAttackResolved -= HandleSpecialAttackFinished;
            bossAI.SpecialAttackCancelled -= HandleSpecialAttackFinished;
        }
    }

    private void RefreshAll()
    {
        if (bossHealth != null)
            SetNormalizedSlider(healthSlider, bossHealth.CurrentHealth, bossHealth.MaxHealth);

        if (bossPoise != null)
            SetNormalizedSlider(poiseSlider, bossPoise.CurrentPoise, bossPoise.MaxPoise);

        if (bossPhases != null)
            SetPhaseLabel(bossPhases.CurrentPhase);
    }

    private void HandleHealthChanged(float current, float maximum)
    {
        SetNormalizedSlider(healthSlider, current, maximum);
    }

    private void HandlePoiseChanged(float current, float maximum)
    {
        SetNormalizedSlider(poiseSlider, current, maximum);
    }

    private void HandlePhaseChanged(int previousPhase, int newPhase)
    {
        SetPhaseLabel(newPhase);
    }

    private void HandleNormalAttackTelegraphed(float radius, float warningSeconds)
    {
        activeAttackType = BossSpecialAttackType.HeavyStrike;
        warningTimeRemaining = Mathf.Max(0f, warningSeconds);
        warningActive = true;

        if (specialAttackAlertRoot != null && !specialAttackAlertRoot.activeSelf)
            specialAttackAlertRoot.SetActive(true);

        if (specialAttackAlertText != null)
            specialAttackAlertText.text = "ضربه معمولی ـ آماده‌باش: " + Mathf.CeilToInt(warningTimeRemaining);
    }

    private void HandleNormalAttackFinished()
    {
        if (warningActive && specialAttackAlertText != null &&
            specialAttackAlertText.text.StartsWith("ضربه معمولی"))
            HideSpecialAttackAlert();
    }

    private void HandleSpecialAttackTelegraphed(
        BossSpecialAttackType attackType, float radius, float warningSeconds)
    {
        activeAttackType = attackType;
        warningTimeRemaining = Mathf.Max(0f, warningSeconds);
        warningActive = true;

        if (specialAttackAlertRoot != null && !specialAttackAlertRoot.activeSelf)
            specialAttackAlertRoot.SetActive(true);

        UpdateSpecialAttackLabel();
    }

    private void HandleSpecialAttackFinished(BossSpecialAttackType attackType)
    {
        if (warningActive && attackType == activeAttackType)
            HideSpecialAttackAlert();
    }

    private void UpdateSpecialAttackLabel()
    {
        if (specialAttackAlertText == null)
            return;

        string label = specialAttackAlertText.text.StartsWith("ضربه معمولی")
            ? "ضربه معمولی"
            : GetAttackLabel(activeAttackType);
        specialAttackAlertText.text = label +
            " ـ آماده‌باش: " + Mathf.CeilToInt(warningTimeRemaining);
    }

    private static string GetAttackLabel(BossSpecialAttackType attackType)
    {
        return attackType == BossSpecialAttackType.GroundSlam
            ? "ضربه زمینی"
            : "ضربه سنگین";
    }

    private void SetPhaseLabel(int phase)
    {
        if (phaseText != null)
            phaseText.text = "فاز " + Mathf.Clamp(phase, 1, 3);
    }

    private static void SetNormalizedSlider(Slider slider, float current, float maximum)
    {
        if (slider == null)
            return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
    }

    private void HideSpecialAttackAlert()
    {
        warningActive = false;
        warningTimeRemaining = 0f;

        if (specialAttackAlertRoot != null && specialAttackAlertRoot.activeSelf)
            specialAttackAlertRoot.SetActive(false);
    }
}
