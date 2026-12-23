using System;
using System.Collections.Generic;

[Serializable]
public sealed class WorldProgressData
{
    public List<WorldProgressEntry> flags = new List<WorldProgressEntry>();

    public bool TryValidate(out string error)
    {
        error = null;
        if (flags == null)
        {
            error = "World progress flags list is missing.";
            return false;
        }

        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < flags.Count; i++)
        {
            WorldProgressEntry entry = flags[i];
            if (entry == null || !InventoryIdRules.IsValid(entry.id))
            {
                error = "World progress contains an invalid entry at index " + i + ".";
                return false;
            }

            if (!seen.Add(entry.id))
            {
                error = "World progress contains a duplicate ID: " + entry.id + ".";
                return false;
            }
        }

        return true;
    }

    public WorldProgressData CreateSnapshot()
    {
        WorldProgressData snapshot = new WorldProgressData();
        if (flags == null)
            return snapshot;

        for (int i = 0; i < flags.Count; i++)
        {
            WorldProgressEntry entry = flags[i];
            if (entry != null)
                snapshot.flags.Add(new WorldProgressEntry(entry.id, entry.isActive));
        }

        return snapshot;
    }
}