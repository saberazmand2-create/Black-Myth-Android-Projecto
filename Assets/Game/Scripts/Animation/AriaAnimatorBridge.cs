using UnityEngine;

/// <summary>
/// Connects Aria gameplay state to an Animator Controller.
/// Create the parameters listed in ANIMATION_SETUP.md before assigning a controller.
/// </summary>
[RequireComponent(typeof(Animator))]
public sealed class AriaAnimatorBridge : MonoBehaviour
{
    [Header("Gameplay references")]
    [SerializeField] private AriaPlayerMotor motor;
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private AriaCombatController combat;
    [SerializeField] private ReflectiveGuardController guard;
    [SerializeField] private AriaHealth health;

    [Header("Animator tuning")]
    [SerializeField, Min(0.1f)] private float speedDampTime = 0.12f;

    private Animator animator;
    private static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");
    private static readonly int IsDodging = Animator.StringToHash("IsDodging");
    private static readonly int IsAttacking = Animator.StringToHash("IsAttacking");
    private static readonly int IsGuarding = Animator.StringToHash("IsGuarding");
    private static readonly int AttackStep = Animator.StringToHash("AttackStep");
    private static readonly int Jump = Animator.StringToHash("Jump");
    private static readonly int Hit = Animator.StringToHash("Hit");
    private static readonly int ParrySuccess = Animator.StringToHash("ParrySuccess");
    private static readonly int IsDefeated = Animator.StringToHash("IsDefeated");

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (motor == null) motor = GetComponentInParent<AriaPlayerMotor>();
        if (playerInput == null) playerInput = GetComponentInParent<AriaPlayerInput>();
        if (combat == null) combat = GetComponentInParent<AriaCombatController>();
        if (guard == null) guard = GetComponentInParent<ReflectiveGuardController>();
        if (health == null) health = GetComponentInParent<AriaHealth>();
    }

    private void OnEnable()
    {
        if (playerInput != null)
            playerInput.JumpPressed += HandleJumpPressed;

        if (health != null)
        {
            health.HitReceived += HandleHitReceived;
            health.ParrySucceeded += HandleParrySucceeded;
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
            playerInput.JumpPressed -= HandleJumpPressed;

        if (health != null)
        {
            health.HitReceived -= HandleHitReceived;
            health.ParrySucceeded -= HandleParrySucceeded;
        }
    }

    private void HandleJumpPressed()
    {
        PlayJumpTrigger();
    }

    private void HandleHitReceived()
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetTrigger(Hit);
    }

    private void HandleParrySucceeded()
    {
        if (animator != null && animator.isActiveAndEnabled)
            animator.SetTrigger(ParrySuccess);
    }

    private void Update()
    {
        if (animator == null) return;

        Vector2 move = playerInput != null ? playerInput.MoveValue : Vector2.zero;
        animator.SetFloat(MoveSpeed, move.magnitude, speedDampTime, Time.deltaTime);
        animator.SetBool(IsDodging, motor != null && motor.IsDodging);
        animator.SetBool(IsAttacking, combat != null && combat.IsAttacking);
        animator.SetBool(IsGuarding, guard != null && guard.IsActive);
        animator.SetBool(IsDefeated, health != null && health.IsDefeated);
        animator.SetInteger(AttackStep, combat != null ? combat.CurrentComboStep : 0);

        // Grounded state is supplied by the motor through a public property.
        bool grounded = motor == null || motor.IsGrounded;
        animator.SetBool(IsGrounded, grounded);
    }

    /// <summary>Call from a UI jump button before/alongside AriaPlayerInput.PressJump.</summary>
    public void PlayJumpTrigger()
    {
        if (animator != null) animator.SetTrigger(Jump);
    }
}
