using UnityEngine;

/// <summary>
/// Lightweight prototype AI: idle, pursue, attack, and staggered states.
/// Uses CharacterController movement and does not require NavMesh.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class IronstoneGuardianAI : MonoBehaviour
{
    private enum State { Idle, Pursue, Attack, Staggered, Defeated }

    [Header("Target")]
    [SerializeField] private Transform target;
    [SerializeField] private AriaHealth targetHealth;

    [Header("Detection and movement")]
    [SerializeField, Min(0.1f)] private float detectionRange = 10f;
    [SerializeField, Min(0.1f)] private float attackRange = 2.1f;
    [SerializeField, Min(0f)] private float moveSpeed = 2.2f;
    [SerializeField, Min(0f)] private float turnSpeed = 7f;
    [SerializeField, Min(0f)] private float gravity = 20f;

    [Header("Attack")]
    [SerializeField, Min(0f)] private float attackDamage = 10f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 2.0f;
    [SerializeField, Min(0f)] private float attackWindup = 0.55f;

    [Header("Stagger")]
    [SerializeField, Min(0.1f)] private float staggerDuration = 1.15f;

    private CharacterController controller;
    private EnemyHealth enemyHealth;
    private BossPoiseController bossPoise;
    private BossPhaseController bossPhases;
    private State state = State.Idle;
    private float verticalVelocity;
    private float cooldownTimer;
    private float windupTimer;
    private float staggerTimer;
    private bool attackApplied;

    public bool IsDefeated => state == State.Defeated;
    public bool IsMoving => state == State.Pursue;
    public bool IsAttacking => state == State.Attack;
    public bool IsStaggered => state == State.Staggered;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        enemyHealth = GetComponent<EnemyHealth>();
        bossPoise = GetComponent<BossPoiseController>();
        bossPhases = GetComponent<BossPhaseController>();
        if (enemyHealth != null)
        {
            enemyHealth.Defeated += HandleDefeated;
            enemyHealth.StaggerTriggered += HandleStaggerTriggered;
        }
    }

    private void OnDestroy()
    {
        if (enemyHealth != null)
        {
            enemyHealth.Defeated -= HandleDefeated;
            enemyHealth.StaggerTriggered -= HandleStaggerTriggered;
        }
    }

    private void Update()
    {
        if (IsDefeated)
            return;

        float dt = Time.deltaTime;

        if (state == State.Staggered)
        {
            staggerTimer -= dt;
            ApplyGravity(dt);
            if (staggerTimer <= 0f)
                state = State.Idle;
            return;
        }

        if (target == null)
            return;

        cooldownTimer = Mathf.Max(0f, cooldownTimer - dt);

        Vector3 flatOffset = target.position - transform.position;
        flatOffset.y = 0f;
        float distance = flatOffset.magnitude;

        if (targetHealth != null && targetHealth.IsDefeated)
        {
            state = State.Idle;
            ApplyGravity(dt);
            return;
        }

        if (distance > detectionRange)
        {
            state = State.Idle;
            ApplyGravity(dt);
            return;
        }

        if (distance <= attackRange)
        {
            if (state != State.Attack && cooldownTimer <= 0f)
                BeginAttack();

            if (state == State.Attack)
                UpdateAttack(dt, flatOffset);
            else
                FaceTarget(flatOffset, dt);

            ApplyGravity(dt);
            return;
        }

        state = State.Pursue;
        MoveTowards(flatOffset, dt);
        ApplyGravity(dt);
    }

    private void BeginAttack()
    {
        state = State.Attack;
        float windupMultiplier = bossPhases != null ? bossPhases.AttackWindupMultiplier : 1f;
        windupTimer = attackWindup * windupMultiplier;
        attackApplied = false;
    }

    private void UpdateAttack(float dt, Vector3 direction)
    {
        FaceTarget(direction, dt);
        windupTimer -= dt;

        if (!attackApplied && windupTimer <= 0f)
        {
            attackApplied = true;
            if (targetHealth != null &&
                Vector3.Distance(transform.position, target.position) <= attackRange + 0.35f)
                targetHealth.ReceiveDamage(attackDamage * GetBossDamageMultiplier());

            cooldownTimer = attackCooldown * GetBossCooldownMultiplier();
            state = State.Idle;
        }
    }

    private void MoveTowards(Vector3 direction, float dt)
    {
        FaceTarget(direction, dt);
        Vector3 velocity = direction.normalized * moveSpeed * GetBossMoveSpeedMultiplier();
        velocity.y = verticalVelocity;
        controller.Move(velocity * dt);
    }

    private float GetBossMoveSpeedMultiplier()
    {
        return bossPhases != null ? bossPhases.MoveSpeedMultiplier : 1f;
    }

    private float GetBossDamageMultiplier()
    {
        return bossPhases != null ? bossPhases.AttackDamageMultiplier : 1f;
    }

    private float GetBossCooldownMultiplier()
    {
        return bossPhases != null ? bossPhases.AttackCooldownMultiplier : 1f;
    }

    private void FaceTarget(Vector3 direction, float dt)
    {
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion desired = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnSpeed * dt);
    }

    private void ApplyGravity(float dt)
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity -= gravity * dt;

        controller.Move(Vector3.up * verticalVelocity * dt);
    }

    private void HandleStaggerTriggered()
    {
        if (IsDefeated)
            return;

        state = State.Staggered;
        staggerTimer = bossPoise != null ? bossPoise.BreakDuration : staggerDuration;
        windupTimer = 0f;
        attackApplied = false;
        cooldownTimer = Mathf.Max(cooldownTimer, staggerTimer);
    }

    private void HandleDefeated()
    {
        state = State.Defeated;
        enabled = false;
    }

    public void ResetForRespawn()
    {
        state = State.Idle;
        verticalVelocity = 0f;
        cooldownTimer = 0f;
        windupTimer = 0f;
        staggerTimer = 0f;
        attackApplied = false;
        enabled = true;
    }

    public void SetTarget(Transform newTarget, AriaHealth health)
    {
        target = newTarget;
        targetHealth = health;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
