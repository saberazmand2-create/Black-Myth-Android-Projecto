using System;
using System.Collections.Generic;

/// <summary>Serializable mission and one-time story-event progress.</summary>
[Serializable]
public sealed class StoryProgressData
{
    public List<MissionProgressEntry> missions = new List<MissionProgressEntry>();
    public List<string> handledStoryEventIds = new List<string>();

    public bool TryValidate(out string error)
    {
        error = null;
        if (missions == null || handledStoryEventIds == null)
        {
            error = "Story progress collections are missing.";
            return false;
        }

        HashSet<string> missionIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < missions.Count; i++)
        {
            MissionProgressEntry entry = missions[i];
            if (entry == null || !InventoryIdRules.IsValid(entry.missionId) ||
                entry.status < 0 || entry.status > 3 ||
                (!string.IsNullOrEmpty(entry.objectiveId) && !InventoryIdRules.IsValid(entry.objectiveId)))
            {
                error = "Mission progress is invalid at index " + i + ".";
                return false;
            }

            if (!missionIds.Add(entry.missionId))
            {
                error = "Duplicate mission ID: " + entry.missionId + ".";
                return false;
            }
        }

        HashSet<string> eventIds = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < handledStoryEventIds.Count; i++)
        {
            string eventId = handledStoryEventIds[i];
            if (!InventoryIdRules.IsValid(eventId))
            {
                error = "Story event ID is invalid at index " + i + ".";
                return false;
            }

            if (!eventIds.Add(eventId))
            {
                error = "Duplicate story event ID: " + eventId + ".";
                return false;
            }
        }

        return true;
    }

    public StoryProgressData CreateSnapshot()
    {
        StoryProgressData snapshot = new StoryProgressData();
        if (missions != null)
        {
            for (int i = 0; i < missions.Count; i++)
            {
                MissionProgressEntry entry = missions[i];
                if (entry != null)
                    snapshot.missions.Add(new MissionProgressEntry(
                        entry.missionId, entry.status, entry.objectiveId));
            }
        }

        if (handledStoryEventIds != null)
            snapshot.handledStoryEventIds.AddRange(handledStoryEventIds);

        return snapshot;
    }
}

[Serializable]
public sealed class MissionProgressEntry
{
    // 0 = NotStarted, 1 = Active, 2 = Completed, 3 = Failed.
    public string missionId;
    public int status;
    public string objectiveId;

    public MissionProgressEntry()
    {
        missionId = string.Empty;
        status = 0;
        objectiveId = string.Empty;
    }

    public MissionProgressEntry(string missionId, int status, string objectiveId)
    {
        this.missionId = missionId;
        this.status = status;
        this.objectiveId = objectiveId ?? string.Empty;
    }
}
