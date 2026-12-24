using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows a lightweight world-space marker for the active Echoing Ravine objective.
/// Assign the four destination transforms in the Inspector.
/// </summary>
public sealed class QuestObjectiveMarkerController : MonoBehaviour
{
    [Header("Objective destinations")]
    [SerializeField] private Transform resonanceGateTarget;
    [SerializeField] private Transform guardianArenaTarget;
    [SerializeField] private Transform guardianTarget;
    [SerializeField] private Transform ravineExitTarget;

    [Header("Marker")]
    [SerializeField] private LevelFlowController levelFlow;
    [SerializeField] private GameObject markerRoot;
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 2.2f, 0f);
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Text distanceText;

    private Transform currentTarget;

    private void Awake()
    {
        if (levelFlow == null)
            levelFlow = FindFirstObjectByType<LevelFlowController>();

        if (targetCamera == null)
            targetCamera = Camera.main;
    }

    private void OnEnable()
    {
        if (levelFlow != null)
        {
            levelFlow.StateChanged += HandleStateChanged;
            levelFlow.StateRestored += HandleStateRestored;
            SetObjective(levelFlow.CurrentState);
        }
        else
        {
            SetMarkerVisible(false);
            Debug.LogWarning("[QuestObjectiveMarker] LevelFlowController is not assigned or available.", this);
        }
    }

    private void OnDisable()
    {
        if (levelFlow != null)
        {
            levelFlow.StateChanged -= HandleStateChanged;
            levelFlow.StateRestored -= HandleStateRestored;
        }

        SetMarkerVisible(false);
    }

    private void LateUpdate()
    {
        if (markerRoot == null || !markerRoot.activeSelf || currentTarget == null)
            return;

        Transform markerTransform = markerRoot.transform;
        markerTransform.position = currentTarget.position + worldOffset;

        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null)
        {
            Vector3 toCamera = targetCamera.transform.position - markerTransform.position;
            if (toCamera.sqrMagnitude > 0.0001f)
                markerTransform.rotation = Quaternion.LookRotation(toCamera.normalized, Vector3.up);
        }

        if (distanceText != null && targetCamera != null)
        {
            float distance = Vector3.Distance(targetCamera.transform.position, currentTarget.position);
            distanceText.text = string.Format("Distance: {0:0} m", distance);
        }
    }

    private void HandleStateChanged(LevelFlowController.StageState state)
    {
        SetObjective(state);
    }

    private void HandleStateRestored(LevelFlowController.StageState state)
    {
        SetObjective(state);
    }

    private void SetObjective(LevelFlowController.StageState state)
    {
        switch (state)
        {
            case LevelFlowController.StageState.Exploring:
                currentTarget = resonanceGateTarget;
                break;

            case LevelFlowController.StageState.MechanismActivated:
                currentTarget = guardianArenaTarget;
                break;

            case LevelFlowController.StageState.GuardianEncounter:
                currentTarget = guardianTarget;
                break;

            case LevelFlowController.StageState.GuardianDefeated:
                currentTarget = ravineExitTarget;
                break;

            default:
                currentTarget = null;
                break;
        }

        bool hasTarget = currentTarget != null && state != LevelFlowController.StageState.LevelCompleted;
        SetMarkerVisible(hasTarget);

        if (!hasTarget && distanceText != null)
            distanceText.text = string.Empty;

        if (currentTarget == null && state != LevelFlowController.StageState.LevelCompleted)
            Debug.LogWarning("[QuestObjectiveMarker] The destination for the current objective is not assigned.", this);
    }

    private void SetMarkerVisible(bool visible)
    {
        if (markerRoot != null && markerRoot.activeSelf != visible)
            markerRoot.SetActive(visible);
    }
}
