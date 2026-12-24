# Stage 99 — UI and Touch Interface Readiness Audit

Date: 2026-12-24
Repository: `saberazmand2-create/Black-Myth-Android-Projecto`
Branch: `main`

## Scope

Reviewed the current source for:
- `AriaResourceHUD`
- `AriaTargetLockHUD`
- `BossHUDController`
- `LevelObjectiveHUD`
- `QuestJournalController`
- `QuestNotificationController`
- `QuestObjectiveMarkerController`
- `InteractionPromptHUD`
- `AriaPlayerInput`
- `AriaTouchLookArea`
- `AriaVirtualJoystick`

Also reviewed the journal, notification, objective-marker and interaction-prompt setup guides.

## Source-level findings

### Resource HUD
- Health and energy bars are event-driven and refresh from current values when enabled.
- Both Slider references and both source component references must be assigned in the Inspector.
- No actual Slider objects or Canvas elements exist in the repository yet.

### Target-lock HUD
- Displays target marker, enemy health and distance when a valid target exists.
- Requires TargetLock, gameplay Camera, Canvas, marker RectTransform, and appropriate optional Slider/Text references.
- The Canvas render mode and its worldCamera must be configured consistently. For Screen Space Overlay, the UI camera is null; for camera/world-space canvases, assign the correct camera.
- The HUD hides the marker on disable or when target/camera/marker/canvas references are unavailable.
- The marker object should be a child UI element, not the GameObject carrying the HUD controller.

### Boss HUD
- Displays boss health, poise, phase and timed attack warnings.
- All boss source references and UI elements are serialized references; this controller does not auto-discover the boss.
- The alert root should be separate from the controller GameObject so hiding the alert does not disable the controller.
- Attack warning text is English.

### Level objective and journal
- Objective HUD reads the current LevelFlow state and displays English objective text.
- Journal reads defensive save snapshots and refreshes on story/level progress events.
- Journal controller must remain on an always-active object outside the optional journal panel.
- Journal uses Unity UI Text; a Scroll View is recommended for longer mission history.

### Quest notifications
- Notification messages are queued, use unscaled time, and set CanvasGroup interaction/raycast blocking off.
- Controller must remain active outside the toast panel.
- The toast panel should not intercept touch input; keep CanvasGroup `blocksRaycasts=false` and avoid unnecessary raycast targets on decorative children.

### Objective marker
- Requires four destination Transforms to be assigned: gate, arena, Guardian, exit.
- The marker is positioned in world space and faces the camera. Its visual root must be configured accordingly.
- The controller remains active outside the marker root, which may be hidden.
- A missing destination means the marker is hidden and a warning is logged.

### Interaction prompt
- The prompt and interact button are shown only when the interaction controller reports a non-empty prompt.
- Controller must remain active outside the prompt/button roots.
- The button calls `AriaPlayerInput.PressInteract()`; the interaction controller consumes that input.
- Prompt strings are English.

### Touch input and EventSystem
- Joystick and camera-look area use Unity UI EventSystem pointer interfaces.
- A working Canvas, GraphicRaycaster and EventSystem with a compatible UI input module are required.
- The joystick background and right-side look Image must be raycastable. The handle should not block pointer events intended for the joystick background; configure its raycast target appropriately.
- All touch controls should reference the same active `AriaPlayerInput`.
- Screen layout, Safe Area and simultaneous multi-touch must be verified on device; source inspection alone cannot establish that they behave correctly.

## Documentation corrections

Two stale statements were corrected:
1. `QUEST_JOURNAL_SETUP.md` now states that player-facing journal mission/objective text is English, matching the current source and the game's English-only language decision.
2. `QUEST_NOTIFICATION_SETUP.md` no longer requests Persian glyph/RTL checks; it now calls for English layout, readability, Safe Area and aspect-ratio checks.

These were documentation-only updates; no runtime C# source was changed.

## Recommended first HUD hierarchy

- `Canvas_MobileHUD`
  - `HUD_Top`: health Slider, energy Slider, current objective text, quest journal button.
  - `BossHUD_Root`: boss health, poise, phase, warning panel.
  - `TargetLockMarker`: target marker, enemy health Slider, distance text.
  - `QuestNotificationRoot`: CanvasGroup and notification Text.
  - `QuestObjectiveMarker`: world-space marker and distance Text.
  - `InteractionPromptRoot`: prompt Text and INTERACT Button.
  - `MobileControls`: joystick background/handle, right-side look area, action buttons.
  - `UIControllers` (always active): all HUD controller scripts.
- `EventSystem` with the UI input module compatible with the project's selected Canvas/input setup.

This is a recommended hierarchy, not a hierarchy already created in Unity.

## First UI acceptance checklist

1. Confirm all UI controllers are on active objects outside panels they hide.
2. Assign every source and UI reference in the Inspector.
3. Confirm Canvas render mode, GraphicRaycaster, EventSystem and input module.
4. Verify joystick, camera-look area and action buttons do not steal each other's pointer events.
5. Verify health/energy sliders update after damage, recovery and ability use.
6. Verify objective text and journal refresh after state/save changes.
7. Verify toast queue continues during pause and does not block touches.
8. Verify target marker appears, follows the target and disappears when lock clears.
9. Verify boss bars and warning panel react to boss events and cancellation.
10. Verify interaction prompt/button only appear for valid targets.
11. Test multiple aspect ratios, notches/Safe Area, scaling and simultaneous touches on Android.

## Result and limitations

- The required UI controller scripts are present in source, but actual Canvas, panels, sliders, buttons, marker objects, EventSystem and prefabs have not been created.
- No confirmed runtime source defect was established in this audit, so no C# code was changed.
- Two stale setup-guide statements were corrected.
- No Unity compile, Play Mode, UI rendering, touch/multi-touch, Android build or device test was performed.
- The project is not yet a playable scene; this audit documents the UI integration work still required.
