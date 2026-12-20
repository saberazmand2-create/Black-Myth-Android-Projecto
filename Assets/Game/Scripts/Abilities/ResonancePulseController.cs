using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Short-range resonance pulse. Activates nearby resonance objects once per cast.
/// </summary>
public sealed class ResonancePulseController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private AriaEnergy energy;

    [Header("Pulse settings")]
    [SerializeField, Min(0.1f)] private float radius = 4.0f;
    [SerializeField, Min(0f)] private float energyCost = 25f;
    [SerializeField, Min(0.1f)] private float cooldown = 3.0f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    private float cooldownTimer;
    private readonly Collider[] pulseBuffer = new Collider[24];
    private readonly HashSet<ResonanceInteractable> activatedThisPulse = new HashSet<ResonanceInteractable>();
    private bool warnedPulseBufferFull;

    public bool IsReady => cooldownTimer <= 0f;

    private void Awake()
    {
        if (playerInput == null) playerInput = GetComponent<AriaPlayerInput>();
        if (energy == null) energy = GetComponent<AriaEnergy>();
    }

    private void Update()
    {
        cooldownTimer = Mathf.Max(0f, cooldownTimer - Time.deltaTime);

        if (playerInput != null && playerInput.ConsumeAbilityPressed())
            TryPulse();
    }

    public bool TryPulse()
    {
        if (!IsReady || energy == null || !energy.TrySpend(energyCost))
            return false;

        cooldownTimer = cooldown;

        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position, radius, pulseBuffer, interactableLayers,
            QueryTriggerInteraction.Collide);

        if (hitCount >= pulseBuffer.Length && !warnedPulseBufferFull)
        {
            warnedPulseBufferFull = true;
            Debug.LogWarning(
                "Resonance pulse buffer is full. Increase its capacity if nearby interactables are being missed.",
                this);
        }

        activatedThisPulse.Clear();
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = pulseBuffer[i];
            if (hit == null)
                continue;

            ResonanceInteractable interactable = hit.GetComponentInParent<ResonanceInteractable>();
            if (interactable != null && activatedThisPulse.Add(interactable))
                interactable.ActivateResonance();
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
