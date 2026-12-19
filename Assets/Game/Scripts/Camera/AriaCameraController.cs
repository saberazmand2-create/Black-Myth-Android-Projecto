using UnityEngine;

/// <summary>
/// Lightweight orbit camera for the first prototype.
/// Assign a Camera Transform and a target pivot near Aria's upper body.
/// </summary>
public sealed class AriaCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private AriaPlayerInput playerInput;

    [Header("Orbit")]
    [SerializeField, Min(0.1f)] private float distance = 4.5f;
    [SerializeField] private float sensitivity = 0.18f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float initialPitch = 15f;
    [SerializeField] private float initialYaw = 0f;
    [SerializeField, Min(0f)] private float positionSharpness = 15f;

    private float yaw;
    private float pitch;
    private Transform lockTarget;

    private void Start()
    {
        yaw = initialYaw;
        pitch = Mathf.Clamp(initialPitch, minPitch, maxPitch);
        UpdateCameraPosition(true);
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        // An inactive or destroyed enemy must never remain the camera's lock target.
        if (lockTarget == null || !lockTarget.gameObject.activeInHierarchy)
            lockTarget = null;

        Vector2 look = playerInput != null ? playerInput.ConsumeLookDelta() : Vector2.zero;
        yaw += look.x * sensitivity;
        pitch -= look.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        if (lockTarget != null)
        {
            Vector3 direction = lockTarget.position - target.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Vector3 flatDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
                float desiredYaw = Mathf.Atan2(flatDirection.x, flatDirection.z) * Mathf.Rad2Deg;
                float desiredPitch = -Mathf.Atan2(direction.y, flatDirection.magnitude) * Mathf.Rad2Deg;
                yaw = Mathf.LerpAngle(yaw, desiredYaw, 1f - Mathf.Exp(-positionSharpness * Time.deltaTime));
                pitch = Mathf.Lerp(pitch, Mathf.Clamp(desiredPitch, minPitch, maxPitch),
                    1f - Mathf.Exp(-positionSharpness * Time.deltaTime));
            }
        }

        UpdateCameraPosition(false);
    }

    private void UpdateCameraPosition(bool instant)
    {
        if (target == null)
            return;

        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = target.position - (orbitRotation * Vector3.forward * distance);

        transform.position = instant
            ? desiredPosition
            : Vector3.Lerp(
                transform.position,
                desiredPosition,
                1f - Mathf.Exp(-positionSharpness * Time.deltaTime)
            );

        transform.rotation = orbitRotation;
    }

    public void SetTarget(Transform value)
    {
        target = value;
    }

    public void SetPlayerInput(AriaPlayerInput value)
    {
        playerInput = value;
    }

    public void SetLockTarget(Transform value)
    {
        lockTarget = value != null && value.gameObject.activeInHierarchy ? value : null;
    }

    public void ClearLockTarget()
    {
        lockTarget = null;
    }
}
