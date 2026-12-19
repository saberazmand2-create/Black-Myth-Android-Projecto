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
