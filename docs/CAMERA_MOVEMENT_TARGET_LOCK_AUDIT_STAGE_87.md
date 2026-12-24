# Stage 87 — Camera, Movement and Target Lock Audit

## Scope

Reviewed the current source for:
- `Assets/Game/Scripts/Camera/AriaCameraController.cs`
- `Assets/Game/Scripts/Camera/AriaTouchLookArea.cs`
- `Assets/Game/Scripts/Player/AriaPlayerMotor.cs`
- `Assets/Game/Scripts/Player/AriaPlayerInput.cs`
- `Assets/Game/Scripts/Player/AriaVirtualJoystick.cs`
- `Assets/Game/Scripts/Combat/AriaTargetLockController.cs`
- `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`
- `Assets/Game/Scripts/Combat/TARGET_LOCK_SETUP.md`
- `Assets/Game/Scripts/Player/TOUCH_CONTROLS.md`

## Confirmed finding and correction

### Late gameplay-camera resolution in target lock

Previously, `AriaTargetLockController` attempted to resolve `Camera.main` and `AriaCameraController` in `Awake`. The tap-to-lock path retried only the Camera lookup, not the camera-controller lookup. If the gameplay camera became available after `Awake`, or if target acquisition was invoked through `LockTarget`, the target could be stored while the camera-controller reference remained null. In that case the camera would not receive the lock target.

Correction:
- Added a shared `ResolveCameraReferences()` method.
- Called it from `Awake`, tap-to-lock, target switching and the common `SetTarget` path.
- Kept explicit Inspector assignment recommended when the camera controller is on a different GameObject.
- Updated `TARGET_LOCK_SETUP.md` to describe the retry behavior.

## Other reviewed behavior

- `AriaPlayerInput.OnDisable` clears queued movement, look and button input.
- `AriaVirtualJoystick.OnDisable` resets its handle and clears movement input.
- `AriaTouchLookArea` only forwards drag deltas while receiving drag callbacks; it has no independent held-axis state.
- Player defeat disables the motor, blocks and clears input, cancels the active attack, clears target lock, restores a checkpoint/fallback position, resets motion and then re-enables controls.
- Target lock unsubscribes from the previous target's defeat event, clears the camera lock when released, and rejects inactive/defeated/out-of-range targets.
- Camera orbit and target-follow calculations are internally consistent at source level; actual framing, collision clipping and touch sensitivity still require scene/device evaluation.
- No additional source-level defect was confirmed in the reviewed movement and touch-input paths.

## Files changed

1. `Assets/Game/Scripts/Combat/AriaTargetLockController.cs`
2. `Assets/Game/Scripts/Combat/TARGET_LOCK_SETUP.md`

Both files were fetched again after the updates and the new resolution method/documentation were verified.

## Verification limits

This was a source review and repository-content verification only. No Unity Editor compilation, Play Mode test, scene/Inspector validation, camera collision test, touch test, Android build or device test was performed. Camera assignment, enemy layers, UI event wiring, camera framing and touch sensitivity remain to be verified in Unity Editor and on an Android device.
