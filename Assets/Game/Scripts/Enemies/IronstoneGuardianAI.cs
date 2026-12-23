using UnityEngine;

/// <summary>
/// Lightweight prototype AI: idle, pursue, attack, and staggered states.
/// Uses CharacterController movement and does not require NavMesh.
/// </summary>
public enum BossSpecialAttackType
{
    GroundSlam,
    HeavyStrike
}

[RequireComponent(typeof(CharacterController))]
public sealed class IronstoneGuardianAI : MonoBehaviour, IParryReactive
{
    private enum State { Idle, Pursue, Attack, SpecialAttack, Staggered, Defeated }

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
    [SerializeField, Min(0.1f)] private float normalAttackHitRadius = 1.15f;
    [SerializeField, Min(0.1f)] private float heavyStrikeHitRadius = 1.45f;
    [SerializeField] private LayerMask targetLayers = ~0;
    [SerializeField] private LayerMask obstructionLayers = ~0;

    [Header("Special attack: Ground Slam")]
    [SerializeField, Min(0.1f)] private float groundSlamRadiusPhaseTwo = 3.8f;
    [SerializeField, Min(0.1f)] private float groundSlamRadiusPhaseThree = 4.8f;
    [SerializeField, Min(0f)] private float groundSlamDamage = 18f;
    [SerializeField, Min(0.1f)] private float groundSlamTelegraph = 1.15f;
    [SerializeField, Min(0.1f)] private float groundSlamCooldown = 7f;
    [SerializeField, Range(0f, 1f)] private float specialAttackChance = 0.35f;
    [SerializeField, Min(0.1f)] private float heavyStrikeRange = 2.8f;
    [SerializeField, Min(0f)] private float heavyStrikeDamage = 22f;
    [SerializeField, Min(0.1f)] private float heavyStrikeTelegraph = 0.85f;
    [SerializeField, Min(0.1f)] private float heavyStrikeCooldown = 5.5f;

    [Header("Stagger")]
    [SerializeField, Min(0.1f)] private float staggerDuration = 1.15f;
    [SerializeField, Min(0.1f)] private float parryStaggerDuration = 1.25f;

    private CharacterController controller;
    private EnemyHealth enemyHealth;
    private BossPoiseController bossPoise;
    private BossPhaseController bossPhases;
    private State state = State.Idle;
    private float verticalVelocity;
    private float cooldownTimer;
    private float windupTimer;
    private float staggerTimer;
    private float specialWindupTimer;
    private float specialCooldownTimer;
    private float activeSpecialRadius;
    private float activeSpecialDamage;
    private float activeSpecialCooldown;
    private BossSpecialAttackType activeSpecialType;
    private bool attackApplied;
    private bool hasRolledSpecialForCurrentEngagement;
    private readonly Collider[] targetHitBuffer = new Collider[24];
    private readonly RaycastHit[] obstructionBuffer = new RaycastHit[24];
    private bool warnedTargetHitBufferFull;

    public event System.Action<float, float> AttackTelegraphed;
    public event System.Action AttackResolved;
    public event System.Action AttackCancelled;
    public event System.Action<BossSpecialAttackType, float, float> SpecialAttackTelegraphed;
    public event System.Action<BossSpecialAttackType> SpecialAttackResolved;
    public event System.Action<BossSpecialAttackType> SpecialAttackCancelled;

