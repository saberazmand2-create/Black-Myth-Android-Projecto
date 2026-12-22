public enum InventoryOperationStatus
{
    Success = 0,
    InvalidRequest = 1,
    CatalogUnavailable = 2,
    UnknownItem = 3,
    StackLimitExceeded = 4,
    ItemNotOwned = 5,
    InsufficientQuantity = 6,
    QuestItemProtected = 7
}

public struct InventoryOperationResult
{
    public InventoryOperationStatus Status { get; }
    public string ItemId { get; }
    public int QuantityChanged { get; }
    public int CurrentQuantity { get; }

    public bool Succeeded => Status == InventoryOperationStatus.Success;

    public InventoryOperationResult(
        InventoryOperationStatus status,
        string itemId,
        int quantityChanged,
        int currentQuantity)
    {
        Status = status;
        ItemId = itemId;
        QuantityChanged = quantityChanged;
        CurrentQuantity = currentQuantity;
    }
}
