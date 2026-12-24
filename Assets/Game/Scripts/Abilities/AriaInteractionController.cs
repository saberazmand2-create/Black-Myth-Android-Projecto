using System;
using System.Collections.Generic;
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
    // Reused for every collider query; avoids allocating a new component array per candidate.
    private readonly List<MonoBehaviour> parentBehaviours = new List<MonoBehaviour>(8);
    private IPlayerInteractable currentTarget;
    private string currentPrompt = string.Empty;
    private float refreshTimer;
    private bool bufferFullWarningShown;

    public event Action<string> PromptChanged;
    public string CurrentPrompt => currentPrompt;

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

        if (count == results.Length && !bufferFullWarningShown)
        {
            bufferFullWarningShown = true;
            Debug.LogWarning("AriaInteractionController: interaction overlap buffer is full. Some nearby interactables may be missed; increase the buffer capacity.", this);
        }

        for (int i = 0; i < count; i++)
        {
            Collider hit = results[i];
            if (hit == null)
                continue;

            parentBehaviours.Clear();
            hit.GetComponentsInParent<MonoBehaviour>(false, parentBehaviours);
            for (int j = 0; j < parentBehaviours.Count; j++)
            {
                IPlayerInteractable candidate = parentBehaviours[j] as IPlayerInteractable;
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

        string nextPrompt = bestTarget == null ? string.Empty : bestTarget.InteractionPrompt;
        if (currentTarget != bestTarget ||
            !string.Equals(currentPrompt, nextPrompt, StringComparison.Ordinal))
        {
            currentTarget = bestTarget;
            currentPrompt = nextPrompt;
            PromptChanged?.Invoke(currentPrompt);
        }
    }

    private void OnDisable()
    {
        if (currentTarget != null || !string.IsNullOrEmpty(currentPrompt))
        {
            currentTarget = null;
            currentPrompt = string.Empty;
            PromptChanged?.Invoke(string.Empty);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Transform origin = interactionOrigin != null ? interactionOrigin : transform;
        Gizmos.DrawWireSphere(origin.position, interactionRadius);
    }
}
