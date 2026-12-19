using UnityEngine;

/// <summary>
/// Camera-relative movement, jump and a short directional dodge.
/// Requires a CharacterController and an AriaPlayerInput reference.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class AriaPlayerMotor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 4.2f;
    [SerializeField, Min(0f)] private float rotationSharpness = 12f;
    [SerializeField, Min(0f)] private float gravity = 22f;
    [SerializeField, Min(0f)] private float jumpHeight = 1.15f;

    [Header("Dodge")]
    [SerializeField, Min(0f)] private float dodgeSpeed = 8f;
    [SerializeField, Min(0.05f)] private float dodgeDuration = 0.22f;
    [SerializeField, Min(0f)] private float dodgeCooldown = 0.7f;

    private CharacterController controller;
    private float verticalVelocity;
    private float dodgeTimer;
    private float dodgeCooldownTimer;
    private Vector3 dodgeDirection;

    public bool IsDodging => dodgeTimer > 0f;\n    public bool IsGrounded => controller != null && controller.isGrounded;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (playerInput == null)
            playerInput = GetComponent<AriaPlayerInput>();
    }

    private void Update()
    {
        if (playerInput == null)
            return;

        float deltaTime = Time.deltaTime;
        dodgeCooldownTimer = Mathf.Max(0f, dodgeCooldownTimer - deltaTime);

        UpdateVerticalMotion();
        TryStartDodge();
        MoveCharacter(deltaTime);
    }

    private void UpdateVerticalMotion()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (playerInput.ConsumeJumpPressed() && controller.isGrounded && !IsDodging)
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);

        verticalVelocity -= gravity * Time.deltaTime;
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
    }

    private void TryStartDodge()
    {
        if (!playerInput.ConsumeDodgePressed())
            return;

        if (dodgeCooldownTimer > 0f || IsDodging)
            return;

        Vector3 desiredDirection = GetCameraRelativeDirection(playerInput.MoveValue);

        if (desiredDirection.sqrMagnitude < 0.001f)
            desiredDirection = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;

        dodgeDirection = desiredDirection.normalized;
        dodgeTimer = dodgeDuration;
        dodgeCooldownTimer = dodgeCooldown;
    }

    private void MoveCharacter(float deltaTime)
    {
        Vector2 input = playerInput.MoveValue;
        Vector3 moveDirection = GetCameraRelativeDirection(input);

        if (IsDodging)
        {
            dodgeTimer = Mathf.Max(0f, dodgeTimer - deltaTime);
            moveDirection = dodgeDirection;
        }

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSharpness * deltaTime
            );
        }

        float horizontalSpeed = IsDodging ? dodgeSpeed : moveSpeed;
        Vector3 velocity = moveDirection * horizontalSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * deltaTime);
    }

    public void ResetMotionState()
    {
        verticalVelocity = 0f;
        dodgeTimer = 0f;
        dodgeCooldownTimer = 0f;
        dodgeDirection = Vector3.zero;
    }

    public void SetCameraTransform(Transform value)
    {
        cameraTransform = value;
    }

    public void SetPlayerInput(AriaPlayerInput value)
    {
        playerInput = value;
    }
}
