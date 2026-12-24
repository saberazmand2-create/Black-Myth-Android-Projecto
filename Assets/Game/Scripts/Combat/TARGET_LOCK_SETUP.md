# Target Lock Setup

## Purpose
Adds tap-to-lock targeting for enemies, camera tracking while locked, target release, and left/right target switching.

## Components
1. Add `AriaTargetLockController` to Aria's root GameObject.
2. Assign the gameplay Camera to **Gameplay Camera**.
3. Assign the scene's `AriaCameraController` to **Camera Controller**.
4. Set **Target Layers** to the layer used by enemy colliders. Avoid including the player layer.
5. Keep each enemy's `EnemyHealth` component on its root or a parent of its colliders.

## Mobile UI wiring
- A tap/lock UI handler should call `ToggleLockAtScreenPosition(Vector2)` with the actual screen position of the tap.
- Left and right target-switch buttons call `SwitchTargetLeft()` and `SwitchTargetRight()`.
- A dedicated unlock button can call `ClearTarget()`.
- Subscribe to `TargetChanged` to show/hide a target marker and update its position. The event passes null when lock is cleared.

## Behaviour and limitations
- The camera smoothly turns toward the locked enemy while retaining its orbit distance.
- A locked enemy is released automatically when defeated, destroyed, or beyond maximum lock distance.
- Switching selects the closest valid enemy in the requested horizontal screen direction.
- The tap ray must hit an enemy collider included in Target Layers.
- This is a prototype targeting system: it does not yet include line-of-sight revalidation, UI marker rendering, animation-aware facing, or a full touch-input router.
- Unity scene wiring and compilation/runtime testing are still required.

## Boss defeat and respawn handling

- When a locked enemy raises its `Defeated` event, `AriaTargetLockController` now clears the lock immediately and unsubscribes from that enemy.
- A target is considered invalid while its GameObject is inactive, even if its component reference still exists.
- `AriaCameraController` independently drops a lock target whose GameObject becomes inactive or is destroyed. This prevents the camera from continuing to orbit around a defeated boss.
- If the boss is restored by the checkpoint respawn flow, it is not automatically re-locked. The player can lock it again with the normal UI action.
- The target-lock controller retries resolving `Camera.main` and its `AriaCameraController` when a lock or target-switch action occurs, so a gameplay camera enabled/tagged after `Awake` can still be found. Explicit Inspector assignment is still recommended when the camera controller lives on another object.

## Verification checklist (requires Unity Editor)

1. Lock onto the boss and confirm the camera tracks it.
2. Defeat the boss while it is locked; confirm the target marker receives `TargetChanged(null)` and the camera returns to free orbit.
3. Confirm no stale target remains after the boss GameObject is deactivated.
4. Respawn the boss through the checkpoint flow; confirm the camera does not snap back to it automatically.
5. Lock onto the restored boss again and verify normal target switching still works.
