# Ironstone Guardian — prototype setup

## Components
Add these components to the Guardian root GameObject:
- CharacterController
- EnemyHealth
- BossPoiseController
- BossPhaseController
- BossEncounterPersistence
- EnemyWorldPersistence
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


## Hit reaction system (Stage 36)

- EnemyHealth publishes the received damage amount through HitReceivedWithDamage for animation classification; the existing HitReceived event remains available for compatibility.
- GuardianAnimatorBridge uses a configurable heavy-hit threshold (18 damage by default): lower damage triggers Hit, while damage at or above the threshold triggers HitHeavy.
- A short reaction lock (0.22 seconds by default) prevents repeated hits from constantly restarting the reaction. A heavy hit can replace a light reaction; a light hit cannot replace a heavy reaction.
- AriaCombatController applies stagger before health damage so a hit that breaks normal stagger or boss poise enters the higher-priority stagger state before the ordinary hit-reaction event is handled.
- Animator transition priority must be: defeat, stagger/poise break, heavy hit, then light hit. Actual clips and transitions still require Unity Editor setup and testing.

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


## Defeat and respawn lifecycle (Stage 66)

- When health reaches zero, `EnemyHealth` publishes `Defeated` but keeps the GameObject active for the configurable `Defeat Deactivation Delay` (2.5 seconds by default).
- `GuardianAnimatorBridge` listens to the event and immediately sets `IsDefeated` while clearing movement/attack/stagger flags. The Animator Controller must have a defeat transition with the highest priority and a non-looping defeat clip.
- `IronstoneGuardianAI` cancels active attack warnings, enters its terminal defeated state, disables its CharacterController, and disables only its own AI component. The Animator and bridge remain enabled during the defeat animation.
- After the delay, `EnemyHealth` deactivates the Guardian GameObject. If the player respawns earlier, `ResetForRespawn` cancels the pending deactivation.
- On reset, health and poise are restored, the AI and CharacterController are enabled, and `EnemyHealth.Revived` is published only if the Guardian had actually been defeated.
- The player respawn controller must include this Guardian in its `enemiesToReset` array. The LevelFlowController must have this exact Guardian's EnemyHealth assigned in the Inspector.

### Unity verification

1. Set a defeat clip longer than a short transition and set Defeat Deactivation Delay long enough for it to finish.
2. Defeat the Guardian and confirm the Animator remains active and enters the defeat state.
3. Confirm its CharacterController and AI stop while the defeat animation plays.
4. Wait past the configured delay and confirm the Guardian GameObject deactivates.
5. Defeat the Guardian, then trigger player respawn before the delay expires; confirm deactivation is cancelled and the Guardian resets.
6. Trigger respawn after the Guardian has deactivated; confirm the object reactivates, health/poise restore, and AI/CharacterController resume.
7. Confirm the level objective returns from GuardianDefeated to GuardianEncounter when a defeated Guardian is revived after player death.

No Unity compilation, Animator Controller validation, Play Mode, or Android device test has been performed for Stage 66.


## Event subscription lifecycle (Stage 68)

- `EnemyHealth` now subscribes to `BossPoiseController` events in `OnEnable` and unsubscribes in `OnDisable`.
- `IronstoneGuardianAI` now subscribes to `EnemyHealth.Defeated` and `StaggerTriggered` in `OnEnable`, and removes both handlers in `OnDisable`.
- This matters because the Guardian disables its AI component on defeat while its Animator remains active for the defeat clip. The AI no longer remains registered as a listener while disabled.
- Re-enabling the Guardian AI during respawn establishes one clean set of subscriptions. Defensive unsubscribe-before-subscribe calls prevent duplicate handlers if the component is enabled repeatedly.

### Unity verification

1. Enable and disable the Guardian AI component several times; confirm one defeat/stagger response per event.
2. Defeat the Guardian and confirm the AI disables while the Animator continues the defeat animation.
3. Respawn the Guardian and confirm the AI re-enables and reacts to later stagger events.
4. Confirm boss poise changes still reach EnemyHealth while enabled, and no callbacks are delivered through the disabled EnemyHealth component.

No Unity compilation, Play Mode, or Android device test has been performed for Stage 68.

## Persistent enemy and boss defeat (Stage 72)

