using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Attach to a transparent UI Image covering the right-side camera-look area.
/// Ensure the Image has Raycast Target enabled.
/// </summary>
public sealed class AriaTouchLookArea : MonoBehaviour, IDragHandler
{
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField] private float dragScale = 1f;

    public void OnDrag(PointerEventData eventData)
    {
        if (playerInput == null)
            return;

        playerInput.AddLookDelta(eventData.delta * dragScale);
    }
}
