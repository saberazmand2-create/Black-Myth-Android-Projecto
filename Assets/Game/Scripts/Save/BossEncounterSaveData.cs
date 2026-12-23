using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Serializable snapshots for boss encounters that can be resumed.</summary>
[Serializable]
public sealed class BossEncounterSaveData
{
    public List<BossEncounterEntry> encounters = new List<BossEncounterEntry>();

    public bool TryValidate(out string error)
    {
        error = null;
        if (encounters == null)
        {
            error = "Boss encounter list is missing.";
            return false;
        }

        HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < encounters.Count; i++)
        {
            BossEncounterEntry entry = encounters[i];
            if (entry == null || !InventoryIdRules.IsValid(entry.id) ||
                !IsFinite(entry.health) || !IsFinite(entry.poise) ||
                !IsFinite(entry.phase) || entry.health < 0f ||
                entry.poise < 0f || entry.phase < 1 || entry.phase > 3)
            {
                error = "Boss encounter data is invalid at index " + i + ".";
                return false;
            }

            if (!seen.Add(entry.id))
            {
                error = "Duplicate boss encounter ID: " + entry.id + ".";
                return false;
            }
        }

        return true;
    }

    public BossEncounterSaveData CreateSnapshot()
    {
        BossEncounterSaveData snapshot = new BossEncounterSaveData();
        if (encounters == null)
            return snapshot;

        for (int i = 0; i < encounters.Count; i++)
        {
            BossEncounterEntry entry = encounters[i];
            if (entry != null)
                snapshot.encounters.Add(new BossEncounterEntry(
                    entry.id, entry.health, entry.poise, entry.phase, entry.poiseBroken));
        }
        return snapshot;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }
}

[Serializable]
public sealed class BossEncounterEntry
{
    public string id;
    public float health;
    public float poise;
    public int phase;
    public bool poiseBroken;

    public BossEncounterEntry(string id, float health, float poise, int phase, bool poiseBroken)
    {
        this.id = id;
        this.health = health;
        this.poise = poise;
        this.phase = phase;
        this.poiseBroken = poiseBroken;
    }
}
