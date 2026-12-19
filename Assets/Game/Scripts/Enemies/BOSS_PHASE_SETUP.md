# Boss Phase System Setup

## Purpose

The boss phase system changes the existing Ironstone Guardian prototype's combat pressure according to its remaining health. It currently has three phases and does not create new attack animations or special attack moves.

## Required components

Add these components to the same boss GameObject:

1. CharacterController
2. EnemyHealth
3. BossPoiseController
4. BossPhaseController
5. IronstoneGuardianAI
6. GuardianAnimatorBridge (if using the Animator integration)

BossPhaseController requires EnemyHealth. IronstoneGuardianAI reads BossPhaseController automatically when both are on the same GameObject.

## Default phase thresholds

- Phase 1: above 70% health.
- Phase 2: 70% health or lower, until the 35% threshold.
- Phase 3: 35% health or lower.

Thresholds can be adjusted in the BossPhaseController Inspector.

## Default behavior modifiers

| Parameter | Phase 1 | Phase 2 | Phase 3 |
|---|---:|---:|---:|
| Movement speed | 1.0x | 1.2x | 1.4x |
| Attack damage | 1.0x | 1.15x | 1.3x |
| Attack cooldown | 1.0x | 0.85x | 0.7x |
| Attack windup | 1.0x | 0.9x | 0.8x |

A lower cooldown and windup mean attacks occur more frequently and with less warning. Tune these values carefully for mobile play and provide readable attack cues.

## Events and UI

BossPhaseController exposes:

- CurrentPhase
- PhaseChanged(previousPhase, newPhase)

A future boss HUD or phase announcement can subscribe to PhaseChanged. Do not poll every frame just to detect phase transitions.

The existing poise UI should continue reading BossPoiseController.CurrentPoise and MaxPoise. Health UI should read EnemyHealth.

## Respawn behavior

EnemyHealth.ResetForRespawn restores maximum health and raises HealthChanged. BossPhaseController recalculates the phase from the restored health, returning the boss to phase 1.

## Verification checklist (requires Unity Editor)

1. Confirm all required components are on the same boss GameObject.
2. Enter Play Mode with full boss health; CurrentPhase should be 1.
3. Reduce health below 70%; CurrentPhase should become 2.
4. Reduce health below 35%; CurrentPhase should become 3.
5. Observe that movement speed, damage, cooldown, and windup modifiers affect the existing AI.
6. Trigger boss defeat and checkpoint respawn; confirm health and phase return to their initial values.
7. Test on a target Android device and tune difficulty based on actual frame rate and touch-control response.

## Current limitations

- No unique phase-specific attack patterns, projectiles, area attacks, or animations yet.
- No phase transition cutscene or UI announcement yet; the event is available for future UI.
- The phase controller modifies only the existing IronstoneGuardianAI behavior.
- Code has been committed and source-verified, but has not been compiled or run in Unity in this workflow.
