using System;
using UnityEngine;

/// <summary>
/// Finds the nearest usable world object and consumes the mobile interaction input.
/// Add this component to Aria's root.
/// </summary>
public sealed class AriaInteractionController : MonoBehaviour
{
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private Transform interactionOrigin;
    [SerializeField, Min(0.25f)] private float interactionRadius = 2.5f;
    [SerializeField, Min(0.02f)] private float refreshInterval = 0.1f;
    [SerializeField, Range(-1f, 1f)] private float minimumForwardDot = 0.1f;
    [SerializeField] private LayerMask interactableLayers = ~0;

    private readonly Collider[] results = new Collider[24];
    private IPlayerInteractable currentTarget;
    private float refreshTimer;

    public event Action<string> PromptChanged;

    private void Awake()
    {
        if (playerInput == null)
            playerInput = GetComponent<AriaPlayerInput>();

        if (interactionOrigin == null)
            interactionOrigin = transform;
    }

    private void Update()
    {
        refreshTimer -= Time.deltaTime;
        if (refreshTimer <= 0f)
        {
            RefreshTarget();
            refreshTimer = refreshInterval;
        }

        if (playerInput != null && playerInput.ConsumeInteractPressed())
        {
            // Refresh immediately on input so interaction never relies on a stale target.
            RefreshTarget();
            if (currentTarget != null && currentTarget.CanInteract(transform))
            {
                currentTarget.Interact(transform);
                RefreshTarget();
            }
        }
    }

    private void RefreshTarget()
    {
        IPlayerInteractable bestTarget = null;
        float bestDistanceSquared = interactionRadius * interactionRadius;
        Vector3 origin = interactionOrigin.position;
        int count = Physics.OverlapSphereNonAlloc(
            origin, interactionRadius, results, interactableLayers,
            QueryTriggerInteraction.Collide);

        for (int i = 0; i < count; i++)
        {
            Collider hit = results[i];
            if (hit == null)
                continue;

            MonoBehaviour[] behaviours = hit.GetComponentsInParent<MonoBehaviour>();
            for (int j = 0; j < behaviours.Length; j++)
            {
                IPlayerInteractable candidate = behaviours[j] as IPlayerInteractable;
                if (candidate == null || !candidate.CanInteract(transform))
                    continue;

                Vector3 toTarget = hit.ClosestPoint(origin) - origin;
                float distanceSquared = toTarget.sqrMagnitude;
                if (distanceSquared > bestDistanceSquared)
                    continue;

                if (toTarget.sqrMagnitude > 0.0001f &&
                    Vector3.Dot(transform.forward, toTarget.normalized) < minimumForwardDot)
                    continue;

                bestDistanceSquared = distanceSquared;
                bestTarget = candidate;
            }
        }

        if (currentTarget != bestTarget)
        {
            currentTarget = bestTarget;
            PromptChanged?.Invoke(currentTarget == null ? string.Empty : currentTarget.InteractionPrompt);
        }
    }

    private void OnDisable()
    {
        if (currentTarget != null)
        {
            currentTarget = null;
            PromptChanged?.Invoke(string.Empty);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform origin = interactionOrigin != null ? interactionOrigin : transform;
        Gizmos.DrawWireSphere(origin.position, interactionRadius);
    }
}
