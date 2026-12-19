using UnityEngine;

/// <summary>
/// Timed defensive field. It reduces incoming damage while active.
/// This is a gameplay prototype; connect visual effects through the events/hooks later.
/// </summary>
public sealed class ReflectiveGuardController : MonoBehaviour
{
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private AriaEnergy energy;
    [SerializeField, Min(0f)] private float energyCost = 30f;
    [SerializeField, Min(0.1f)] private float duration = 1.2f;
    [SerializeField, Range(0f, 1f)] private float damageReduction = 0.65f;
    [SerializeField, Min(0.1f)] private float cooldown = 5f;

    private float activeTimer;
    private float cooldownTimer;

    public bool IsActive => activeTimer > 0f;
    public float DamageMultiplier => IsActive ? 1f - damageReduction : 1f;

    private void Awake()
    {
        if (playerInput == null) playerInput = GetComponent<AriaPlayerInput>();
        if (energy == null) energy = GetComponent<AriaEnergy>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        activeTimer = Mathf.Max(0f, activeTimer - dt);
        cooldownTimer = Mathf.Max(0f, cooldownTimer - dt);

        if (playerInput != null && playerInput.ConsumeGuardPressed())
            TryActivate();
    }

    public bool TryActivate()
    {
        if (cooldownTimer > 0f || energy == null || !energy.TrySpend(energyCost))
            return false;

        activeTimer = duration;
        cooldownTimer = cooldown;
        return true;
    }
}
