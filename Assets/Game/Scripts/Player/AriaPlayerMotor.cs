using UnityEngine;

/// <summary>
/// First playable movement foundation for Aria.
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

    private CharacterController controller;
    private float verticalVelocity;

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

        UpdateVerticalMotion();
        MoveRelativeToCamera();
    }

    private void UpdateVerticalMotion()
    {
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (playerInput.ConsumeJumpPressed() && controller.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);

        verticalVelocity -= gravity * Time.deltaTime;
    }

    private void MoveRelativeToCamera()
    {
        Vector2 input = playerInput.MoveValue;

        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;

        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        Vector3 moveDirection = forward * input.y + right * input.x;
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSharpness * Time.deltaTime
            );
        }

        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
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
