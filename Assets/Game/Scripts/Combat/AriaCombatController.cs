using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Three-step fantasy staff combo for the prototype.
/// Uses a short-range overlap query; enemy objects must implement IDamageable.
/// </summary>
public sealed class AriaCombatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private AriaEnergy energy;
    [SerializeField] private AriaTargetLockController targetLock;
    [SerializeField, Min(0f)] private float lockedFacingSharpness = 16f;

    [Header("Combo")]
    [SerializeField] private float[] comboDamage = { 12f, 15f, 22f };
    [SerializeField] private float[] staggerPowerByComboStep = { 18f, 24f, 40f };
    [SerializeField, Min(0.05f)] private float attackDuration = 0.48f;
    [SerializeField, Min(0f)] private float hitMoment = 0.18f;
    [SerializeField, Min(0f)] private float comboInputWindow = 0.34f;
    [SerializeField, Min(0f)] private float comboInputPreBuffer = 0.08f;
    [SerializeField, Min(0f)] private float comboResetDelay = 0.9f;
    [SerializeField, Min(0f)] private float energyCostPerAttack = 0f;

    [Header("Hit Detection")]
    [SerializeField, Min(0.1f)] private float hitRadius = 1.35f;
    [SerializeField] private float hitHeight = 1.0f;
    [SerializeField] private LayerMask enemyLayers = ~0;

    // Reused query buffer avoids allocating a new Collider[] on every strike.
    private readonly Collider[] hitBuffer = new Collider[32];
    private readonly HashSet<IDamageable> hitThisStrike = new HashSet<IDamageable>();
    private bool warnedHitBufferFull;
    private int comboIndex;
    private float attackTimer;
    private float timeSinceLastAttack;
    private bool attacking;
    private bool hitApplied;
    private bool bufferedAttack;
    private bool comboChainFinished;
    private int activeComboStep = 1;

    public int CurrentComboStep => activeComboStep;
    public bool IsAttacking => attacking;

    private void Awake()
    {
        if (playerInput == null)
            playerInput = GetComponent<AriaPlayerInput>();
        if (energy == null)
            energy = GetComponent<AriaEnergy>();
        if (targetLock == null)
            targetLock = GetComponent<AriaTargetLockController>();
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        timeSinceLastAttack += dt;

        if (timeSinceLastAttack > comboResetDelay && !attacking)
            comboIndex = 0;

        if (playerInput != null && playerInput.ConsumeAttackPressed())
        {
            if (attacking)
            {
                float bufferStart = Mathf.Max(
                    0f, attackDuration - comboInputWindow - comboInputPreBuffer);
                if (!comboChainFinished && attackTimer >= bufferStart &&
                    attackTimer <= attackDuration)
                    bufferedAttack = true;
            }
            else
            {
                TryStartAttack();
            }
        }

        if (!attacking)
            return;

        RotateTowardLockedTarget(dt);
        attackTimer += dt;

        if (!hitApplied && attackTimer >= hitMoment)
        {
            ApplyStrike();
            hitApplied = true;
        }

        if (attackTimer >= attackDuration)
        {
            attacking = false;

            if (comboChainFinished)
            {
                comboIndex = 0;
                activeComboStep = 1;
                comboChainFinished = false;
                bufferedAttack = false;
            }
            else if (bufferedAttack && comboIndex < comboDamage.Length - 1 &&
                     timeSinceLastAttack <= comboResetDelay)
            {
                bufferedAttack = false;
                TryStartAttack();
            }
            else
            {
                bufferedAttack = false;
            }
        }
    }

    /// <summary>Cancels the current combo and clears buffered input, for example when the player is defeated.</summary>
    public void CancelCurrentAttack()
    {
        attacking = false;
        attackTimer = 0f;
        hitApplied = false;
        bufferedAttack = false;
        comboChainFinished = false;
        comboIndex = 0;
        activeComboStep = 1;
        hitThisStrike.Clear();
    }

    private void TryStartAttack()
    {
        if (comboDamage == null || comboDamage.Length == 0)
            return;
        if (energy != null && !energy.TrySpend(energyCostPerAttack))
            return;

        if (timeSinceLastAttack > comboResetDelay)
            comboIndex = 0;

        comboIndex = Mathf.Clamp(comboIndex, 0, comboDamage.Length - 1);
        activeComboStep = comboIndex + 1;
        attacking = true;
        attackTimer = 0f;
        hitApplied = false;
        bufferedAttack = false;
        comboChainFinished = false;
        timeSinceLastAttack = 0f;
        hitThisStrike.Clear();
    }

    private void RotateTowardLockedTarget(float deltaTime)
    {
        if (targetLock == null || !targetLock.HasTarget)
            return;

        Vector3 direction = targetLock.CurrentTarget.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion desiredRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, desiredRotation,
            1f - Mathf.Exp(-lockedFacingSharpness * deltaTime));
    }

    private float GetCurrentStaggerPower()
    {
        if (staggerPowerByComboStep == null || staggerPowerByComboStep.Length == 0)
            return 0f;

        int index = Mathf.Clamp(activeComboStep - 1, 0, staggerPowerByComboStep.Length - 1);
        return staggerPowerByComboStep[index];
    }

    private void ApplyDamage(IDamageable target)
    {
        if (target == null)
            return;

        // Apply stagger first so a threshold-breaking hit enters the stagger state
        // before EnemyHealth publishes its non-lethal hit-reaction event.
        if (target is IStaggerable staggerable)
            staggerable.ApplyStagger(GetCurrentStaggerPower());

        target.ReceiveDamage(comboDamage[comboIndex]);
    }

    private void ApplyStrike()
    {
        Vector3 center = transform.position + Vector3.up * hitHeight
                         + transform.forward * (hitRadius * 0.75f);

        int hitCount = Physics.OverlapSphereNonAlloc(
            center, hitRadius, hitBuffer, enemyLayers, QueryTriggerInteraction.Ignore);

        if (hitCount == hitBuffer.Length && !warnedHitBufferFull)
        {
            warnedHitBufferFull = true;
            Debug.LogWarning(
                "AriaCombatController hit buffer is full. Some nearby colliders may not be checked; increase the buffer capacity if this occurs in the scene.",
                this);
        }

        if (targetLock != null && targetLock.HasTarget)
        {
            EnemyHealth selected = targetLock.CurrentTarget;
            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = hitBuffer[i];
                if (hit == null)
                    continue;

                EnemyHealth candidate = hit.GetComponentInParent<EnemyHealth>();
                if (candidate != selected || hitThisStrike.Contains(candidate))
                    continue;

                hitThisStrike.Add(candidate);
                ApplyDamage(candidate);
                break;
            }
        }
        else
        {
            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = hitBuffer[i];
                if (hit == null || hit.transform.root == transform.root)
                    continue;

                IDamageable damageable = hit.GetComponentInParent<IDamageable>();
                if (damageable == null || hitThisStrike.Contains(damageable))
                    continue;

                hitThisStrike.Add(damageable);
                ApplyDamage(damageable);
            }
        }

        if (comboIndex < comboDamage.Length - 1)
            comboIndex++;
        else
            comboChainFinished = true;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.35f);
        Vector3 center = transform.position + Vector3.up * hitHeight
                         + transform.forward * (hitRadius * 0.75f);
        Gizmos.DrawWireSphere(center, hitRadius);
    }
}
