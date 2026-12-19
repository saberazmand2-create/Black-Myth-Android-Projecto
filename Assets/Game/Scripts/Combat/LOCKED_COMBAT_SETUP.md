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
