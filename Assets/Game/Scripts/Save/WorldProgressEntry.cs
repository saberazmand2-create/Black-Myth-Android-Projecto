using System;

[Serializable]
public sealed class WorldProgressEntry
{
    public string id;
    public bool isActive;

    public WorldProgressEntry()
    {
        id = string.Empty;
        isActive = false;
    }

    public WorldProgressEntry(string id, bool isActive)
    {
        this.id = id;
        this.isActive = isActive;
    }
}