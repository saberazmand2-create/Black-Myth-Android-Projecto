using UnityEngine;

/// <summary>
/// Shows a reusable ground warning visual while the Guardian prepares a special attack.
/// Assign a ring/decal GameObject in the Inspector; this script does not create meshes or materials.
/// </summary>
[DisallowMultipleComponent]
public sealed class BossAttackWarningIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private IronstoneGuardianAI guardianAI;
    [SerializeField] private Transform warningVisual;
    [SerializeField] private Renderer warningRenderer;

    [Header("Placement")]
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 0.06f, 0f);
    [SerializeField, Min(0.01f)] private float verticalScale = 1f;

    [Header("Appearance")]
    [SerializeField] private Color groundSlamColor = new Color(1f, 0.18f, 0.04f, 0.72f);
    [SerializeField] private Color heavyStrikeColor = new Color(1f, 0.72f, 0.05f, 0.72f);
    [SerializeField, Min(0f)] private float pulseAmount = 0.08f;
    [SerializeField, Min(0.1f)] private float pulseSpeed = 5f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private MaterialPropertyBlock propertyBlock;
    private Vector3 baseScale;
    private float warningDuration;
    private float warningTimer;
    private float radius;
    private bool isShowing;

    private void Awake()
    {
        if (guardianAI == null)
            guardianAI = GetComponent<IronstoneGuardianAI>();

        if (warningVisual != null)
        {
            baseScale = warningVisual.localScale;
            if (warningRenderer == null)
                warningRenderer = warningVisual.GetComponent<Renderer>();
        }

        propertyBlock = new MaterialPropertyBlock();

        if (warningVisual != null)
            warningVisual.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (guardianAI == null)
            guardianAI = GetComponent<IronstoneGuardianAI>();

        if (guardianAI != null)
        {
            guardianAI.SpecialAttackTelegraphed += HandleTelegraph;
            guardianAI.SpecialAttackResolved += HandleAttackFinished;
            guardianAI.SpecialAttackCancelled += HandleAttackFinished;
        }
    }

    private void OnDisable()
    {
        if (guardianAI != null)
        {
            guardianAI.SpecialAttackTelegraphed -= HandleTelegraph;
            guardianAI.SpecialAttackResolved -= HandleAttackFinished;
            guardianAI.SpecialAttackCancelled -= HandleAttackFinished;
        }

        HideWarning();
    }

    private void Update()
    {
        if (!isShowing || warningVisual == null)
            return;

        warningTimer = Mathf.Max(0f, warningTimer - Time.deltaTime);

        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        warningVisual.localScale = new Vector3(
            radius * 2f * pulse,
            verticalScale,
            radius * 2f * pulse);

        warningVisual.position = transform.position + worldOffset;

        if (warningTimer <= 0f)
            HideWarning();
    }

    private void HandleTelegraph(
        BossSpecialAttackType attackType, float attackRadius, float telegraphSeconds)
    {
        if (warningVisual == null)
            return;

        radius = Mathf.Max(0.1f, attackRadius);
        warningDuration = Mathf.Max(0.1f, telegraphSeconds);
        warningTimer = warningDuration;
        isShowing = true;

        warningVisual.position = transform.position + worldOffset;
        warningVisual.localScale = new Vector3(radius * 2f, verticalScale, radius * 2f);
        warningVisual.gameObject.SetActive(true);

        Color selectedColor = attackType == BossSpecialAttackType.GroundSlam
            ? groundSlamColor
            : heavyStrikeColor;

        if (warningRenderer != null)
        {
            warningRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(BaseColorId, selectedColor);
            propertyBlock.SetColor(ColorId, selectedColor);
            warningRenderer.SetPropertyBlock(propertyBlock);
        }
    }

    private void HandleAttackFinished(BossSpecialAttackType attackType)
    {
        HideWarning();
    }

    private void HideWarning()
    {
        isShowing = false;
        warningTimer = 0f;

        if (warningVisual != null)
        {
            warningVisual.localScale = baseScale;
            warningVisual.gameObject.SetActive(false);
        }
    }
}
