using UnityEngine;

/// <summary>
/// Simple proximity-operated door for the first playable prototype.
/// The door moves its own transform toward a local-space open offset.
/// </summary>
public sealed class WorldDoorInteractable : MonoBehaviour, IPlayerInteractable
{
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 2.5f, 0f);
    [SerializeField, Min(0.1f)] private float moveSpeed = 2f;
    [SerializeField] private string openPrompt = "Open door";
    [SerializeField] private string closePrompt = "Close door";

    private Vector3 closedLocalPosition;
    private Vector3 targetLocalPosition;
    private bool isOpen;

    public string InteractionPrompt => isOpen ? closePrompt : openPrompt;

    private void Awake()
    {
        closedLocalPosition = transform.localPosition;
        targetLocalPosition = closedLocalPosition;
    }

    private void Update()
    {
        transform.localPosition = Vector3.MoveTowards(
            transform.localPosition,
            targetLocalPosition,
            moveSpeed * Time.deltaTime);
    }

    public bool CanInteract(Transform interactor)
    {
        return true;
    }

    public void Interact(Transform interactor)
    {
        isOpen = !isOpen;
        targetLocalPosition = isOpen
            ? closedLocalPosition + openLocalOffset
            : closedLocalPosition;
    }
}
