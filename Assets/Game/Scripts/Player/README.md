# Aria player foundation

## Included scripts
- `AriaPlayerInput.cs`: receives virtual joystick, camera-drag, jump and dodge UI events.
- `AriaPlayerMotor.cs`: camera-relative movement, turning, gravity and a basic jump.
- `AriaCameraController.cs`: third-person orbit camera.

## Initial Unity setup
1. Create a GameObject named `Aria_Player`.
2. Add a `CharacterController`, `AriaPlayerInput` and `AriaPlayerMotor`.
3. Create a child empty GameObject named `CameraTarget`, positioned around the character's upper torso.
4. Create a camera GameObject and add `AriaCameraController`.
5. Assign `CameraTarget` and the same `AriaPlayerInput` to the camera controller.
6. Assign the camera Transform and input component to the player motor.
7. For a first test, connect a UI joystick's normalized Vector2 to `SetMoveInput`.
8. Connect pointer drag deltas to `AddLookDelta`, and UI button click events to `PressJump` / `PressDodge`.

## Input lock
- `AriaPlayerInput.SetInputEnabled(false)` blocks joystick, camera-look and action-button input and clears queued input.
- `AriaDeathRespawnController` locks input and cancels the active combo on player defeat, then unlocks input after respawn.

## Prototype notes
- These scripts use Unity's built-in CharacterController and do not require a third-party package.
- Dodge currently only exposes its input event; the dodge movement is intentionally a later combat milestone.
- No Animator, final character model, combat hitboxes, or production touch UI is included yet.
- Suggested starting values are placeholders and must be tuned on the target Android device.
- Compile and test in the selected Unity Editor version before treating this foundation as validated.
