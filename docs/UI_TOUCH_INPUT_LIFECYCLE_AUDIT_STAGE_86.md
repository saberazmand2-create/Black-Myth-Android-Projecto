# Stage 86 — UI and Touch Input Lifecycle Audit

## Status
Source review and targeted corrections completed. No Unity compilation, Play Mode, Canvas validation, or Android device test is claimed.

## Scope reviewed
- `Assets/Game/Scripts/Player/AriaPlayerInput.cs`
- `Assets/Game/Scripts/Player/AriaVirtualJoystick.cs`
- `Assets/Game/Scripts/Camera/AriaTouchLookArea.cs`
- `Assets/Game/Scripts/Camera/AriaCameraController.cs`
- `Assets/Game/Scripts/UI/AriaResourceHUD.cs`
- `Assets/Game/Scripts/UI/AriaTargetLockHUD.cs`
- `Assets/Game/Scripts/UI/BossHUDController.cs`
- `Assets/Game/Scripts/UI/LevelObjectiveHUD.cs`
- `Assets/Game/Scripts/UI/QuestNotificationController.cs`
- `Assets/Game/Scripts/UI/QuestObjectiveMarkerController.cs`
- `Assets/Game/Scripts/UI/QuestJournalController.cs`
- `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`
- `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`
- `Assets/Game/Scripts/Level/LevelFlowController.cs`
- Touch-control, objective-marker, and interaction-prompt setup guides.

## Findings and fixes

### 1. Queued player input could survive component disable
The player input bridge did not clear its cached movement/look/button state from `OnDisable`. Disabling the component independently of the defeat flow could leave stale input values to be observed after it was enabled again.

Fix:
- Added `AriaPlayerInput.OnDisable()` to call `ClearAllInput()`.
- This clears movement, look delta and all queued button presses.

### 2. Joystick movement could remain active if the joystick UI was disabled mid-touch
The joystick only reset movement on pointer-up. If its UI object was disabled while a pointer was held, pointer-up might not be delivered to the component.

Fix:
- Pointer-up and `OnDisable` now share a reset method.
- The method centers the handle and calls `AriaPlayerInput.ClearMovement()`.

### 3. Interaction HUD could remain visible after its controller was disabled
The HUD unsubscribed from the interaction event but did not hide its own prompt/button roots.

Fix:
- `InteractionPromptHUD.OnDisable()` now clears the prompt through its existing handler after unsubscribing.

### 4. Objective and target markers could remain visible after their HUD controllers were disabled
Both marker controllers could stop receiving updates while their separate marker GameObjects remained active.

Fix:
- `QuestObjectiveMarkerController.OnDisable()` hides the marker root.
- `AriaTargetLockHUD.OnDisable()` hides the target marker.
- Their normal enable/refresh logic restores the current state when re-enabled.

### 5. Target-lock distance used the HUD object's transform
The distance label was calculated from the HUD controller's own Transform, which is not guaranteed to be located at the player.

Fix:
- Distance is now measured from `targetLock.transform.position`, the transform hosting the target-lock controller, to the enemy.

## Reviewed behavior retained
- Resource HUD subscribes to health/energy events and refreshes current values on enable.
- Boss HUD subscribes/unsubscribes its health, poise, phase and telegraph events; alert is hidden on disable.
- Quest notification controller synchronizes restored state without presenting it as a new achievement, clears its queue and stops its coroutine on disable.
- Quest journal subscribes/unsubscribes to save and level-flow events and refreshes when opened.
- Level objective HUD and marker synchronize from the current level-flow state on enable.
- Camera consumes accumulated look delta in LateUpdate; player input disable now clears that delta.
- Target-lock controller clears its lock when disabled.

## Files changed
- `Assets/Game/Scripts/Player/AriaPlayerInput.cs`
- `Assets/Game/Scripts/Player/AriaVirtualJoystick.cs`
- `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`
- `Assets/Game/Scripts/UI/QuestObjectiveMarkerController.cs`
- `Assets/Game/Scripts/UI/AriaTargetLockHUD.cs`
- `Assets/Game/Scripts/Player/TOUCH_CONTROLS.md`
- `Assets/Game/Scripts/UI/QUEST_OBJECTIVE_MARKER_SETUP.md`
- This report.

## Remaining Unity/device validation
- Confirm Canvas hierarchy: HUD controllers must not be children of panels they deactivate.
- Verify EventSystem, raycast targets, touch pointer cancellation and multi-touch behavior.
- Verify Safe Area, aspect ratios, UI scaling and readability on Android.
- Confirm the target-lock controller is attached to Aria's root, since the distance label now uses its Transform as the player position.
- Compile and run in the selected Unity Editor version, then test on a physical Android device.
