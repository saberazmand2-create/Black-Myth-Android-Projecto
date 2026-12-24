# Aria player foundation

## Included scripts
- `AriaPlayerInput.cs`: receives virtual joystick, camera-drag, jump, dodge, attack, ability, guard and interaction UI events.
- `AriaPlayerMotor.cs`: camera-relative movement, turning, gravity, jump and a short directional dodge with cooldown.
- `AriaCameraController.cs`: third-person orbit camera with optional target-lock tracking.
- `AriaVirtualJoystick.cs`: built-in Unity UI pointer-event joystick.
- `AriaTouchLookArea.cs`: right-side UI drag area for camera look.

## Initial Unity setup
1. Create a GameObject named `Aria_Player`.
2. Add a `CharacterController`, `AriaPlayerInput`, `AriaPlayerMotor`, `AriaHealth`, `AriaEnergy`, and the required combat/ability components as their setup guides specify.
3. Create a child empty GameObject named `CameraTarget`, positioned around the character's upper torso. Assign this child Transform to `AriaCameraController.Target`; do not assign the camera itself as the target.
4. Create a gameplay Camera GameObject, tag it `MainCamera`, and add `AriaCameraController`.
5. Assign `CameraTarget` and the same `AriaPlayerInput` to the camera controller.
6. Assign the gameplay Camera Transform and the same `AriaPlayerInput` to `AriaPlayerMotor`. If the camera Transform is omitted, movement falls back to world forward/right and is no longer camera-relative.
7. For touch controls, create a Canvas and EventSystem. Add a left-side joystick background Image with a child handle Image, then attach `AriaVirtualJoystick` to the background and assign Background, Handle and Player Input.
8. Add a transparent right-side UI Image with Raycast Target enabled and attach `AriaTouchLookArea`; assign the same Player Input.
9. Connect UI Buttons to the matching public input methods, such as `PressJump`, `PressDodge`, `PressAttack`, `PressAbility`, `PressGuard` and `PressInteract`. Use the dedicated setup guides for target-lock and interaction controls.
10. Add `AriaTargetLockController` to Aria's root. Assign the gameplay Camera and its `AriaCameraController`; configure Target Layers to include enemy colliders and exclude the player.
11. Add `AriaDeathRespawnController` to Aria's root. Assign or verify the health, motor, input, combat, target-lock, save-service and fallback-spawn references. Populate the optional enemy reset list only with enemies intended to reset on player respawn.

## Input lock and respawn
- `AriaPlayerInput.SetInputEnabled(false)` blocks joystick, camera-look and action-button input and clears queued input.
- `AriaDeathRespawnController` clears target lock, locks input and cancels the active combo on player defeat, then restores the checkpoint (or fallback spawn) and unlocks input after respawn.
- A persistent enemy marked defeated by world persistence is skipped during the optional enemy reset loop.

## Prototype limitations
- The camera currently has no camera-obstacle collision/occlusion correction. Check wall clipping during the first scene test; a collision solution is a later implementation task.
- The target-lock system requires enemy colliders on the configured target layer and a valid `EnemyHealth` component on the collider or one of its parents.
- The touch UI, EventSystem input module, Canvas raycast settings, Animator, final character model and scene references still require Unity Editor setup.
- Dodge movement exists in the motor, but animation synchronization and production combat tuning are not complete.
- Starting values are placeholders and must be tuned on the target Android device.
- These files have not yet been compiled or tested in Play Mode or on Android.
