using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Runtime inventory operations. Persistence is deliberately handled by a
/// later integration stage; this service operates on the supplied data object.
/// </summary>
public sealed class InventoryService
{
    public event Action InventoryChanged;
    public event Action<string, int> ItemAdded;
    public event Action<string, int> ItemRemoved;

    private readonly ItemCatalog catalog;
    private readonly InventorySaveData data;

    public InventoryService(ItemCatalog catalog, InventorySaveData data)
    {
        this.catalog = catalog;
        this.data = data ?? new InventorySaveData();

        if (this.data.entries == null)
            this.data.entries = new List<InventoryEntry>();
    }

    public int GetQuantity(string itemId)
    {
        if (!TryResolve(itemId, out _))
            return 0;

        InventoryEntry entry = FindEntry(itemId);
        return entry != null ? entry.quantity : 0;
    }

    public bool HasItem(string itemId, int quantity)
    {
        return quantity > 0 && GetQuantity(itemId) >= quantity;
    }

    public InventoryOperationResult AddItem(string itemId, int quantity)
    {
        if (quantity <= 0 || !InventoryIdRules.IsValid(itemId))
            return Result(InventoryOperationStatus.InvalidRequest, itemId, 0);

        if (!TryResolve(itemId, out ItemDefinition definition))
            return Result(catalog == null || !catalog.IsValid
                ? InventoryOperationStatus.CatalogUnavailable
                : InventoryOperationStatus.UnknownItem, itemId, 0);

        InventoryEntry entry = FindEntry(itemId);
        int current = entry != null ? entry.quantity : 0;

        if (quantity > definition.MaxStack - current)
            return Result(InventoryOperationStatus.StackLimitExceeded, itemId, current);

        if (entry == null)
        {
            entry = new InventoryEntry(itemId, quantity);
            data.entries.Add(entry);
        }
        else
        {
            entry.quantity += quantity;
        }

        InventoryChanged?.Invoke();
        ItemAdded?.Invoke(itemId, quantity);
        return new InventoryOperationResult(InventoryOperationStatus.Success, itemId, quantity, entry.quantity);
    }

    public InventoryOperationResult RemoveItem(string itemId, int quantity)
    {
        if (quantity <= 0 || !InventoryIdRules.IsValid(itemId))
            return Result(InventoryOperationStatus.InvalidRequest, itemId, 0);

        if (!TryResolve(itemId, out ItemDefinition definition))
            return Result(catalog == null || !catalog.IsValid
                ? InventoryOperationStatus.CatalogUnavailable
                : InventoryOperationStatus.UnknownItem, itemId, 0);

        InventoryEntry entry = FindEntry(itemId);
        if (entry == null)
            return Result(InventoryOperationStatus.ItemNotOwned, itemId, 0);

        if (quantity > entry.quantity)
            return Result(InventoryOperationStatus.InsufficientQuantity, itemId, entry.quantity);

        if (definition.IsQuestCritical)
            return Result(InventoryOperationStatus.QuestItemProtected, itemId, entry.quantity);

        entry.quantity -= quantity;
        int remaining = entry.quantity;

        if (remaining == 0)
            data.entries.Remove(entry);

        InventoryChanged?.Invoke();
        ItemRemoved?.Invoke(itemId, quantity);
        return new InventoryOperationResult(InventoryOperationStatus.Success, itemId, quantity, remaining);
    }

    public InventorySaveData GetDataSnapshot()
    {
        InventorySaveData snapshot = new InventorySaveData();

        for (int i = 0; i < data.entries.Count; i++)
        {
            InventoryEntry entry = data.entries[i];
            if (entry != null)
                snapshot.entries.Add(new InventoryEntry(entry.itemId, entry.quantity));
        }

        return snapshot;
    }

    public bool Validate(out string error)
    {
        error = null;

        if (catalog == null || !catalog.IsValid)
        {
            error = catalog != null ? catalog.ValidationError : "Item catalog is not assigned.";
            return false;
        }

        if (!data.TryValidateStructure(out error))
            return false;

        for (int i = 0; i < data.entries.Count; i++)
        {
            InventoryEntry entry = data.entries[i];

            if (!catalog.TryGet(entry.itemId, out ItemDefinition definition))
            {
                error = "Inventory references an unknown item: " + entry.itemId + ".";
                return false;
            }

            if (entry.quantity > definition.MaxStack)
            {
                error = "Inventory stack exceeds its limit: " + entry.itemId + ".";
                return false;
            }
        }

        return true;
    }

    private bool TryResolve(string itemId, out ItemDefinition definition)
    {
        definition = null;
        return catalog != null && catalog.TryGet(itemId, out definition);
    }

    private InventoryEntry FindEntry(string itemId)
    {
        for (int i = 0; i < data.entries.Count; i++)
        {
            InventoryEntry entry = data.entries[i];
            if (entry != null && string.Equals(entry.itemId, itemId, StringComparison.Ordinal))
                return entry;
        }

        return null;
    }

    private InventoryOperationResult Result(
        InventoryOperationStatus status,
        string itemId,
        int currentQuantity)
    {
        return new InventoryOperationResult(status, itemId, 0, currentQuantity);
    }
}
