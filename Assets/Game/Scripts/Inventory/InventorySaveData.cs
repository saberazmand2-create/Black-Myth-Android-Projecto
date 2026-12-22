using System;
using System.Collections.Generic;

[Serializable]
public sealed class InventorySaveData
{
    public List<InventoryEntry> entries = new List<InventoryEntry>();

    /// <summary>
    /// Checks serialized structure without deleting or rewriting unknown item IDs.
    /// Catalog-aware checks belong to InventoryService when the item catalog exists.
    /// </summary>
    public bool TryValidateStructure(out string error)
    {
        error = null;

        if (entries == null)
        {
            error = "Inventory entries list is missing.";
            return false;
        }

        HashSet<string> seenIds = new HashSet<string>(StringComparer.Ordinal);

        for (int i = 0; i < entries.Count; i++)
        {
            InventoryEntry entry = entries[i];

            if (entry == null)
            {
                error = "Inventory contains a null entry at index " + i + ".";
                return false;
            }

            if (!InventoryIdRules.IsValid(entry.itemId))
            {
                error = "Inventory contains an invalid item ID at index " + i + ".";
                return false;
            }

            if (entry.quantity <= 0)
            {
                error = "Inventory quantity must be positive for item " + entry.itemId + ".";
                return false;
            }

            if (!seenIds.Add(entry.itemId))
            {
                error = "Inventory contains a duplicate item ID: " + entry.itemId + ".";
                return false;
            }
        }

        return true;
    }
}
