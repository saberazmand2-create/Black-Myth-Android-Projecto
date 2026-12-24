# Stage 98 — Player and Camera Graybox Readiness Audit

Date: 2026-12-24
Repository: `saberazmand2-create/Black-Myth-Android-Projecto`
Branch: `main`

## Scope

Read the current source and setup documentation for:
- `AriaPlayerInput`
- `AriaPlayerMotor`
- `AriaCameraController`
- `AriaTouchLookArea`
- `AriaVirtualJoystick`
- `AriaTargetLockController`
- `AriaDeathRespawnController`
- `AriaHealth`
- `AriaEnergy`
- Player touch, player foundation and target-lock setup guides.

This is a source/documentation audit only. No Unity Editor, compiler, Play Mode or Android device was available for execution.

## Source findings

### Input and movement
- `AriaPlayerInput` uses a small public-method bridge; it does not directly depend on the new Input System package.
- `AriaPlayerMotor` requires a `CharacterController`; it can auto-find `AriaPlayerInput` on the same GameObject.
- Movement is camera-relative only when the gameplay Camera Transform is assigned. If it is null, movement falls back to world axes.
- Jump and directional dodge are present in source. Dodge uses the current movement direction, or character forward when movement input is neutral.
- Input is cleared when disabled, and the joystick resets its handle/movement on release or disable.

### Camera
- `AriaCameraController` expects a target pivot near Aria's upper body and a player input reference.
- It consumes look delta in `LateUpdate`, applies orbit pitch/yaw and follows the optional target-lock transform.
- The controller has no obstacle collision/occlusion correction. Camera clipping against walls is a known prototype limitation, not a verified runtime failure.

### Touch UI
- Joystick and look area use `UnityEngine.EventSystems` pointer interfaces and built-in UI components.
- The scene needs an EventSystem with a compatible UI input module, a Canvas, raycastable joystick/look Images and correct component references.
- The joystick handle/background anchors and pivots must be configured sensibly in the Editor; the scripts cannot guarantee a correct visual layout.

### Target lock
- The controller can retry resolving `Camera.main` and `AriaCameraController`, but explicit Inspector assignment is recommended.
- The gameplay camera should be tagged `MainCamera`.
- Configure Target Layers narrowly for enemy colliders and exclude Aria/player layers. The default all-layers mask is not a suitable final scene configuration.
- Enemy colliders must resolve to an `EnemyHealth` component on themselves or a parent.
- Mobile UI still needs a tap handler to pass the actual screen position, left/right switch buttons and optional unlock button.

### Defeat and respawn
- The controller can auto-resolve several components on Aria's root and the save service in the scene.
- Inspector setup still needs a valid fallback spawn, save service, and optional enemy reset list.
- It disables movement, blocks/clears input, cancels the active attack and clears target lock before respawn.
- Checkpoint restore is attempted first; fallback spawn is used if restore fails.
- Persistent defeated enemies are skipped during the optional reset loop.

## Documentation correction
The previous player README said dodge movement was a later milestone and only exposed an input event. This no longer matched the current `AriaPlayerMotor` source. The README was corrected to describe the implemented prototype dodge and to specify the actual camera, touch UI, target-lock and respawn wiring.

## First Graybox Inspector checklist

1. Aria root has a correctly sized/centered `CharacterController`.
2. `AriaPlayerInput` and `AriaPlayerMotor` are on the player root.
3. Motor references the active gameplay Camera Transform and player input.
4. Camera has `AriaCameraController`, is tagged `MainCamera`, and targets an upper-body child pivot.
5. Camera controller references the same player input.
6. Canvas has a working EventSystem/input module and a GraphicRaycaster.
7. Joystick background/handle and right-side look Image are raycastable and reference the same player input.
8. Action buttons call the intended public input methods.
9. Target-lock controller references the gameplay Camera and camera controller; enemy target layer is configured.
10. Enemy colliders resolve to `EnemyHealth`.
11. Respawn controller has valid save service/fallback spawn and only intended resettable enemies in its list.

## Acceptance tests after Unity becomes available

- Move in four directions while rotating the camera; confirm movement remains camera-relative.
- Test jump and dodge with joystick movement and neutral joystick.
- Drag only in the right-side look region; confirm UI buttons and joystick do not rotate the camera.
- Lock, switch and unlock targets; confirm the camera follows the selected enemy and clears the lock after defeat.
- Defeat Aria; confirm input and target lock clear, then confirm checkpoint/fallback respawn restores control.
- Walk close to walls and test camera clipping; record this as a known gap until obstacle correction is implemented.
- Repeat touch tests on the target Android device for multi-touch behavior and responsiveness.

## Result and limitations

- No confirmed source-code defect was found in the reviewed player/camera/input/target-lock/respawn paths that justified a code patch in this stage.
- One stale setup-document statement was corrected.
- No scene, prefab, Canvas, EventSystem, Animator, model or Inspector reference was created.
- No Unity compilation, Play Mode test, Android build or device test was performed.
- Therefore this audit improves setup readiness but does not mean the player/camera are verified playable.

