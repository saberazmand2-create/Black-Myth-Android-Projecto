using UnityEngine;

public enum InventoryItemCategory
{
    Weapon = 0,
    Material = 1,
    Relic = 2,
    Consumable = 3,
    Quest = 4
}

public enum InventoryItemRarity
{
    Common = 0,
    Uncommon = 1,
    Rare = 2,
    Epic = 3,
    Legendary = 4,
    Mythic = 5
}

/// <summary>
/// Static item metadata. Player-owned quantities belong in InventorySaveData,
/// not in this asset.
/// </summary>
[CreateAssetMenu(
    fileName = "ItemDefinition",
    menuName = "Eldara/Inventory/Item Definition")]
public sealed class ItemDefinition : ScriptableObject
{
    [Header("Stable identity")]
    [SerializeField] private string itemId;

    [Header("Presentation keys")]
    [SerializeField] private string displayNameKey;
    [SerializeField, TextArea] private string descriptionKey;
    [SerializeField] private Sprite icon;

    [Header("Classification")]
    [SerializeField] private InventoryItemCategory category;
    [SerializeField] private InventoryItemRarity rarity;

    [Header("Stack rules")]
    [SerializeField, Min(1)] private int maxStack = 99;
    [SerializeField] private bool isQuestCritical;
    [SerializeField, Min(1)] private int definitionVersion = 1;

    public string ItemId => itemId;
    public string DisplayNameKey => displayNameKey;
    public string DescriptionKey => descriptionKey;
    public Sprite Icon => icon;
    public InventoryItemCategory Category => category;
    public InventoryItemRarity Rarity => rarity;
    public int MaxStack => Mathf.Max(1, maxStack);
    public bool IsQuestCritical => isQuestCritical;
    public int DefinitionVersion => Mathf.Max(1, definitionVersion);

    public bool HasValidIdentity => InventoryIdRules.IsValid(itemId);

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!string.IsNullOrEmpty(itemId) && !InventoryIdRules.IsValid(itemId))
            Debug.LogWarning("ItemDefinition has an invalid itemId: " + itemId, this);

        if (maxStack < 1)
            maxStack = 1;

        if (definitionVersion < 1)
            definitionVersion = 1;
    }
#endif
}
