using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Central lookup for static item definitions. Duplicate or invalid IDs
/// are rejected during catalog validation.
/// </summary>
[CreateAssetMenu(
    fileName = "ItemCatalog",
    menuName = "Eldara/Inventory/Item Catalog")]
public sealed class ItemCatalog : ScriptableObject
{
    [SerializeField] private List<ItemDefinition> items = new List<ItemDefinition>();

    private Dictionary<string, ItemDefinition> lookup;
    private bool isValid;
    private string validationError;

    public bool IsValid
    {
        get
        {
            EnsureBuilt();
            return isValid;
        }
    }

    public string ValidationError
    {
        get
        {
            EnsureBuilt();
            return validationError;
        }
    }

    public bool TryGet(string itemId, out ItemDefinition definition)
    {
        EnsureBuilt();
        definition = null;

        if (!isValid || !InventoryIdRules.IsValid(itemId))
            return false;

        return lookup.TryGetValue(itemId, out definition);
    }

    public IReadOnlyList<ItemDefinition> GetAll()
    {
        return items;
    }

    private void EnsureBuilt()
    {
        if (lookup != null)
            return;

        lookup = new Dictionary<string, ItemDefinition>();
        isValid = true;
        validationError = null;

        if (items == null)
        {
            SetInvalid("Item catalog list is missing.");
            return;
        }

        for (int i = 0; i < items.Count; i++)
        {
            ItemDefinition item = items[i];

            if (item == null)
            {
                SetInvalid("Item catalog contains a null definition at index " + i + ".");
                return;
            }

            if (!item.HasValidIdentity)
            {
                SetInvalid("Item definition has an invalid ID at index " + i + ".");
                return;
            }

            if (lookup.ContainsKey(item.ItemId))
            {
                SetInvalid("Duplicate item ID in catalog: " + item.ItemId + ".");
                return;
            }

            lookup.Add(item.ItemId, item);
        }
    }

    private void SetInvalid(string message)
    {
        isValid = false;
        validationError = message;
        lookup.Clear();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        lookup = null;
    }
#endif
}
