using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Displays a screen-space marker, health bar and distance for the locked enemy.
/// Uses built-in Unity UI components; no TextMeshPro dependency.
/// </summary>
public sealed class AriaTargetLockHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AriaTargetLockController targetLock;
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private Canvas hudCanvas;

    [Header("Marker UI")]
    [SerializeField] private RectTransform marker;
    [SerializeField] private Slider enemyHealthSlider;
    [SerializeField] private Text distanceLabel;

    [Header("Position")]
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.8f, 0f);
    [SerializeField, Min(0f)] private float screenEdgePadding = 48f;

    private RectTransform canvasRect;
    private float lastDisplayedHealth = float.NaN;
    private float lastDisplayedMaxHealth = float.NaN;
    private int lastDisplayedDistanceTenths = int.MinValue;

    private void Awake()
    {
        if (hudCanvas != null)
            canvasRect = hudCanvas.transform as RectTransform;
        if (gameplayCamera == null)
            gameplayCamera = Camera.main;
        SetVisible(false);
    }

    private void OnEnable()
    {
        if (targetLock != null)
            targetLock.TargetChanged += HandleTargetChanged;
        RefreshVisibility();
    }

    private void OnDisable()
    {
        if (targetLock != null)
            targetLock.TargetChanged -= HandleTargetChanged;

        SetVisible(false);
    }

    private void LateUpdate()
    {
        if (targetLock == null || !targetLock.HasTarget ||
            gameplayCamera == null || marker == null || canvasRect == null)
        {
            SetVisible(false);
            return;
        }

        EnemyHealth enemy = targetLock.CurrentTarget;
        if (enemy == null)
        {
            SetVisible(false);
            return;
        }

        Vector3 screen = gameplayCamera.WorldToScreenPoint(enemy.transform.position + worldOffset);
        if (screen.z <= 0f)
        {
            SetVisible(false);
            return;
        }

        Vector2 screenPoint = new Vector2(
            Mathf.Clamp(screen.x, screenEdgePadding, Screen.width - screenEdgePadding),
            Mathf.Clamp(screen.y, screenEdgePadding, Screen.height - screenEdgePadding));

        Camera uiCamera = hudCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : hudCanvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screenPoint, uiCamera, out Vector2 localPoint))
        {
            marker.anchoredPosition = localPoint;
            SetVisible(true);
        }

        if (enemyHealthSlider != null &&
            (!Mathf.Approximately(lastDisplayedHealth, enemy.CurrentHealth) ||
             !Mathf.Approximately(lastDisplayedMaxHealth, enemy.MaxHealth)))
        {
            enemyHealthSlider.minValue = 0f;
            enemyHealthSlider.maxValue = Mathf.Max(1f, enemy.MaxHealth);
            enemyHealthSlider.value = enemy.CurrentHealth;
            lastDisplayedHealth = enemy.CurrentHealth;
            lastDisplayedMaxHealth = enemy.MaxHealth;
        }

        if (distanceLabel != null)
        {
            float distance = Vector3.Distance(targetLock.transform.position, enemy.transform.position);
            int distanceTenths = Mathf.RoundToInt(distance * 10f);
            if (distanceTenths != lastDisplayedDistanceTenths)
            {
                distanceLabel.text = (distanceTenths / 10f).ToString("0.0") + " m";
                lastDisplayedDistanceTenths = distanceTenths;
            }
        }
    }

    private void HandleTargetChanged(EnemyHealth enemy)
    {
        SetVisible(enemy != null);
    }

    private void RefreshVisibility()
    {
        SetVisible(targetLock != null && targetLock.HasTarget);
    }

    private void SetVisible(bool visible)
    {
        if (marker != null)
            marker.gameObject.SetActive(visible);
    }
}
