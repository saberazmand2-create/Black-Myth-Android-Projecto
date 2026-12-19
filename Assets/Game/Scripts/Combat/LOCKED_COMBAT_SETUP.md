# Locked Combat Setup

## Setup
1. Add `AriaTargetLockController` to Aria's root (as described in TARGET_LOCK_SETUP.md).
2. On `AriaCombatController`, assign the same `AriaTargetLockController` to **Target Lock**. If both components are on Aria's root, the combat controller attempts to find it automatically.
3. Ensure enemy colliders are included in **Enemy Layers** on AriaCombatController and in **Target Layers** on AriaTargetLockController.
4. Keep each enemy's `EnemyHealth` component on its collider object or a parent.

## Behaviour
- During an attack, Aria smoothly turns toward the currently locked enemy.
- If a target is locked, the strike damages only that selected enemy, and only if one of its colliders is inside the existing hit sphere.
- If the selected enemy is outside the strike area, the attack does not redirect damage to another enemy.
- Without a locked target, the existing nearby hit detection remains in use.
- Target lock is not an auto-aim teleport or a guaranteed hit: distance, collision layers and the strike area still matter.

## Tuning
- Adjust **Locked Facing Sharpness** to control how quickly Aria turns toward the selected enemy.
- Adjust **Hit Radius** and **Hit Height** on AriaCombatController to tune the attack area.
- Keep the hit sphere fair and readable; do not make it cover distant enemies.

Unity Inspector wiring, compilation and gameplay testing are still required.

## Hit detection and mobile performance

- Strike overlap queries now use `Physics.OverlapSphereNonAlloc` with a reusable 32-collider buffer instead of allocating a new collider array for every strike.
- A per-strike `HashSet<IDamageable>` prevents multiple colliders belonging to the same damageable actor from applying duplicate damage during one strike.
- When a target is locked, only that selected `EnemyHealth` can receive the strike. Other enemies inside the hit sphere are ignored.
- If the 32-entry buffer is completely filled, the controller emits one warning so the scene can be checked for excessive overlapping colliders. Some colliders may not be examined in that case.
- The hit check still occurs once per strike at `hitMoment`; the current implementation is timer-driven, not driven by an Animation Event. Tune `hitMoment` to match the visible contact frame after real clips are assigned.
- Each combo step is a separate strike and resets the per-strike duplicate filter. A target can therefore be hit once by each valid combo step.

## Test checklist (Unity Editor required)

1. Place one enemy inside the hit sphere and perform a single strike; confirm one damage event.
2. Give the same enemy multiple colliders; confirm it still receives only one damage event for that strike.
3. Place two enemies inside the sphere with no target locked; confirm each damageable actor is hit at most once.
4. Lock one of those enemies; confirm only the locked enemy receives damage.
5. Lock an enemy outside the sphere; confirm the strike does not damage another enemy instead.
6. Confirm the Console does not report a full hit buffer in the normal encounter setup.
7. Compare the hit moment with the actual attack animation and adjust the Inspector value as needed.
