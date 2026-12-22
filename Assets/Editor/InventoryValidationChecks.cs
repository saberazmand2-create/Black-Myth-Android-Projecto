using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Lightweight editor-side validation checks for the inventory data layer.
/// Run from the Unity menu: Eldara/Inventory/Run Validation Checks.
/// This is not a replacement for Unity Test Framework or device testing.
/// </summary>
public static class InventoryValidationChecks
{
    private static int passed;
    private static readonly List<string> failures = new List<string>();
    private static readonly List<UnityEngine.Object> temporaryObjects = new List<UnityEngine.Object>();

    [MenuItem("Eldara/Inventory/Run Validation Checks")]
    public static void Run()
    {
        passed = 0;
        failures.Clear();
        temporaryObjects.Clear();

        try
        {
            Check("Valid item ID", InventoryIdRules.IsValid("weapon.echo_core"));
            Check("Reject uppercase ID", !InventoryIdRules.IsValid("Weapon.echo_core"));
            Check("Reject repeated separators", !InventoryIdRules.IsValid("weapon..echo"));
            Check("Reject trailing separator", !InventoryIdRules.IsValid("weapon.echo_"));

            ItemDefinition material = CreateDefinition("material.ash", 5, false);
            ItemDefinition questRelic = CreateDefinition("quest.seven_seal", 1, true);
            ItemCatalog catalog = CreateCatalog(material, questRelic);

            InventorySaveData data = new InventorySaveData();
            InventoryService service = new InventoryService(catalog, data);

            Check("Valid catalog", catalog.IsValid);
            Check("Add valid item", service.AddItem("material.ash", 3).Succeeded);
            Check("Quantity after add", service.GetQuantity("material.ash") == 3);

            InventoryOperationResult overflow = service.AddItem("material.ash", 3);
            Check("Reject stack overflow", overflow.Status == InventoryOperationStatus.StackLimitExceeded);
            Check("Overflow leaves quantity unchanged", service.GetQuantity("material.ash") == 3);

            InventoryOperationResult insufficient = service.RemoveItem("material.ash", 4);
            Check("Reject insufficient removal", insufficient.Status == InventoryOperationStatus.InsufficientQuantity);
            Check("Insufficient removal leaves quantity unchanged", service.GetQuantity("material.ash") == 3);

            Check("Add quest-critical item", service.AddItem("quest.seven_seal", 1).Succeeded);
            InventoryOperationResult protectedRemoval = service.RemoveItem("quest.seven_seal", 1);
            Check("Protect quest-critical item", protectedRemoval.Status == InventoryOperationStatus.QuestItemProtected);
            Check("Quest item remains owned", service.GetQuantity("quest.seven_seal") == 1);

            InventoryOperationResult unknown = service.AddItem("material.unknown", 1);
            Check("Reject unknown item", unknown.Status == InventoryOperationStatus.UnknownItem);

            InventorySaveData snapshot = service.GetDataSnapshot();
            snapshot.entries[0].quantity = 99;
            Check("Snapshot is independent", service.GetQuantity("material.ash") == 3);

            Check("Service data validates", service.Validate(out _));

            ItemCatalog duplicateCatalog = CreateCatalog(
                CreateDefinition("material.duplicate", 10, false),
                CreateDefinition("material.duplicate", 10, false));
            Check("Reject duplicate catalog IDs", !duplicateCatalog.IsValid);

            InventoryService noCatalogService = new InventoryService(null, new InventorySaveData());
            Check("Reject operation without catalog",
                noCatalogService.AddItem("material.ash", 1).Status == InventoryOperationStatus.CatalogUnavailable);
        }
        catch (Exception exception)
        {
            failures.Add("Unexpected exception: " + exception);
        }
        finally
        {
            for (int i = 0; i < temporaryObjects.Count; i++)
            {
                if (temporaryObjects[i] != null)
                    UnityEngine.Object.DestroyImmediate(temporaryObjects[i]);
            }
        }

        string summary = "Inventory checks: " + passed + " passed, " + failures.Count + " failed.";
        if (failures.Count == 0)
            Debug.Log("[Eldara] " + summary);
        else
            Debug.LogError("[Eldara] " + summary + Environment.NewLine + string.Join(Environment.NewLine, failures));
    }

    private static ItemDefinition CreateDefinition(string id, int maxStack, bool questCritical)
    {
        ItemDefinition definition = ScriptableObject.CreateInstance<ItemDefinition>();
        temporaryObjects.Add(definition);
        SetField(definition, "itemId", id);
        SetField(definition, "maxStack", maxStack);
        SetField(definition, "isQuestCritical", questCritical);
        return definition;
    }

    private static ItemCatalog CreateCatalog(params ItemDefinition[] definitions)
    {
        ItemCatalog catalog = ScriptableObject.CreateInstance<ItemCatalog>();
        temporaryObjects.Add(catalog);
        SetField(catalog, "items", new List<ItemDefinition>(definitions));
        return catalog;
    }

    private static void SetField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field == null)
            throw new MissingFieldException(target.GetType().Name, fieldName);

        field.SetValue(target, value);
    }

    private static void Check(string name, bool condition)
    {
        if (condition)
        {
            passed++;
            return;
        }

        failures.Add(name);
    }
}
