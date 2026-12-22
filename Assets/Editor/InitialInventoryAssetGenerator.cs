using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates the first safe, non-combat inventory data assets for Eldara.
/// Existing assets are reused and the catalog is never overwritten.
/// Run from: Eldara > Inventory > Create Initial Data Assets.
/// </summary>
public static class InitialInventoryAssetGenerator
{
    private const string FolderPath = "Assets/Game/Data/Inventory";
    private const string CatalogPath = FolderPath + "/EldaraItemCatalog.asset";

    private sealed class ItemSpec
    {
        public readonly string FileName;
        public readonly string Id;
        public readonly string NameKey;
        public readonly string DescriptionKey;
        public readonly int Category;
        public readonly int Rarity;
        public readonly int MaxStack;
        public readonly bool QuestCritical;

        public ItemSpec(string fileName, string id, string nameKey, string descriptionKey,
            int category, int rarity, int maxStack, bool questCritical)
        {
            FileName = fileName;
            Id = id;
            NameKey = nameKey;
            DescriptionKey = descriptionKey;
            Category = category;
            Rarity = rarity;
            MaxStack = maxStack;
            QuestCritical = questCritical;
        }
    }

    private static readonly ItemSpec[] InitialItems =
    {
        new ItemSpec("EchoShard", "material.echo_shard",
            "item.material.echo_shard.name", "item.material.echo_shard.description",
            1, 1, 99, false),
        new ItemSpec("AncientFiber", "material.ancient_fiber",
            "item.material.ancient_fiber.name", "item.material.ancient_fiber.description",
            1, 0, 50, false),
        new ItemSpec("SilentCrest", "relic.silent_crest",
            "item.relic.silent_crest.name", "item.relic.silent_crest.description",
            2, 3, 1, false),
        new ItemSpec("FirstResonanceSeal", "quest.first_resonance_seal",
            "item.quest.first_resonance_seal.name", "item.quest.first_resonance_seal.description",
            4, 2, 1, true)
    };

    [MenuItem("Eldara/Inventory/Create Initial Data Assets")]
    public static void CreateInitialDataAssets()
    {
        if (AssetDatabase.LoadAssetAtPath<ItemCatalog>(CatalogPath) != null)
        {
            Debug.LogError("[Eldara] Catalog already exists. No files were changed: " + CatalogPath);
            return;
        }

        EnsureFolder("Assets/Game");
        EnsureFolder("Assets/Game/Data");
        EnsureFolder(FolderPath);

        List<ItemDefinition> definitions = new List<ItemDefinition>();

        for (int i = 0; i < InitialItems.Length; i++)
        {
            ItemDefinition definition = GetOrCreateDefinition(InitialItems[i]);
            if (definition == null)
            {
                Debug.LogError("[Eldara] Could not create or load item: " + InitialItems[i].Id);
                return;
            }

            definitions.Add(definition);
        }

        ItemCatalog catalog = ScriptableObject.CreateInstance<ItemCatalog>();
        AssetDatabase.CreateAsset(catalog, CatalogPath);

        SerializedObject serializedCatalog = new SerializedObject(catalog);
        SerializedProperty itemList = serializedCatalog.FindProperty("items");
        itemList.arraySize = definitions.Count;

        for (int i = 0; i < definitions.Count; i++)
            itemList.GetArrayElementAtIndex(i).objectReferenceValue = definitions[i];

        serializedCatalog.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (catalog.IsValid)
            Debug.Log("[Eldara] Created initial inventory data: " +
                definitions.Count + " item definitions and one valid catalog at " + CatalogPath);
        else
            Debug.LogError("[Eldara] Catalog was created but validation failed: " + catalog.ValidationError);
    }

    private static ItemDefinition GetOrCreateDefinition(ItemSpec spec)
    {
        string assetPath = FolderPath + "/" + spec.FileName + ".asset";
        ItemDefinition existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(assetPath);
        if (existing != null)
        {
            if (existing.ItemId != spec.Id)
            {
                Debug.LogError("[Eldara] Existing asset has an unexpected ID at " + assetPath +
                    ". Expected " + spec.Id + " but found " + existing.ItemId + ".");
                return null;
            }

            return existing;
        }

        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
        SerializedObject serializedDefinition = new SerializedObject(definition);

        serializedDefinition.FindProperty("itemId").stringValue = spec.Id;
        serializedDefinition.FindProperty("displayNameKey").stringValue = spec.NameKey;
        serializedDefinition.FindProperty("descriptionKey").stringValue = spec.DescriptionKey;
        serializedDefinition.FindProperty("category").enumValueIndex = spec.Category;
        serializedDefinition.FindProperty("rarity").enumValueIndex = spec.Rarity;
        serializedDefinition.FindProperty("maxStack").intValue = spec.MaxStack;
        serializedDefinition.FindProperty("isQuestCritical").boolValue = spec.QuestCritical;
        serializedDefinition.FindProperty("definitionVersion").intValue = 1;

        serializedDefinition.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(definition, assetPath);
        return definition;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        int separator = path.LastIndexOf('/');
        string parent = path.Substring(0, separator);
        string folderName = path.Substring(separator + 1);

        if (!AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);

        AssetDatabase.CreateFolder(parent, folderName);
    }
}
