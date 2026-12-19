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

    private Animator animator;
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int IsAttacking = Animator.StringToHash("IsAttacking");
    private static readonly int IsStaggered = Animator.StringToHash("IsStaggered");
    private static readonly int IsPoiseBroken = Animator.StringToHash("IsPoiseBroken");
    private static readonly int IsDefeated = Animator.StringToHash("IsDefeated");
    private static readonly int Hit = Animator.StringToHash("Hit");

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
            enemyHealth.HitReceived += HandleHitReceived;
    }

    private void OnDisable()
    {
        if (enemyHealth != null)
            enemyHealth.HitReceived -= HandleHitReceived;
    }

    private void HandleHitReceived()
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetTrigger(Hit);
    }

    private void Update()
    {
        if (animator == null) return;

        bool defeated = (enemyHealth != null && enemyHealth.IsDefeated) ||
                        (guardianAI != null && guardianAI.IsDefeated);

        animator.SetBool(IsDefeated, defeated);
        animator.SetBool(IsStaggered, guardianAI != null && guardianAI.IsStaggered);
        animator.SetBool(IsPoiseBroken, bossPoise != null && bossPoise.IsBroken);
        animator.SetBool(IsAttacking, guardianAI != null && guardianAI.IsAttacking);
        animator.SetBool(IsMoving, guardianAI != null && guardianAI.IsMoving);
    }
}
