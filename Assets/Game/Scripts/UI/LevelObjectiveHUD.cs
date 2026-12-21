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
            completionText.text = "مرحله تکمیل شد";
    }

    private static string GetObjectiveText(LevelFlowController.StageState state)
    {
        switch (state)
        {
            case LevelFlowController.StageState.Exploring:
                return "هدف: مکانیزم کریستالی را فعال کن";

            case LevelFlowController.StageState.MechanismActivated:
                return "هدف: به میدان نگهبان برو";

            case LevelFlowController.StageState.GuardianEncounter:
                return "هدف: نگهبان سنگی را شکست بده";

            case LevelFlowController.StageState.GuardianDefeated:
                return "هدف: به خروجی دره برس";

            case LevelFlowController.StageState.LevelCompleted:
                return "همه اهداف انجام شدند";

            default:
                return string.Empty;
        }
    }
}
