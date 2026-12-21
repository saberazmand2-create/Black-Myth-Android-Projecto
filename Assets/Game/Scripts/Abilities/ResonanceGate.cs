using System;
using UnityEngine;

/// <summary>
/// Simple gate prototype activated by Aria's resonance pulse.
/// Add a collider and assign a moving/visual gate transform.
/// </summary>
public sealed class ResonanceGate : MonoBehaviour, ResonanceInteractable
{
    [SerializeField] private Transform gateVisual;
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 3f, 0f);
    [SerializeField, Min(0.1f)] private float openSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private bool isOpen;

    public bool IsOpen => isOpen;
    public event Action Opened;

    private void Awake()
    {
        if (gateVisual == null) gateVisual = transform;
        closedPosition = gateVisual.localPosition;
        openPosition = closedPosition + openLocalOffset;
    }

    private void Update()
    {
        Vector3 target = isOpen ? openPosition : closedPosition;
        gateVisual.localPosition = Vector3.MoveTowards(
            gateVisual.localPosition, target, openSpeed * Time.deltaTime);
    }

    public void ActivateResonance()
    {
        if (isOpen)
            return;

        isOpen = true;
        Opened?.Invoke();
    }
}
