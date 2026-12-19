# Ironstone Guardian — prototype setup

## Components
Add these components to the Guardian root GameObject:
- CharacterController
- EnemyHealth
- IronstoneGuardianAI

Assign the Aria root Transform and its AriaHealth component to the AI target fields.
The Guardian must have a collider configuration suitable for its CharacterController.
Keep the Guardian on a layer included by AriaCombatController's Enemy Layers mask.

## Prototype behavior
- Waits when Aria is outside Detection Range.
- Pursues Aria when inside Detection Range.
- Starts a telegraphed close-range attack when inside Attack Range.
- Applies one damage event after Attack Windup, then waits for Attack Cooldown.
- Stops when its EnemyHealth reaches zero.

## Important limitations
This is a simple code prototype, not final boss AI. It has no animation events,
pathfinding around obstacles, phases, hit reactions, audio, VFX, boss UI, or
difficulty tuning. The Guardian uses direct CharacterController movement and
may get stuck against complex geometry. Add a dedicated arena/navigation solution
after the first Unity scene exists.

No Unity compilation or device test has been performed yet.


## Attack collision validation (Stage 35)

Guardian attacks now use non-allocating physics queries instead of checking only the distance between the two root Transforms.

- Normal melee uses a forward-offset sphere with `normalAttackHitRadius` and requires line of sight.
- Heavy Strike uses its own forward-offset sphere with `heavyStrikeHitRadius` and requires line of sight.
- Ground Slam uses an area overlap around the Guardian and intentionally does not require line of sight.
- Only colliders belonging to the assigned `AriaHealth` target can receive damage. Multiple colliders on the player still result in one damage application per attack.
- `targetLayers` must include the player's collider layers. `obstructionLayers` should include walls and solid arena obstacles that should block melee attacks. Both fields default to all layers and should be narrowed in the Inspector for the final scene.
- The overlap and raycast buffers are reused. A one-time warning is logged if the 24-entry target overlap buffer fills.

### Unity test checklist

1. Confirm Aria has an enabled, non-trigger Collider or CharacterController on a layer included by `targetLayers`.
2. Set `obstructionLayers` to include arena walls and solid obstacles.
3. Select the Guardian and inspect the magenta normal-hit and cyan heavy-hit Gizmo spheres.
4. Test a normal attack while Aria is in front, to the side, and behind the Guardian; only an actual overlap should count.
5. Put a solid wall between the Guardian and Aria; normal and Heavy Strike damage should be blocked.
6. Test Ground Slam inside and outside its radius; it should use its area radius and not the melee line-of-sight rule.
7. Confirm a single attack never applies damage more than once, even if Aria has multiple child colliders.

No Unity compilation, Play Mode, or Android device test has been performed for this change.
