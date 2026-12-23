using UnityEngine;

/// <summary>
/// Proximity-operated door with optional persistent open/closed state.
/// Every persistent door must use a unique stable world flag ID.
/// </summary>
public sealed class WorldDoorInteractable : MonoBehaviour, IPlayerInteractable
{
    [Header("Door movement")]
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 2.5f, 0f);
    [SerializeField, Min(0.1f)] private float moveSpeed = 2f;
    [SerializeField] private string openPrompt = "Open door";
    [SerializeField] private string closePrompt = "Close door";

    [Header("Persistence (optional)")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private string worldFlagId = "";

    private Vector3 closedLocalPosition;
    private Vector3 targetLocalPosition;
    private bool isOpen;

    private bool PersistenceConfigured => !string.IsNullOrWhiteSpace(worldFlagId);

    public string InteractionPrompt => isOpen ? closePrompt : openPrompt;

    private void Awake()
    {
        closedLocalPosition = transform.localPosition;
        targetLocalPosition = closedLocalPosition;

        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();
    }

    private void OnEnable()
    {
        if (saveService != null)
        {
            saveService.WorldStateLoaded += ApplySavedState;
            ApplySavedState();
        }
    }

    private void OnDisable()
    {
        if (saveService != null)
            saveService.WorldStateLoaded -= ApplySavedState;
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
        return !PersistenceConfigured || saveService != null;
    }

    public void Interact(Transform interactor)
    {
        if (!CanInteract(interactor))
            return;

        bool nextOpenState = !isOpen;
        if (PersistenceConfigured &&
            !saveService.SetWorldFlag(worldFlagId, nextOpenState))
        {
            Debug.LogWarning("WorldDoorInteractable: Door state was not changed because it could not be saved.", this);
            return;
        }

        ApplyOpenState(nextOpenState);
    }

    private void ApplySavedState()
    {
        if (saveService == null || !PersistenceConfigured)
            return;

        ApplyOpenState(saveService.GetWorldFlag(worldFlagId));
    }

    private void ApplyOpenState(bool open)
    {
        isOpen = open;
        targetLocalPosition = isOpen
            ? closedLocalPosition + openLocalOffset
            : closedLocalPosition;
    }
}
