using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Queues short, non-blocking notifications when the active level objective changes.
/// Keep this controller on an always-active object outside the toast panel.
/// </summary>
public sealed class QuestNotificationController : MonoBehaviour
{
    [Header("Source")]
    [SerializeField] private LevelFlowController levelFlow;

    [Header("Toast UI")]
    [SerializeField] private GameObject notificationRoot;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Text notificationText;

    [Header("Timing")]
    [SerializeField, Min(0.05f)] private float fadeDuration = 0.2f;
    [SerializeField, Min(0.1f)] private float visibleDuration = 2.4f;
    [SerializeField, Min(0f)] private float queueGap = 0.15f;

    private readonly Queue<string> pendingMessages = new Queue<string>();
    private LevelFlowController.StageState lastKnownState;
    private bool hasKnownState;
    private bool isDisplaying;
    private Coroutine displayRoutine;

    private void Awake()
    {
        if (levelFlow == null)
            levelFlow = FindFirstObjectByType<LevelFlowController>();

        if (notificationRoot != null)
            notificationRoot.SetActive(false);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
    }

    private void OnEnable()
    {
        if (levelFlow != null)
        {
            lastKnownState = levelFlow.CurrentState;
            hasKnownState = true;
            levelFlow.StateChanged += HandleStateChanged;
            levelFlow.StateRestored += HandleStateRestored;
        }
    }

    private void OnDisable()
    {
        if (levelFlow != null)
        {
            levelFlow.StateChanged -= HandleStateChanged;
            levelFlow.StateRestored -= HandleStateRestored;
        }

        if (displayRoutine != null)
        {
            StopCoroutine(displayRoutine);
            displayRoutine = null;
        }

        pendingMessages.Clear();
        isDisplaying = false;
        HideImmediately();
    }

    private void HandleStateRestored(LevelFlowController.StageState restoredState)
    {
        // Loading a save is not a new achievement; synchronize silently.
        lastKnownState = restoredState;
        hasKnownState = true;
    }

    private void HandleStateChanged(LevelFlowController.StageState newState)
    {
        if (!hasKnownState)
        {
            lastKnownState = newState;
            hasKnownState = true;
            return;
        }

        if (newState == lastKnownState)
            return;

        string message = GetTransitionMessage(lastKnownState, newState);
        lastKnownState = newState;

        if (!string.IsNullOrEmpty(message))
            EnqueueNotification(message);
    }

    /// <summary>Allows other gameplay systems to enqueue a short custom message.</summary>
    public void ShowNotification(string message)
    {
        EnqueueNotification(message);
    }

    private void EnqueueNotification(string message)
    {
        if (string.IsNullOrWhiteSpace(message) || notificationRoot == null || notificationText == null)
            return;

        pendingMessages.Enqueue(message.Trim());
        if (!isDisplaying)
            displayRoutine = StartCoroutine(DisplayQueue());
    }

    private IEnumerator DisplayQueue()
    {
        isDisplaying = true;

        while (pendingMessages.Count > 0)
        {
            string message = pendingMessages.Dequeue();
            notificationText.text = message;
            notificationRoot.SetActive(true);

            if (canvasGroup != null)
                canvasGroup.alpha = 0f;

            yield return FadeCanvasGroup(0f, 1f);
            yield return new WaitForSecondsRealtime(visibleDuration);
            yield return FadeCanvasGroup(1f, 0f);

            notificationRoot.SetActive(false);

            if (queueGap > 0f)
                yield return new WaitForSecondsRealtime(queueGap);
        }

        isDisplaying = false;
        displayRoutine = null;
    }

    private IEnumerator FadeCanvasGroup(float from, float to)
    {
        if (canvasGroup == null || fadeDuration <= 0f)
        {
            if (canvasGroup != null)
                canvasGroup.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        canvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / fadeDuration));
            yield return null;
        }

        canvasGroup.alpha = to;
    }

    private void HideImmediately()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (notificationRoot != null)
            notificationRoot.SetActive(false);
    }

    private static string GetTransitionMessage(
        LevelFlowController.StageState previous,
        LevelFlowController.StageState current)
    {
        if (previous == LevelFlowController.StageState.Exploring &&
            current == LevelFlowController.StageState.MechanismActivated)
            return "New objective: Reach the Guardian arena";

        if (previous == LevelFlowController.StageState.MechanismActivated &&
            current == LevelFlowController.StageState.GuardianEncounter)
            return "Encounter started: Ironstone Guardian";

        if (previous == LevelFlowController.StageState.GuardianEncounter &&
            current == LevelFlowController.StageState.GuardianDefeated)
            return "Guardian defeated — reach the ravine exit";

        if (previous == LevelFlowController.StageState.GuardianDefeated &&
            current == LevelFlowController.StageState.GuardianEncounter)
            return "The Guardian has returned to the arena";

        if (current == LevelFlowController.StageState.LevelCompleted)
            return "Mission completed";

        return string.Empty;
    }
}
