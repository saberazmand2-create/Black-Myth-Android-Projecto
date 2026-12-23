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
            journalText.text = "دفتر مأموریت در دسترس نیست. اتصال LocalSaveService را بررسی کن.";
            return;
        }

        MissionProgressEntry[] missions = saveService.GetMissionProgressSnapshot();
        string[] storyEvents = saveService.GetHandledStoryEventSnapshot();
        StringBuilder builder = new StringBuilder(512);

        builder.AppendLine("دفتر مأموریت‌ها");
        builder.AppendLine("====================");
        builder.AppendLine();

        if (missions.Length == 0)
        {
            builder.AppendLine("هنوز مأموریتی در دفتر ثبت نشده است.");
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

            builder.Append("مأموریت‌های تکمیل‌شده: ");
            builder.Append(completedCount);
            builder.Append(" از ");
            builder.AppendLine(missions.Length.ToString());
            builder.Append("مأموریت‌های فعال: ");
            builder.AppendLine(activeCount.ToString());
            builder.AppendLine();

            for (int i = 0; i < missions.Length; i++)
            {
                MissionProgressEntry mission = missions[i];
                builder.AppendLine(GetMissionTitle(mission.missionId));
                builder.Append("وضعیت: ");
                builder.AppendLine(GetStatusLabel(mission.status));

                if (!string.IsNullOrEmpty(mission.objectiveId))
                {
                    builder.Append("هدف فعلی: ");
                    builder.AppendLine(GetObjectiveLabel(mission.objectiveId));
                }

                builder.AppendLine("--------------------");
            }
        }

        builder.AppendLine();
        builder.Append("رویدادهای داستانی ثبت‌شده: ");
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
            return "دره پژواک — مأموریت اصلی";

        return missionId.Replace('_', ' ');
    }

    private static string GetStatusLabel(int status)
    {
        switch (status)
        {
            case (int)MissionProgressStatus.NotStarted:
                return "شروع‌نشده";
            case (int)MissionProgressStatus.Active:
                return "در حال انجام";
            case (int)MissionProgressStatus.Completed:
                return "تکمیل‌شده";
            case (int)MissionProgressStatus.Failed:
                return "ناموفق";
            default:
                return "وضعیت ناشناخته";
        }
    }

    private static string GetObjectiveLabel(string objectiveId)
    {
        switch (objectiveId)
        {
            case "activate_resonance_gate":
                return "مکانیزم کریستالی را فعال کن";
            case "reach_guardian_arena":
                return "به میدان نگهبان برو";
            case "defeat_ironstone_guardian":
                return "نگهبان سنگی را شکست بده";
            case "reach_ravine_exit":
                return "به خروجی دره برس";
            default:
                return objectiveId.Replace('_', ' ');
        }
    }

    private static string GetStoryEventLabel(string eventId)
    {
        switch (eventId)
        {
            case "level_01_echoing_ravine.event.mechanism_opened":
                return "مکانیزم دره فعال شد";
            case "level_01_echoing_ravine.event.guardian_defeated":
                return "نگهبان دره شکست خورد";
            case "level_01_echoing_ravine.event.level_completed":
                return "مرحله دره پژواک تکمیل شد";
            default:
                return eventId.Replace('_', ' ');
        }
    }
}
