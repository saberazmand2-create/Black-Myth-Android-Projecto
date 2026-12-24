using UnityEngine;

/// <summary>
/// Input bridge for on-screen mobile controls.
/// UI joystick and drag controls call the public methods below.
/// This class deliberately avoids a dependency on Unity's Input System package.
/// </summary>
public sealed class AriaPlayerInput : MonoBehaviour
{
    [SerializeField] private float movementDeadZone = 0.12f;

    private Vector2 moveValue;
    private Vector2 lookDelta;
    private bool jumpPressed;
    private bool dodgePressed;
    private bool attackPressed;
    private bool abilityPressed;
    private bool guardPressed;
    private bool interactPressed;

    private bool inputEnabled = true;

    public bool IsInputEnabled => inputEnabled;
    public event System.Action JumpPressed;

    public Vector2 MoveValue => moveValue;

    public void SetMoveInput(Vector2 value)
    {
        if (!inputEnabled) return;
        moveValue = Vector2.ClampMagnitude(value, 1f);

        if (moveValue.magnitude < movementDeadZone)
            moveValue = Vector2.zero;
    }

    /// <summary>Call with the pointer's delta for this frame, not its absolute screen position.</summary>
    public void AddLookDelta(Vector2 delta)
    {
        if (!inputEnabled) return;
        lookDelta += delta;
    }

    public Vector2 ConsumeLookDelta()
    {
        Vector2 value = lookDelta;
        lookDelta = Vector2.zero;
        return value;
    }

    public void PressJump()
    {
        if (!inputEnabled) return;
        jumpPressed = true;
        JumpPressed?.Invoke();
    }

    public bool ConsumeJumpPressed()
    {
        bool value = jumpPressed;
        jumpPressed = false;
        return value;
    }

    public void PressDodge()
    {
        if (!inputEnabled) return;
        dodgePressed = true;
    }

    public bool ConsumeDodgePressed()
    {
        bool value = dodgePressed;
        dodgePressed = false;
        return value;
    }

    public void PressAttack()
    {
        if (!inputEnabled) return;
        attackPressed = true;
    }

    public bool ConsumeAttackPressed()
    {
        bool value = attackPressed;
        attackPressed = false;
        return value;
    }

    public void PressAbility() {
        if (!inputEnabled) return; abilityPressed = true; }

    public bool ConsumeAbilityPressed()
    {
        bool value = abilityPressed;
        abilityPressed = false;
        return value;
    }

    public void PressGuard() {
        if (!inputEnabled) return; guardPressed = true; }

    public bool ConsumeGuardPressed()
    {
        bool value = guardPressed;
        guardPressed = false;
        return value;
    }

    public void PressInteract() {
        if (!inputEnabled) return; interactPressed = true; }

    public bool ConsumeInteractPressed()
    {
        bool value = interactPressed;
        interactPressed = false;
        return value;
    }

    /// <summary>Enables or blocks all incoming mobile input. Blocking also clears queued input.</summary>
    public void SetInputEnabled(bool enabled)
    {
        inputEnabled = enabled;
        if (!enabled)
            ClearAllInput();
    }

    public void ClearMovement()
    {
        moveValue = Vector2.zero;
    }

    private void OnDisable()
    {
        // Prevent queued touch input from surviving a disabled player input component.
        ClearAllInput();
    }

    public void ClearAllInput()
    {
        moveValue = Vector2.zero;
        lookDelta = Vector2.zero;
        jumpPressed = false;
        dodgePressed = false;
        attackPressed = false;
        abilityPressed = false;
        guardPressed = false;
        interactPressed = false;
    }
}
