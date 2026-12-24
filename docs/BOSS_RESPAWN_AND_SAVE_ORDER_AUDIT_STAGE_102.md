# Stage 102 — Boss Respawn and Save Restore Ordering Audit

**Repository:** `saberazmand2-create/Black-Myth-Android-Projecto`  
**Branch:** `main`  
**Scope:** Read-only source audit of checkpoint restore, world-state restoration, persistent enemy defeat, boss encounter snapshots, and player respawn.  
**Code changes:** None.

## 1. Files inspected

- `Assets/Game/Scripts/Save/LocalSaveService.cs`
- `Assets/Game/Scripts/Enemies/EnemyWorldPersistence.cs`
- `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`
- `Assets/Game/Scripts/Enemies/EnemyHealth.cs`
- `Assets/Game/Scripts/Enemies/BossPoiseController.cs`
- `Assets/Game/Scripts/Enemies/BossPhaseController.cs`
- `Assets/Game/Scripts/Enemies/IronstoneGuardianAI.cs`
- `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`
- `Assets/Game/Scripts/Level/LevelFlowController.cs`

## 2. Confirmed restore order

When `AriaDeathRespawnController.RespawnRoutine()` calls `LocalSaveService.RestoreCheckpointForRespawn()`, the service:

1. Reads the selected main or backup save.
2. Restores the checkpoint transform and player resources.
3. Rebinds inventory and restores world-progress, boss-encounter and story snapshots into memory.
4. Sets `HasValidSave`.
5. Invokes `WorldStateLoaded` synchronously.
6. Invokes `StoryStateLoaded` synchronously.

Only after this method returns does the respawn coroutine iterate `enemiesToReset`.

## 3. Persistent defeated boss

The primary Guardian's persistent defeat is protected by two layers:

- `EnemyWorldPersistence` listens to `WorldStateLoaded`, reads its configured defeat flag, sets `IsPersistentlyDefeated`, and calls `EnemyHealth.ApplyPersistentDefeatFromSave()`.
- `ApplyPersistentDefeatFromSave()` sets health to zero and deactivates the enemy GameObject. The persistence component's state remains true even though the component is then disabled.
- The respawn loop checks `IsPersistentlyDefeated` before calling either boss reset or ordinary enemy reset. A true value causes the loop to skip that enemy.
- If the boss encounter persistence callback is also present in the event invocation list, it checks `enemyHealth.IsDefeated` and does not apply an unfinished encounter snapshot over the defeated state.

The event invocation is synchronous. Unsubscribing during a callback does not change the already-running invocation list, but the boss snapshot callback's defeated-health guard prevents it from reviving the boss.

**Conclusion:** With the matching `EnemyWorldPersistence` component and valid configured defeat flag on the Guardian, the audited restore/respawn path does not reset a persistently defeated Guardian.

## 4. Unfinished boss encounter

For an unfinished boss whose persistent defeat flag is false:

1. `WorldStateLoaded` allows `BossEncounterPersistence` to apply the saved encounter snapshot, unless the health component is already defeated.
2. The respawn loop sees that the enemy is not persistently defeated.
3. `ResetForPlayerRespawn()` temporarily suppresses snapshot-save callbacks, resets health and AI runtime state, then reapplies the saved encounter snapshot.
4. The saved health is clamped to at least 1 by `RestoreHealthFromEncounterSave`; poise and phase are restored through their dedicated APIs.

This preserves the intended design: the player returns to the checkpoint while the unfinished boss encounter resumes from its saved health/poise/phase rather than silently returning to full health.

## 5. Level-flow ordering

`LevelFlowController` listens to `StoryStateLoaded`, not `WorldStateLoaded`. Therefore its objective state is restored after world objects and enemy persistence listeners have received the world-state event. The Stage 101 pending defeat-save retry remains the authority for committing the Guardian defeat flag before the level flow advances to `GuardianDefeated`.

## 6. Configuration requirements and limitations

- The Guardian must have `EnemyWorldPersistence` and `BossEncounterPersistence` configured on the same enemy object (or references must resolve correctly).
- The defeat flag ID used by `EnemyWorldPersistence` must exactly match `LevelFlowController.guardianDefeatedFlagId`: `level_01_echoing_ravine.guardian_defeated`.
- The encounter ID must be stable and unique for that boss.
- The Guardian must be included in `AriaDeathRespawnController.enemiesToReset` if it is expected to reset/resume through this respawn loop.
- The audit does not establish that Inspector references or scene objects are actually configured; the repository still has no committed Unity scene or prefab at this point.
- Ordinary enemies still use a single initial save attempt in `EnemyWorldPersistence.HandleDefeated()`; unlike the main Guardian's Stage 101 LevelFlow retry, generic enemies do not have a retry loop after a failed flag write.
- Deleting a save while a persistently defeated enemy is already deactivated does not itself reactivate that object in the same live scene; a fresh scene/session initialization is the safe reset path. This is outside the normal player-respawn path.

## 7. Result

**Source-order audit: PASS for the configured main Guardian path.** No source patch was justified by this audit; changing code without a confirmed defect would add risk.

**Not tested:** Unity compilation, Play Mode, actual event timing in the Editor, Inspector wiring, boss defeat/respawn, save-file write failure, application pause/quit, scene reload, Android build, or physical-device behavior. This is a static source review only.
