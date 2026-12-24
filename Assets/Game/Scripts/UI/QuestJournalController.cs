using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Renders saved mission and one-time story-event progress into an assigned Unity UI Text.
/// Place this controller outside the optional journal panel so its toggle remains available.
/// </summary>
public sealed class QuestJournalController : MonoBehaviour
{
    [Header("Data sources")]
    [SerializeField] private LocalSaveService saveService;
    [SerializeField] private LevelFlowController levelFlow;

    [Header("UI references")]
    [SerializeField] private GameObject journalPanel;
    [SerializeField] private Text journalText;

    private void Awake()
    {
        if (saveService == null)
            saveService = FindFirstObjectByType<LocalSaveService>();

        if (levelFlow == null)
            levelFlow = FindFirstObjectByType<LevelFlowController>();
    }

    private void OnEnable()
    {
        if (saveService != null)
        {
            saveService.StoryStateLoaded += RefreshJournal;
            saveService.StoryProgressChanged += RefreshJournal;
        }

        if (levelFlow != null)
            levelFlow.StateChanged += HandleLevelStateChanged;

        RefreshJournal();
    }

    private void OnDisable()
    {
        if (saveService != null)
        {
            saveService.StoryStateLoaded -= RefreshJournal;
            saveService.StoryProgressChanged -= RefreshJournal;
        }

        if (levelFlow != null)
            levelFlow.StateChanged -= HandleLevelStateChanged;
    }

    /// <summary>Can be connected to a Unity Button OnClick event.</summary>
    public void ToggleJournal()
    {
        if (journalPanel == null)
            return;

        bool show = !journalPanel.activeSelf;
        journalPanel.SetActive(show);
        if (show)
            RefreshJournal();
    }

    public void ShowJournal()
    {
        if (journalPanel == null)
            return;

        journalPanel.SetActive(true);
        RefreshJournal();
    }

    public void HideJournal()
    {
        if (journalPanel != null)
            journalPanel.SetActive(false);
    }

    /// <summary>Rebuilds the journal from defensive snapshots in LocalSaveService.</summary>
    public void RefreshJournal()
    {
        if (journalText == null)
            return;

        if (saveService == null)
        {
            journalText.text = "Quest journal is unavailable. Check the LocalSaveService reference.";
            return;
        }

        MissionProgressEntry[] missions = saveService.GetMissionProgressSnapshot();
        string[] storyEvents = saveService.GetHandledStoryEventSnapshot();
        StringBuilder builder = new StringBuilder(512);

        builder.AppendLine("QUEST JOURNAL");
        builder.AppendLine("====================");
        builder.AppendLine();

        if (missions.Length == 0)
        {
            builder.AppendLine("No missions have been recorded yet.");
        }
        else
        {
            int completedCount = 0;
            int activeCount = 0;

            for (int i = 0; i < missions.Length; i++)
            {
                MissionProgressEntry mission = missions[i];
                if (mission.status == (int)MissionProgressStatus.Completed)
                    completedCount++;
                else if (mission.status == (int)MissionProgressStatus.Active)
                    activeCount++;
            }

            builder.Append("Completed missions: ");
            builder.Append(completedCount);
            builder.Append(" of ");
            builder.AppendLine(missions.Length.ToString());
            builder.Append("Active missions: ");
            builder.AppendLine(activeCount.ToString());
            builder.AppendLine();

            for (int i = 0; i < missions.Length; i++)
            {
                MissionProgressEntry mission = missions[i];
                builder.AppendLine(GetMissionTitle(mission.missionId));
                builder.Append("Status: ");
                builder.AppendLine(GetStatusLabel(mission.status));

                if (!string.IsNullOrEmpty(mission.objectiveId))
                {
                    builder.Append("Current objective: ");
                    builder.AppendLine(GetObjectiveLabel(mission.objectiveId));
                }

                builder.AppendLine("--------------------");
            }
        }

        builder.AppendLine();
        builder.Append("Recorded story events: ");
        builder.AppendLine(storyEvents.Length.ToString());

        if (storyEvents.Length > 0)
        {
            for (int i = 0; i < storyEvents.Length; i++)
                builder.Append("• ").AppendLine(GetStoryEventLabel(storyEvents[i]));
        }

        journalText.text = builder.ToString();
    }

    private void HandleLevelStateChanged(LevelFlowController.StageState state)
    {
        RefreshJournal();
    }

    private static string GetMissionTitle(string missionId)
    {
        if (missionId == "level_01_echoing_ravine.main")
            return "Echoing Ravine — Main Mission";

        return missionId.Replace('_', ' ');
    }

    private static string GetStatusLabel(int status)
    {
        switch (status)
        {
            case (int)MissionProgressStatus.NotStarted:
                return "Not Started";
            case (int)MissionProgressStatus.Active:
                return "Active";
            case (int)MissionProgressStatus.Completed:
                return "Completed";
            case (int)MissionProgressStatus.Failed:
                return "Failed";
            default:
                return "Unknown Status";
        }
    }

    private static string GetObjectiveLabel(string objectiveId)
    {
        switch (objectiveId)
        {
            case "activate_resonance_gate":
                return "Activate the crystal mechanism";
            case "reach_guardian_arena":
                return "Reach the Guardian arena";
            case "defeat_ironstone_guardian":
                return "Defeat the Ironstone Guardian";
            case "reach_ravine_exit":
                return "Reach the ravine exit";
            default:
                return objectiveId.Replace('_', ' ');
        }
    }

    private static string GetStoryEventLabel(string eventId)
    {
        switch (eventId)
        {
            case "level_01_echoing_ravine.event.mechanism_opened":
                return "The ravine mechanism was activated";
            case "level_01_echoing_ravine.event.guardian_defeated":
                return "The ravine Guardian was defeated";
            case "level_01_echoing_ravine.event.level_completed":
                return "Echoing Ravine was completed";
            default:
                return eventId.Replace('_', ' ');
        }
    }
}
