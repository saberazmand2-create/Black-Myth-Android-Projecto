# Enemy & Creature Architecture

**Project:** Original third-person Android action-adventure  
**Engine target:** Unity 6 + URP (proposed; not yet implemented)  
**Status:** Architecture proposal only  
**Cost:** $0; no paid services or external API required

## 1. Purpose and originality

Define a small, reusable enemy framework for the first playable prototype. Every creature must have a distinct gameplay role, readable behavior and original visual identity. This design does not reproduce creatures, designs, animations, names or encounter patterns from another commercial game.

The first prototype focuses on one complete enemy: the Ironstone Guardian. Other enemy types are future design candidates.

## 2. Creature roster

### A. Ironstone Guardian — first major enemy
- Role: arena guardian and first boss-scale encounter.
- Silhouette: broad, asymmetrical stone form with mineral plates and a contained blue-green core.
- Personality expressed through behavior: ancient, deliberate and defensive.
- Gameplay identity: slow, readable actions; clear recovery windows; environmental resonance interaction.
- Weakness concept: the player can use the crystal device to briefly expose a safe interaction opportunity, not to instantly defeat the guardian.

### B. Shardling — small enemy (future)
- Role: teaches spacing and target switching.
- Silhouette: compact cluster of floating stone fragments around a dim crystal.
- Behavior: short repositioning bursts and simple approach patterns.
- Keep group size low on mobile; do not spawn unlimited units.

### C. Dustbound Sentinel — medium enemy (future)
- Role: patrol and area denial.
- Silhouette: narrow stone construct with a shield-like mineral plate.
- Behavior: guards a route, repositions slowly and creates a short, clearly signaled hazard zone.
- Counterplay: movement, timing and environmental interaction.

Only the Ironstone Guardian is required for the initial prototype. The other two are not approved production assets and may be revised.

## 3. Shared enemy architecture

Proposed component responsibilities:
- EnemyBrain: high-level state transitions.
- EnemyPerception: player visibility and awareness checks.
- EnemyMotor: movement and turning.
- EnemyCombat: requests gameplay actions and validates cooldown/state.
- EnemyHealth: health and defeat state.
- EnemyAnimatorBridge: maps state changes to animation parameters.
- EnemyFeedback: non-graphic impact, sound and UI feedback.
- EnemyConfig: authored tuning values, separated from runtime state.

Keep perception, decision-making, movement, animation and health separate so future enemy types can reuse systems without sharing identical behavior.

## 4. State machine

Common high-level states:
- Dormant
- Patrol
- Investigate
- Alert
- Approach
- Telegraph
- Action
- Recovery
- Stagger
- Defeated

Not every enemy needs every state. The Guardian uses a limited subset appropriate to its arena encounter. State transitions must be explicit and should not be triggered directly by animation clips without validation by the gameplay controller.

## 5. Perception and awareness

For the first prototype:
- Use a simple distance check and a forward-facing awareness angle.
- Use a line-of-sight check only when the level geometry needs it.
- Add a short awareness delay to avoid instant reaction at the edge of detection.
- Stop perception updates when the enemy is dormant or defeated.
- Do not use microphones, cameras, location or other personal-device sensors.

The Guardian may remain dormant until the player activates the arena mechanism.

## 6. Ironstone Guardian encounter phases

### Phase 0 — Dormant
The Guardian is inactive while the player enters the arena. The environment introduces its presence through scale, sound and crystal lighting.

### Phase 1 — Awakening
The Guardian activates after the arena trigger. The player receives a brief opportunity to understand the arena and the Guardian's readable visual signals.

### Phase 2 — Guarded actions
The Guardian performs a small, predictable set of fictional game actions. Each action has:
- A wind-up/telegraph animation.
- An active gameplay window.
- A recovery period.
- A clear audio/visual cue.

The player can move away, evade or use the arena's crystal mechanism. Do not rely on unavoidable damage.

### Phase 3 — Resonance opening
After the player completes the arena interaction, the Guardian enters a short vulnerable gameplay state. This is a timing and observation reward, not a real-world combat instruction.

### Phase 4 — Encounter complete
The Guardian stops hostile behavior, the arena changes state and progression is recorded. Defeat presentation remains non-graphic.

## 7. Action and hit validation

Treat actions as fictional game events only:
- An action request is accepted only when the enemy state allows it.
- A short active window is authored for each action.
- Collision overlap is checked by gameplay components.
- A target can be affected only once per action unless multi-hit behavior is intentionally authored.
- Damage values, stagger and cooldowns are tuning data, not hard-coded across all enemies.
- Recovery is required so actions have readable beginnings and endings.

Do not place damage logic solely inside animation events. Animation events may signal timing, but gameplay state must validate the event.

## 8. Animation contract

Initial Guardian animation list:
- Dormant idle
- Awakening
- Slow locomotion
- Turn in place
- Action anticipation
- Main action
- Recovery
- Stagger
- Resonance reaction
- Defeated / inactive

Animations should communicate state clearly and remain readable on a phone screen. Use an original rig and original motion. No animation files have been generated yet.

## 9. Difficulty and fairness

Difficulty should change through measured gameplay parameters:
- Health and action cooldowns.
- Telegraph duration.
- Recovery duration.
- Movement speed.
- Frequency of optional arena hazards.

Do not make the encounter harder only by making cues unreadably fast or actions unavoidable. The first encounter should teach one mechanic at a time and allow the player to learn from failure.

## 10. Mobile performance

- Keep active enemy count low in the first level.
- Avoid expensive perception checks every frame.
- Use simple colliders and controlled physics interactions.
- Pool repeated effects only if profiling shows allocation spikes.
- Limit simultaneous particles, lights and shadow casters.
- Profile on real Android hardware; do not treat Editor performance as device performance.

No universal enemy polygon or CPU budget is asserted. Measure actual build performance before setting final budgets.

## 11. UI and player feedback

- Use clear health feedback for the Guardian.
- Show a short boss title when the encounter begins.
- Use distinct sound/visual cues for awareness, action wind-up, recovery and resonance opening.
- Ensure important cues are not color-only.
- Keep mobile UI uncluttered and avoid covering the play space.

## 12. Test plan

1. Guardian remains dormant before the arena trigger.
2. Trigger activates the encounter once, not repeatedly.
3. State transitions follow the authored state graph.
4. Telegraph, action and recovery windows are distinguishable.
5. The same action cannot apply repeated unintended hits.
6. Resonance interaction opens the intended gameplay opportunity.
7. Defeat state stops movement, perception and further actions.
8. Encounter completion persists through the save/progression system.
9. Test repeated encounters and app resume on a real Android device.

## 13. Acceptance criteria

The first enemy prototype is accepted when:
- The Guardian has a distinct original appearance and readable behavior.
- It can activate, act, recover and enter a completed state.
- The player has at least one understandable counterplay option.
- Gameplay state remains consistent if an animation is interrupted.
- Performance is measured on the target Android device.
- No external commercial-game assets are included without a valid license.

## 14. Current limitations and next dependency

This is architecture only. No enemy model, rig, animation, AI script, Unity prefab or APK has been created. The future Shardling and Dustbound Sentinel are concepts only. Full implementation requires a compatible Unity Editor workflow and original or properly licensed assets. No paid tool, API, asset pack or Hoosha credit is authorized.

**Decision:** implement and validate one complete Ironstone Guardian prototype before expanding the enemy roster.
