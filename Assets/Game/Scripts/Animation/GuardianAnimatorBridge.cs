using UnityEngine;

/// <summary>
/// Maps the Guardian AI and health states to Animator parameters.
/// </summary>
[RequireComponent(typeof(Animator))]
public sealed class GuardianAnimatorBridge : MonoBehaviour
{
    [SerializeField] private IronstoneGuardianAI guardianAI;
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private BossPoiseController bossPoise;

    [Header("Hit Reaction")]
    [SerializeField, Min(0f)] private float heavyHitDamageThreshold = 18f;
    [SerializeField, Min(0f)] private float reactionLockDuration = 0.22f;

    private float reactionLockTimer;
    private bool currentReactionIsHeavy;

    private Animator animator;
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int IsAttacking = Animator.StringToHash("IsAttacking");
    private static readonly int IsStaggered = Animator.StringToHash("IsStaggered");
    private static readonly int IsPoiseBroken = Animator.StringToHash("IsPoiseBroken");
    private static readonly int IsDefeated = Animator.StringToHash("IsDefeated");
    private static readonly int Hit = Animator.StringToHash("Hit");
    private static readonly int HitHeavy = Animator.StringToHash("HitHeavy");
    private static readonly int SpecialAttackType = Animator.StringToHash("SpecialAttackType");
    private static readonly int SpecialAttackTelegraph = Animator.StringToHash("SpecialAttackTelegraph");
    private static readonly int AttackTelegraph = Animator.StringToHash("AttackTelegraph");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (guardianAI == null) guardianAI = GetComponentInParent<IronstoneGuardianAI>();
        if (enemyHealth == null) enemyHealth = GetComponentInParent<EnemyHealth>();
        if (bossPoise == null) bossPoise = GetComponentInParent<BossPoiseController>();
    }

    private void OnEnable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.HitReceivedWithDamage += HandleHitReceived;
            enemyHealth.Defeated += HandleDefeated;
        }

        if (guardianAI != null)
        {
            guardianAI.AttackTelegraphed += HandleAttackTelegraphed;
            guardianAI.AttackCancelled += HandleAttackCancelled;
            guardianAI.SpecialAttackTelegraphed += HandleSpecialAttackTelegraphed;
            guardianAI.SpecialAttackResolved += HandleSpecialAttackResolved;
            guardianAI.SpecialAttackCancelled += HandleSpecialAttackCancelled;
        }
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.HitReceivedWithDamage -= HandleHitReceived;
            enemyHealth.Defeated -= HandleDefeated;
        }

        if (guardianAI != null)
        {
            guardianAI.AttackTelegraphed -= HandleAttackTelegraphed;
            guardianAI.AttackCancelled -= HandleAttackCancelled;
            guardianAI.SpecialAttackTelegraphed -= HandleSpecialAttackTelegraphed;
            guardianAI.SpecialAttackResolved -= HandleSpecialAttackResolved;
            guardianAI.SpecialAttackCancelled -= HandleSpecialAttackCancelled;
        }
    }

    private void HandleDefeated()
    {
        if (animator == null || !animator.isActiveAndEnabled)
            return;

        animator.ResetTrigger(Hit);
        animator.ResetTrigger(HitHeavy);
        animator.ResetTrigger(AttackTelegraph);
        animator.ResetTrigger(SpecialAttackTelegraph);
        animator.SetInteger(SpecialAttackType, 0);
        animator.SetBool(IsAttacking, false);
        animator.SetBool(IsMoving, false);
        animator.SetBool(IsStaggered, false);
        animator.SetBool(IsPoiseBroken, false);
        animator.SetBool(IsDefeated, true);
    }

    private void HandleAttackTelegraphed(float radius, float warningSeconds)
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetTrigger(AttackTelegraph);
    }

    private void HandleAttackCancelled()
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.ResetTrigger(AttackTelegraph);
    }

    private void HandleSpecialAttackTelegraphed(
        BossSpecialAttackType attackType, float radius, float telegraphSeconds)
    {
        if (animator == null || !animator.isActiveAndEnabled)
            return;

        animator.SetInteger(SpecialAttackType, (int)attackType + 1);
        animator.SetTrigger(SpecialAttackTelegraph);
    }

    private void HandleSpecialAttackResolved(BossSpecialAttackType attackType)
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetInteger(SpecialAttackType, 0);
    }

    private void HandleSpecialAttackCancelled(BossSpecialAttackType attackType)
    {
        if (animator == null || !animator.isActiveAndEnabled)
            return;

        animator.ResetTrigger(SpecialAttackTelegraph);
        animator.SetInteger(SpecialAttackType, 0);
    }

    private void HandleHitReceived(float damage)
    {
        if (animator == null || !animator.isActiveAndEnabled ||
            enemyHealth == null || enemyHealth.IsDefeated)
            return;

        // Stagger and boss poise-break reactions have higher priority than ordinary hit flinches.
        if ((guardianAI != null && guardianAI.IsStaggered) ||
            (bossPoise != null && bossPoise.IsBroken))
            return;

        bool incomingHeavy = damage >= heavyHitDamageThreshold;
        if (reactionLockTimer > 0f)
        {
            // A heavy reaction may replace a light one, but light/repeated hits
            // cannot restart an active reaction or interrupt a heavy reaction.
            if (!incomingHeavy || currentReactionIsHeavy)
                return;

            animator.ResetTrigger(Hit);
        }

        currentReactionIsHeavy = incomingHeavy;
        reactionLockTimer = reactionLockDuration;
        animator.SetTrigger(incomingHeavy ? HitHeavy : Hit);
    }

    private void Update()
    {
        if (reactionLockTimer > 0f)
        {
            reactionLockTimer = Mathf.Max(0f, reactionLockTimer - Time.deltaTime);
            if (reactionLockTimer <= 0f)
                currentReactionIsHeavy = false;
        }

        if (animator == null) return;

        bool defeated = (enemyHealth != null && enemyHealth.IsDefeated) ||
                        (guardianAI != null && guardianAI.IsDefeated);

        animator.SetBool(IsDefeated, defeated);
        if (defeated)
        {
            animator.SetBool(IsStaggered, false);
            animator.SetBool(IsPoiseBroken, false);
            animator.SetBool(IsAttacking, false);
            animator.SetBool(IsMoving, false);
            return;
        }

        animator.SetBool(IsStaggered, guardianAI != null && guardianAI.IsStaggered);
        animator.SetBool(IsPoiseBroken, bossPoise != null && bossPoise.IsBroken);
        animator.SetBool(IsAttacking, guardianAI != null && guardianAI.IsAttacking);
        animator.SetBool(IsMoving, guardianAI != null && guardianAI.IsMoving);
    }
}
