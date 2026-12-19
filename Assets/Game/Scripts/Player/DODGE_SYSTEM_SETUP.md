# Aria Dodge System — Stage 13

## Included behaviour

- Dodge direction is camera-relative. The virtual joystick can request forward, backward, left, or right dodge.
- With no movement input, Aria dodges toward her current forward direction.
- The motor enforces a cooldown and prevents starting a second dodge while one is active.
- `AriaHealth` ignores incoming damage while `AriaPlayerMotor.IsDodging` is true when `dodgeGrantsInvulnerability` is enabled.
- `AriaAnimatorBridge` already exposes the `IsDodging` Animator bool.

## Unity setup

1. Keep `AriaPlayerInput`, `AriaPlayerMotor`, and `AriaHealth` on the player root.
2. Assign the player's `AriaPlayerInput` and camera Transform to `AriaPlayerMotor`.
3. Assign the player's `AriaPlayerMotor` to `AriaHealth`, or leave it empty when both components are on the same GameObject (auto lookup runs in Awake).
4. Connect the mobile dodge button OnClick to `AriaPlayerInput.PressDodge()`.
5. Configure the Animator bool parameter `IsDodging` and transitions/clip in the Animator Controller.
6. Tune Dodge Speed, Duration, and Cooldown on AriaPlayerMotor for the target device.

## Important limits

- Four-direction movement is camera-relative; this is not a dedicated target-lock strafe system. During dodge, the motor rotates toward the dodge direction.
- Invulnerability covers only the active dodge timer. There is no extra invulnerability grace period before or after it.
- This code does not create animation clips, wire the Canvas button, or configure collision layers.
- Unity compilation and on-device behaviour have not yet been tested. Validate dodge direction, collision, cooldown, and damage timing in Unity Editor before treating this as production-ready.