    public bool IsDefeated => state == State.Defeated;
    public bool IsMoving => state == State.Pursue;
    public bool IsAttacking => state == State.Attack || state == State.SpecialAttack;
    public bool IsStaggered => state == State.Staggered;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        enemyHealth = GetComponent<EnemyHealth>();
        bossPoise = GetComponent<BossPoiseController>();
        bossPhases = GetComponent<BossPhaseController>();
    }

    private void OnEnable()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            enemyHealth.Defeated -= HandleDefeated;
            enemyHealth.StaggerTriggered -= HandleStaggerTriggered;
            enemyHealth.Defeated += HandleDefeated;
            enemyHealth.StaggerTriggered += HandleStaggerTriggered;
        }
    }

    private void OnDisable()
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
        specialCooldownTimer = Mathf.Max(0f, specialCooldownTimer - dt);

        Vector3 flatOffset = target.position - transform.position;
        flatOffset.y = 0f;
        float distance = flatOffset.magnitude;

        if (targetHealth != null && targetHealth.IsDefeated)
        {
            CancelSpecialAttackIfActive();
            CancelNormalAttackIfActive();
            state = State.Idle;
            ApplyGravity(dt);
            return;
        }

        // Once a special attack has begun, let its warning finish even if
        // the player moves outside its radius; the range check at impact
        // determines whether the player is hit.
        if (state == State.SpecialAttack)
        {
            UpdateSpecialAttack(dt, flatOffset);
            ApplyGravity(dt);
            return;
        }

        if (distance > detectionRange)
        {
            CancelSpecialAttackIfActive();
            CancelNormalAttackIfActive();
            state = State.Idle;
            hasRolledSpecialForCurrentEngagement = false;
            ApplyGravity(dt);
            return;
        }

        if (distance > GetGroundSlamRadius())
            hasRolledSpecialForCurrentEngagement = false;

        float specialTriggerRange = GetGroundSlamRadius();
        if (distance <= Mathf.Max(attackRange, specialTriggerRange))
        {
            if (state != State.Attack && state != State.SpecialAttack &&
                !hasRolledSpecialForCurrentEngagement &&
                specialCooldownTimer <= 0f && CanUseSpecialAttack())
            {
                hasRolledSpecialForCurrentEngagement = true;
                if (Random.value <= specialAttackChance)
                {
                    if (distance <= heavyStrikeRange && Random.value < 0.5f)
                        BeginSpecialAttack(BossSpecialAttackType.HeavyStrike);
                    else
                        BeginSpecialAttack(BossSpecialAttackType.GroundSlam);
                }
            }

            if (state == State.SpecialAttack)
                UpdateSpecialAttack(dt, flatOffset);
            else if (distance <= attackRange)
            {
                if (state != State.Attack && cooldownTimer <= 0f)
                    BeginAttack();

                if (state == State.Attack)
                    UpdateAttack(dt, flatOffset);
                else
                    FaceTarget(flatOffset, dt);
            }
            else
            {
                CancelNormalAttackIfActive();
                state = State.Pursue;
                MoveTowards(flatOffset, dt);
            }

            ApplyGravity(dt);
            return;
        }

        CancelNormalAttackIfActive();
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
        AttackTelegraphed?.Invoke(attackRange + 0.35f, windupTimer);
    }

    private bool CanUseSpecialAttack()
    {
        return bossPhases != null && bossPhases.CurrentPhase >= 2;
    }

    private float GetGroundSlamRadius()
    {
        if (bossPhases == null || bossPhases.CurrentPhase < 2)
            return 0f;

        return bossPhases.CurrentPhase >= 3
            ? groundSlamRadiusPhaseThree
            : groundSlamRadiusPhaseTwo;
    }

    private void BeginSpecialAttack(BossSpecialAttackType attackType)
    {
        state = State.SpecialAttack;
        activeSpecialType = attackType;

        if (attackType == BossSpecialAttackType.HeavyStrike)
        {
            activeSpecialRadius = heavyStrikeRange;
            activeSpecialDamage = heavyStrikeDamage;
            activeSpecialCooldown = heavyStrikeCooldown;
            specialWindupTimer = heavyStrikeTelegraph;
        }
        else
        {
            activeSpecialRadius = GetGroundSlamRadius();
            activeSpecialDamage = groundSlamDamage;
            activeSpecialCooldown = groundSlamCooldown;
            specialWindupTimer = groundSlamTelegraph;
        }

        attackApplied = false;
        SpecialAttackTelegraphed?.Invoke(
            activeSpecialType,
            activeSpecialRadius,
            specialWindupTimer);
    }

    private void UpdateSpecialAttack(float dt, Vector3 direction)
    {
        FaceTarget(direction, dt);
        specialWindupTimer -= dt;

        if (attackApplied || specialWindupTimer > 0f)
            return;

        attackApplied = true;
        bool targetHit;
        if (activeSpecialType == BossSpecialAttackType.HeavyStrike)
        {
            Vector3 hitCenter = transform.position + Vector3.up + transform.forward * 0.9f;
            targetHit = IsTargetInsideHitSphere(hitCenter, heavyStrikeHitRadius, true);
        }
        else
        {
            Vector3 hitCenter = transform.position + Vector3.up * 0.45f;
            targetHit = IsTargetInsideHitSphere(hitCenter, activeSpecialRadius, false);
        }

        if (targetHit)
        {
            float phaseDamage = GetBossDamageMultiplier();
            targetHealth.ReceiveDamage(activeSpecialDamage * phaseDamage, transform);
        }

        specialCooldownTimer = activeSpecialCooldown;
        cooldownTimer = Mathf.Max(cooldownTimer, activeSpecialCooldown * 0.5f);
        if (state != State.Staggered)
            state = State.Idle;
        SpecialAttackResolved?.Invoke(activeSpecialType);
    }

    private void UpdateAttack(float dt, Vector3 direction)
    {
        FaceTarget(direction, dt);
        windupTimer -= dt;

        if (!attackApplied && windupTimer <= 0f)
        {
            attackApplied = true;
            Vector3 hitCenter = transform.position + Vector3.up + transform.forward * 0.85f;
            if (IsTargetInsideHitSphere(hitCenter, normalAttackHitRadius, true))
                targetHealth.ReceiveDamage(attackDamage * GetBossDamageMultiplier(), transform);

            cooldownTimer = Mathf.Max(
                cooldownTimer,
                attackCooldown * GetBossCooldownMultiplier());
            if (state != State.Staggered)
            {
                state = State.Idle;
                AttackResolved?.Invoke();
            }
        }
    }

    private bool IsTargetInsideHitSphere(Vector3 center, float radius, bool requireLineOfSight)
    {
        if (targetHealth == null || targetHealth.IsDefeated)
            return false;

        int hitCount = Physics.OverlapSphereNonAlloc(
            center,
            radius,
            targetHitBuffer,
            targetLayers,
            QueryTriggerInteraction.Ignore);

        if (hitCount >= targetHitBuffer.Length && !warnedTargetHitBufferFull)
        {
            warnedTargetHitBufferFull = true;
            Debug.LogWarning(
                "Guardian target-hit buffer is full. Increase its capacity if target colliders are being missed.",
                this);
        }

        bool targetFound = false;
        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = targetHitBuffer[i];
            if (hitCollider == null)
                continue;

            AriaHealth hitHealth = hitCollider.GetComponentInParent<AriaHealth>();
            if (hitHealth == targetHealth)
            {
                targetFound = true;
                break;
            }
        }

        if (!targetFound)
            return false;

        if (!requireLineOfSight)
            return true;

        Vector3 origin = transform.position + Vector3.up;
        Vector3 targetPoint = targetHealth.transform.position + Vector3.up * 0.9f;
        Vector3 toTarget = targetPoint - origin;
        float targetDistance = toTarget.magnitude;

        if (targetDistance <= 0.05f)
            return true;

        int obstructionCount = Physics.RaycastNonAlloc(
            origin,
            toTarget / targetDistance,
            obstructionBuffer,
            targetDistance,
            obstructionLayers,
            QueryTriggerInteraction.Ignore);

        for (int i = 0; i < obstructionCount; i++)
        {
            Collider obstruction = obstructionBuffer[i].collider;
            if (obstruction == null)
                continue;

            Transform obstructionTransform = obstruction.transform;
            if (obstructionTransform == transform || obstructionTransform.IsChildOf(transform))
                continue;

            if (obstruction.GetComponentInParent<AriaHealth>() == targetHealth)
                continue;

            if (obstructionBuffer[i].distance < targetDistance - 0.1f)
                return false;
        }

        return true;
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

    private void CancelNormalAttackIfActive()
    {
        if (state != State.Attack)
            return;

        AttackCancelled?.Invoke();
        windupTimer = 0f;
        attackApplied = false;
    }

    private void CancelSpecialAttackIfActive()
    {
        if (state != State.SpecialAttack)
            return;

        SpecialAttackCancelled?.Invoke(activeSpecialType);
        state = State.Idle;
        specialWindupTimer = 0f;
        attackApplied = false;
    }

    private void HandleStaggerTriggered()
    {
        if (IsDefeated)
            return;

        CancelSpecialAttackIfActive();
        CancelNormalAttackIfActive();
        state = State.Staggered;
        staggerTimer = bossPoise != null ? bossPoise.BreakDuration : staggerDuration;
        windupTimer = 0f;
        specialWindupTimer = 0f;
        attackApplied = false;
        cooldownTimer = Mathf.Max(cooldownTimer, staggerTimer);
    }

    /// <summary>Interrupts the current attack after Aria lands a timed parry.</summary>
    public void OnParried(Transform parryingPlayer)
    {
        if (IsDefeated || state == State.Staggered)
            return;

        CancelSpecialAttackIfActive();
        CancelNormalAttackIfActive();
        state = State.Staggered;
        staggerTimer = parryStaggerDuration;
        windupTimer = 0f;
        specialWindupTimer = 0f;
        attackApplied = false;
        cooldownTimer = Mathf.Max(cooldownTimer, staggerTimer);
    }

    private void HandleDefeated()
    {
        CancelSpecialAttackIfActive();
        CancelNormalAttackIfActive();
        state = State.Defeated;

        // Stop physical movement/collision while leaving the Animator and
        // its bridge active for the defeat animation.
        if (controller != null)
            controller.enabled = false;

        enabled = false;
    }

    public void ResetForRespawn()
    {
        CancelSpecialAttackIfActive();
        CancelNormalAttackIfActive();
        state = State.Idle;
        verticalVelocity = 0f;
        cooldownTimer = 0f;
        windupTimer = 0f;
        staggerTimer = 0f;
        specialWindupTimer = 0f;
        specialCooldownTimer = 0f;
        activeSpecialRadius = 0f;
        activeSpecialDamage = 0f;
        activeSpecialCooldown = 0f;
        hasRolledSpecialForCurrentEngagement = false;
        attackApplied = false;

        if (controller != null)
            controller.enabled = true;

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
        Gizmos.color = Color.magenta;
        Vector3 normalHitCenter = transform.position + Vector3.up + transform.forward * 0.85f;
        Gizmos.DrawWireSphere(normalHitCenter, normalAttackHitRadius);
        Gizmos.color = Color.cyan;
        Vector3 heavyHitCenter = transform.position + Vector3.up + transform.forward * 0.9f;
        Gizmos.DrawWireSphere(heavyHitCenter, heavyStrikeHitRadius);
    }
}
