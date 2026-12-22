using System;

[Serializable]
public sealed class InventoryEntry
{
    public string itemId;
    public int quantity;

    public InventoryEntry()
    {
        itemId = string.Empty;
        quantity = 0;
    }

    public InventoryEntry(string itemId, int quantity)
    {
        this.itemId = itemId;
        this.quantity = quantity;
    }

    public bool HasValidStructure()
    {
        return InventoryIdRules.IsValid(itemId) && quantity > 0;
    }
}
