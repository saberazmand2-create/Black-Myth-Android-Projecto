using System;
using UnityEngine;

/// <summary>
/// Mobile-friendly target lock. UI can call ToggleLockAtScreenPosition with a tap position.
/// Target switching chooses the next valid enemy on the requested side of the screen.
/// </summary>
public sealed class AriaTargetLockController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private AriaCameraController cameraController;

    [Header("Targeting")]
    [SerializeField, Min(1f)] private float maxLockDistance = 18f;
    [SerializeField] private LayerMask targetLayers = ~0;
    [SerializeField, Min(0.1f)] private float switchSearchRadius = 22f;

    private readonly Collider[] switchHits = new Collider[32];
    private EnemyHealth currentTarget;

    public EnemyHealth CurrentTarget => currentTarget;
    public bool HasTarget => IsValid(currentTarget);

    public event Action<EnemyHealth> TargetChanged;

    private void Awake()
    {
        ResolveCameraReferences();
    }

    private void ResolveCameraReferences()
    {
        // Camera.main may not exist yet during Awake if the gameplay camera is
        // enabled or tagged later. Retry when a lock/switch action is requested.
        if (gameplayCamera == null)
            gameplayCamera = Camera.main;

        if (cameraController == null && gameplayCamera != null)
            cameraController = gameplayCamera.GetComponent<AriaCameraController>();
    }

    private void OnDisable()
    {
        ClearTarget();
    }

    private void Update()
    {
        if (currentTarget != null && !IsValid(currentTarget))
            ClearTarget();
    }

    /// <summary>Call from a UI button or touch handler with the tap's screen position.</summary>
    public void ToggleLockAtScreenPosition(Vector2 screenPosition)
    {
        if (HasTarget)
        {
            ClearTarget();
            return;
        }

        ResolveCameraReferences();
        if (gameplayCamera == null)
            return;

        Ray ray = gameplayCamera.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, maxLockDistance, targetLayers,
                QueryTriggerInteraction.Ignore))
        {
            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
            if (IsValid(enemy))
                SetTarget(enemy);
        }
    }

    public void LockTarget(EnemyHealth enemy)
    {
        if (IsValid(enemy))
            SetTarget(enemy);
    }

    public void ClearTarget()
    {
        UnsubscribeFromCurrentTarget();
        currentTarget = null;
        if (cameraController != null)
            cameraController.ClearLockTarget();
        TargetChanged?.Invoke(null);
    }

    public void SwitchTargetLeft()
    {
        SwitchTarget(-1f);
    }

    public void SwitchTargetRight()
    {
        SwitchTarget(1f);
    }

    private void SwitchTarget(float side)
    {
        ResolveCameraReferences();
        if (!HasTarget || gameplayCamera == null)
            return;

        int count = Physics.OverlapSphereNonAlloc(
            transform.position, switchSearchRadius, switchHits, targetLayers,
            QueryTriggerInteraction.Ignore);

        EnemyHealth best = null;
        float bestScreenDistance = float.MaxValue;
        Vector3 currentScreen = gameplayCamera.WorldToScreenPoint(currentTarget.transform.position);

        for (int i = 0; i < count; i++)
        {
            Collider candidateCollider = switchHits[i];
            if (candidateCollider == null)
                continue;

            EnemyHealth candidate = candidateCollider.GetComponentInParent<EnemyHealth>();
            if (!IsValid(candidate) || candidate == currentTarget)
                continue;

            Vector3 screen = gameplayCamera.WorldToScreenPoint(candidate.transform.position);
            if (screen.z <= 0f || (screen.x - currentScreen.x) * side <= 0f)
                continue;

            float score = Mathf.Abs(screen.x - currentScreen.x) +
                          Mathf.Abs(screen.y - currentScreen.y) * 0.35f;
            if (score < bestScreenDistance)
            {
                bestScreenDistance = score;
                best = candidate;
            }
        }

        if (best != null)
            SetTarget(best);
    }

    private void SetTarget(EnemyHealth enemy)
    {
        if (!IsValid(enemy) || currentTarget == enemy)
            return;

        ResolveCameraReferences();
        UnsubscribeFromCurrentTarget();
        currentTarget = enemy;
        currentTarget.Defeated += HandleCurrentTargetDefeated;

        if (cameraController != null)
            cameraController.SetLockTarget(enemy.transform);
        TargetChanged?.Invoke(enemy);
    }

    private void HandleCurrentTargetDefeated()
    {
        ClearTarget();
    }

    private void UnsubscribeFromCurrentTarget()
    {
        if (currentTarget != null)
            currentTarget.Defeated -= HandleCurrentTargetDefeated;
    }

    private bool IsValid(EnemyHealth enemy)
    {
        return enemy != null && enemy.gameObject.activeInHierarchy && !enemy.IsDefeated &&
               Vector3.Distance(transform.position, enemy.transform.position) <= maxLockDistance;
    }
}
