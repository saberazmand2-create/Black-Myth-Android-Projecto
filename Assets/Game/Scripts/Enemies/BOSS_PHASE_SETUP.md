# Boss Phase System Setup

## Purpose

The boss phase system changes the existing Ironstone Guardian prototype's combat pressure according to its remaining health. Phase 2 and Phase 3 unlock two telegraphed special attacks: Ground Slam and Heavy Strike.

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

## Normal attack warning

The Guardian now raises `AttackTelegraphed(radius, warningSeconds)` when a normal melee windup begins. `AttackResolved` fires after the attack resolves, while `AttackCancelled` fires if stagger or a successful parry interrupts the attack. `BossHUDController` displays a Persian countdown for the normal attack, and `GuardianAnimatorBridge` sends the `AttackTelegraph` trigger. Add this Trigger parameter to the boss Animator Controller and connect it to a readable windup animation. The warning duration follows the phase-adjusted normal attack windup.

## Special attacks

The existing IronstoneGuardianAI can select one special attack per close-range engagement after Phase 2 is reached.

| Attack | Default warning | Effective range | Base damage | Cooldown |
|---|---:|---:|---:|---:|
| Ground Slam | 1.15 s | 3.8 m in Phase 2; 4.8 m in Phase 3 | 18 | 7 s |
| Heavy Strike | 0.85 s | 2.8 m | 22 | 5.5 s |

- The special attack selection chance defaults to 35% for each new engagement.
- The player only receives damage if still within the selected attack's range when the warning ends. Moving out of range avoids that hit.
- Phase damage multipliers from BossPhaseController also apply to special attack damage.
- SpecialAttackTelegraphed(attackType, radius, warningSeconds) is raised when a warning begins. SpecialAttackResolved(attackType) is raised after the attack resolves.
- GuardianAnimatorBridge forwards special warnings to Animator parameters: SpecialAttackType (0 = none, 1 = Ground Slam, 2 = Heavy Strike) and SpecialAttackTelegraph (Trigger). Normal attacks use the separate AttackTelegraph (Trigger).
- A visible ground warning ring/decal is not generated automatically. It still needs a Unity scene object and a small visual controller subscribed to the telegraph event. Animation clips and transitions also need to be authored.

## Ground warning indicator setup

1. Create a separate scene GameObject for a flat circular ring/decal mesh. Use a transparent material whose shader supports the color property used by your render pipeline.
2. Keep the warning visual as a separate root object, not as a child of the moving boss.
3. Disable the visual GameObject in the scene before Play Mode.
4. Add BossAttackWarningIndicator to the same boss GameObject as IronstoneGuardianAI.
5. Assign the boss AI to Guardian AI, the ring/decal Transform to Warning Visual, and its Renderer to Warning Renderer.
6. Adjust World Offset so the visual sits just above the floor. Keep the visual mesh centered at its pivot.
7. Test both attack colors and radii. Ground Slam uses red/orange; Heavy Strike uses yellow.
8. Confirm the visual hides after the warning, and also hides if the special attack is cancelled by stagger, defeat, or disabling the boss.

The script reuses the assigned visual and MaterialPropertyBlock; it does not instantiate materials or create a mesh at runtime. A suitable ring/decal mesh and transparent material still need to be created or assigned in Unity.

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

- The two special attacks use simple distance checks; they do not yet include projectile physics, hitbox animation events, or multi-target overlap damage.
- The warning indicator script is committed, but the ring/decal mesh, transparent material, and scene references still need Unity setup.
- Actual special-attack animation clips still need to be authored and connected in the Animator.
- No phase transition cutscene or UI announcement yet; the event is available for future UI.
- The phase controller modifies only the existing IronstoneGuardianAI behavior.
- Code has been committed and source-verified, but has not been compiled or run in Unity in this workflow.

## Boss HUD setup

The event-driven HUD controller is located at `Assets/Game/Scripts/UI/BossHUDController.cs`.

1. In the boss scene Canvas, create a panel for the boss HUD. Keep the Canvas active while the boss is active.
2. Add two UI Sliders: one for health and one for poise. Set each Slider's direction and visual fill as desired; the controller supplies normalized values from 0 to 1.
3. Add a UI Text element for the phase label.
4. Create a separate alert panel with a UI Text child for special-attack warnings. Disable the alert panel in the scene initially.
5. Add BossHUDController to the Canvas or a persistent HUD manager object.
6. Assign the boss's EnemyHealth, BossPoiseController, BossPhaseController, and IronstoneGuardianAI references.
7. Assign the health Slider, poise Slider, phase Text, alert panel root, and alert Text.
8. Enter Play Mode and check that health and poise bars update, the phase label changes at the thresholds, and both normal and special attack warnings count down and disappear after resolution or cancellation.
9. Confirm a successful parry or stagger cancels the normal-attack warning and triggers the expected stagger state.

The HUD listens to existing events; it does not poll boss health or poise every frame. The countdown updates locally only while a warning is active. Normal-attack warning state is tracked separately from special-attack type, so the countdown keeps the correct label and the matching resolve/cancel event hides it. Poise recovery notifications are throttled to meaningful changes (0.5 poise by default), while damage and reset changes are still published immediately. The script uses Unity's built-in UI Text and Slider components and does not require TextMeshPro.

If the boss GameObject is deactivated on defeat, the HUD object should remain separate from the boss so the final health update and HUD remain visible. Decide separately whether the HUD should hide after a defeat delay or remain until the encounter ends.

## Current HUD limitations

- The HUD controller updates existing UI components but does not create a Canvas, layout, fonts, sprites, or animations automatically.
- The poise bar displays current poise; it does not yet add a separate “poise broken” label or recovery animation.
- Normal and special attack warning text is functional, but visual styling, screen placement, and localization polish require scene setup.
- The normal attack animation cue requires an `AttackTelegraph` Trigger in the Animator Controller and a connected windup clip.
- Assigning the four boss references is currently manual in the Inspector.
