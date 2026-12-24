# Aria touch controls and dodge

## Added scripts
- `AriaVirtualJoystick.cs`: a simple on-screen joystick using Unity UI pointer events.
- `AriaTouchLookArea.cs`: sends right-side drag deltas to the orbit camera.
- `AriaPlayerMotor.cs`: now includes a short directional dodge with a cooldown.

## Scene wiring
1. Add an EventSystem to the scene (Unity UI may create one automatically).
2. Create a Canvas set to Screen Space - Overlay.
3. On the left, create a UI Image for the joystick background and a child Image for its handle.
4. Add `AriaVirtualJoystick` to the background. Assign Background, Handle and the player's `AriaPlayerInput`.
5. On the right, create a transparent UI Image with Raycast Target enabled. Add `AriaTouchLookArea` and assign the same player input.
6. Create Jump and Dodge UI Buttons. In each Button's On Click list, drag the player object and select `AriaPlayerInput.PressJump` or `AriaPlayerInput.PressDodge`.
7. Keep the camera controller and player motor references assigned as described in the player foundation README.

## Dodge behavior
- Dodge travels in the current movement direction.
- If the joystick is neutral, dodge travels in the character's forward direction.
- Duration, speed and cooldown are Inspector settings.
- This is a prototype movement action, not a finished combat evade: invulnerability frames, stamina cost, animation and enemy interaction are not implemented.

## Input lifecycle
- The joystick returns its handle to the center and clears movement input when the pointer is released or the joystick component is disabled.
- `AriaPlayerInput` clears all queued movement, look and button input when the component is disabled, preventing stale input from being applied after re-enabling it.
- Ensure the joystick and player input references point to the active player instance.

## Important
The scripts use Unity's built-in UI/EventSystems APIs. Compile in the chosen Unity Editor version and test touch behavior on an Android device. These files have not yet been compiled or device-tested.
