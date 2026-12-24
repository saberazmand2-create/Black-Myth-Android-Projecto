using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Small dependency-free UI joystick. Place this on the joystick background
/// and assign its movable handle RectTransform.
/// </summary>
public sealed class AriaVirtualJoystick : MonoBehaviour,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private AriaPlayerInput playerInput;
    [SerializeField, Min(1f)] private float movementRadius = 70f;

    private void Awake()
    {
        if (background == null)
            background = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateJoystick(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetJoystickInput();
    }

    private void OnDisable()
    {
        ResetJoystickInput();
    }

    private void ResetJoystickInput()
    {
        if (handle != null)
            handle.anchoredPosition = Vector2.zero;

        if (playerInput != null)
            playerInput.ClearMovement();
    }

    private void UpdateJoystick(PointerEventData eventData)
    {
        if (background == null || playerInput == null)
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        Vector2 value = Vector2.ClampMagnitude(localPoint / movementRadius, 1f);

        if (handle != null)
            handle.anchoredPosition = value * movementRadius;

        playerInput.SetMoveInput(value);
    }
}
