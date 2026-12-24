# Stage 88 — Animation and Combat Synchronization Audit

## Scope

Reviewed:
- `Assets/Game/Scripts/Animation/AriaAnimatorBridge.cs`
- `Assets/Game/Scripts/Animation/GuardianAnimatorBridge.cs`
- `Assets/Game/Scripts/Combat/AriaCombatController.cs`
- `Assets/Game/Scripts/Enemies/IronstoneGuardianAI.cs`
- `Assets/Game/Scripts/Enemies/EnemyHealth.cs`
- `Assets/Game/Scripts/Enemies/BossPhaseController.cs`
- `Assets/Game/Scripts/Enemies/BossPoiseController.cs`
- `Assets/Game/Scripts/Animation/ANIMATION_SETUP.md`

## Confirmed finding and correction

### Cancelled Guardian attack telegraphs could remain queued in Animator

The Guardian AI exposes `AttackCancelled` and `SpecialAttackCancelled` events when a normal or special attack windup is interrupted. The animation bridge previously subscribed to the telegraph and resolved events, but did not clear the pending Animator trigger when the AI cancelled a windup. A trigger not yet consumed by an Animator transition could therefore play after the gameplay attack had already been cancelled.

Correction in `GuardianAnimatorBridge.cs`:
- Subscribe/unsubscribe to `AttackCancelled`.
- On normal attack cancellation, reset the `AttackTelegraph` trigger.
- Use a dedicated `HandleSpecialAttackCancelled` handler.
- On special attack cancellation, reset `SpecialAttackTelegraph` and clear `SpecialAttackType`.
- Keep resolved-event handling separate from cancellation handling.

The animation setup guide now documents the cancellation behavior and the need to verify transitions return to the current AI state.

## Other reviewed behavior

- Aria's bridge reads movement, grounded, dodge, attack, guard, combo-step and defeat state from gameplay components.
- Aria's jump, hit and parry reactions are event-driven and their event subscriptions are removed on disable.
- Guardian defeat immediately sets the defeat Animator state and clears ordinary attack/hit/stagger state.
- Guardian ordinary hit reactions are suppressed while staggered or poise-broken; a heavy reaction may replace a light reaction but not the reverse during the reaction lock.
- AI event signatures for attack telegraph, cancellation, resolution, special telegraph, special cancellation and defeat were checked against the bridge handlers.
- Aria's attack impact remains timer-driven through `hitMoment`; it is not yet synchronized by Animation Events. Existing timing values remain placeholders until real clips are authored and tuned.
- No additional source-level defect was confirmed in the reviewed animation bridge and combat timing paths.

## Files changed

1. `Assets/Game/Scripts/Animation/GuardianAnimatorBridge.cs`
2. `Assets/Game/Scripts/Animation/ANIMATION_SETUP.md`

Both were fetched again after updating; the event subscriptions, cancellation handlers, trigger resets and documentation text were verified.

## Verification limits

This was a source review and GitHub content verification only. No Unity compilation, Animator Controller creation, clip import, transition configuration, Animation Event setup, Play Mode test, or Android device test was performed. Real animation timing, transition priority, interruption behavior and visual quality still require Unity Editor testing.