- Add `EnemyWorldPersistence` beside `EnemyHealth` on each enemy or boss that must stay defeated after loading a save.
- Assign the scene's `LocalSaveService` when possible. The component can find one in the active scene, but an explicit Inspector reference is preferred.
- Give every enemy a unique, stable `Defeated Flag Id`. Example: `level_01_echoing_ravine.guardian_defeated`.
- For the Guardian, set `EnemyWorldPersistence.Defeated Flag Id` to exactly the same value as `LevelFlowController.Guardian Defeated Flag Id`. The two components intentionally refer to the same objective.
- The component listens for `WorldStateLoaded`; if the flag is true, it restores zero health, notifies defeat listeners, then deactivates the enemy.
- On a normal defeat, it writes the flag. If saving fails, it warns and leaves the defeat non-persistent rather than claiming success.
- `AriaDeathRespawnController` skips enemies whose persistence component confirms a saved defeat. Enemies without this component keep the earlier reset-on-respawn behaviour.
- The level flow restores MechanismActivated, GuardianDefeated, or LevelCompleted from the saved mechanism, Guardian, and completion flags. Encounter-in-progress is not separately persisted in this stage.

### Required Unity checks

1. Add `EnemyWorldPersistence` to the Guardian root beside `EnemyHealth` and assign its save service.
2. Use the same Guardian defeated ID in `EnemyWorldPersistence` and `LevelFlowController`.
3. Add persistence components to ordinary enemies individually, each with a unique ID.
4. Include the Guardian in `AriaDeathRespawnController.enemiesToReset`; its persistent flag must cause the reset loop to skip it after defeat.
5. Defeat the Guardian, die before/after its deactivation delay, and confirm it remains defeated after respawn.
6. Restart the game and confirm the Guardian remains absent and the level objective restores to GuardianDefeated.
7. Test a save failure: the warning should appear and the enemy should remain eligible for reset.
8. Verify a non-persistent enemy still resets on respawn.

No Unity compilation, Play Mode, save-file migration test, or Android device test has been performed for Stage 72.


## هماهنگی ذخیره شکست باس (مرحله ۱۰۱)

- برای نگهبان اصلی، مقدار `EnemyWorldPersistence.Defeated Flag Id` را دقیقاً برابر `level_01_echoing_ravine.guardian_defeated` قرار دهید؛ همین مقدار باید در `LevelFlowController.Guardian Defeated Flag Id` باشد.
- در صورت شکست ذخیره‌سازی اولیه، کنترلر جریان مرحله تا ذخیره موفق پرچم شکست نگهبان، انتقال هدف را متوقف و با فاصله قابل تنظیم دوباره تلاش می‌کند.
- اگر نگهبان قبل از ذخیره موفق Revive شود، تلاش معلق برای ثبت شکست لغو می‌شود.
- `BossEncounterPersistence` وضعیت سلامت/Poise/Phase مبارزه ناتمام را نگه می‌دارد؛ پس از ثبت پرچم شکست، وضعیت نهایی شکست بر Snapshot مبارزه مقدم است.
- برای هر دشمن عادی، شناسه پرچم یکتا و مستقل تعیین کنید؛ شناسه نگهبان را برای دشمن دیگری تکرار نکنید.

این تغییرات هنوز در Unity Editor یا دستگاه Android آزمایش نشده‌اند.

## Resumable boss encounter (Stage 73)

- Add `BossEncounterPersistence` to the Guardian root alongside `EnemyHealth`, `BossPoiseController` and `BossPhaseController`.
- Assign the scene's `LocalSaveService` explicitly when possible.
- Give `Encounter Id` a unique, stable value such as `level_01_echoing_ravine.guardian_encounter`. Do not reuse it for another boss.
- Keep `EnemyWorldPersistence` on the Guardian as well. Its defeated flag is authoritative after the boss is finally defeated; the encounter snapshot is only for an unfinished fight.
- Health and phase changes save a snapshot. Poise break/recovery events also save; ordinary poise regeneration is captured on the next health change or when the app is paused/closed.
- When Aria respawns, the boss is reset and then the saved health, poise and phase are reapplied. The player still returns to the last checkpoint.
- The snapshot does not include boss position, active attack timers, cooldowns, exact poise recovery lockout, or the player's position in the arena.

### Required Unity checks

1. Confirm all four required components are on the same Guardian root.
2. Assign one LocalSaveService and a unique Encounter Id.
3. Ensure EnemyWorldPersistence uses the same Guardian defeated flag as LevelFlowController.
4. Damage the Guardian, pause the app, resume, and confirm health/poise/phase remain consistent.
5. Defeat the Guardian's poise, pause/quit and reload; confirm broken poise state is restored for its configured break duration.
6. Die during an unfinished encounter; confirm player returns to checkpoint while Guardian's saved health/poise/phase are restored.
7. Defeat the Guardian fully; confirm the persistent defeated flag takes precedence over any older encounter snapshot.
8. Test legacy schema-3 data with non-empty world flags; confirm migration to schema 4 preserves those flags.

No Unity compilation, Play Mode, save migration test, application pause/quit test, or Android device test has been performed for Stage 73.
