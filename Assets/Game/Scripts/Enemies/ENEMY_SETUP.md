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
