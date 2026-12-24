using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays the current first-level objective using standard Unity UI Text.
/// Updates only when the level flow state changes.
/// </summary>
public sealed class LevelObjectiveHUD : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private LevelFlowController levelFlow;

    [Header("UI")]
    [SerializeField] private Text objectiveText;
    [SerializeField] private GameObject completionRoot;
    [SerializeField] private Text completionText;

    private void Awake()
    {
        if (levelFlow == null)
            levelFlow = FindFirstObjectByType<LevelFlowController>();
    }

    private void OnEnable()
    {
        if (levelFlow != null)
            levelFlow.StateChanged += HandleStateChanged;

        Refresh(levelFlow != null
            ? levelFlow.CurrentState
            : LevelFlowController.StageState.Exploring);
    }

    private void OnDisable()
    {
        if (levelFlow != null)
            levelFlow.StateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(LevelFlowController.StageState state)
    {
        Refresh(state);
    }

    private void Refresh(LevelFlowController.StageState state)
    {
        bool completed = state == LevelFlowController.StageState.LevelCompleted;

        if (objectiveText != null)
            objectiveText.text = GetObjectiveText(state);

        if (completionRoot != null)
            completionRoot.SetActive(completed);

        if (completionText != null && completed)
            completionText.text = "Level Completed";
    }

    private static string GetObjectiveText(LevelFlowController.StageState state)
    {
        switch (state)
        {
            case LevelFlowController.StageState.Exploring:
                return "Objective: Activate the crystal mechanism";

            case LevelFlowController.StageState.MechanismActivated:
                return "Objective: Reach the Guardian arena";

            case LevelFlowController.StageState.GuardianEncounter:
                return "Objective: Defeat the Ironstone Guardian";

            case LevelFlowController.StageState.GuardianDefeated:
                return "Objective: Reach the ravine exit";

            case LevelFlowController.StageState.LevelCompleted:
                return "All objectives completed";

            default:
                return string.Empty;
        }
    }
}
