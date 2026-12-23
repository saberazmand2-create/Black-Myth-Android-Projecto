# Stage 73 — Resumable boss encounter persistence

Status: implementation committed and source/documentation files re-fetched for verification. Unity compilation and runtime tests have not been performed.

## Goal

Preserve an unfinished boss encounter across app pause/close, game reload and player respawn. The player still returns to the last checkpoint; the boss resumes with its saved combat progress.

## Save schema 4

- Added `BossEncounterSaveData` and `BossEncounterEntry`.
- Each entry stores a stable encounter ID, current health, current poise, current phase and whether poise is broken.
- `GameSaveData` now uses schema version 4 and includes a boss encounter list.
- `LocalSaveService` accepts schemas 1, 2, 3 and 4.
- Schema 1 and 2 migration creates empty world-progress and boss-encounter collections as required.
- Schema 3 migration preserves its existing world-progress flags and creates an empty boss-encounter collection.
- Boss encounter data is structurally validated, including unique IDs, finite numeric values and phase range 1-3.
- Checkpoint, inventory and world-flag writes preserve the current boss encounter snapshots.
- Boss snapshot writes preserve the checkpoint, player resources, inventory and world flags.

## Runtime integration

### BossEncounterPersistence

File: `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`

- Requires `EnemyHealth`, `BossPoiseController` and `BossPhaseController`.
- Saves after boss health changes, phase changes, poise break/recovery, application pause and application quit.
- Restores health, poise, broken-poise state and phase when world state loads.
- Suppresses save callbacks while applying a snapshot or resetting for player respawn.
- Does not save a zero-health resumable snapshot; the separate Stage 72 defeated flag remains authoritative.
- Failed writes produce a warning; the component does not claim that the snapshot was saved.

### Supporting APIs

- `EnemyHealth.RestoreHealthFromEncounterSave` restores a positive saved health value and publishes health updates.
- `BossPoiseController.RestoreState` restores poise and re-establishes the configured break duration if the saved state was broken.
- `BossPhaseController.RestorePhase` restores the saved phase.
- `AriaDeathRespawnController` calls `BossEncounterPersistence.ResetForPlayerRespawn` for configured bosses, preventing the normal full-health reset from overwriting the encounter snapshot.

## Manual Unity setup

1. On the Guardian root, add `EnemyHealth`, `BossPoiseController`, `BossPhaseController`, `BossEncounterPersistence`, `EnemyWorldPersistence` and `IronstoneGuardianAI` as appropriate.
2. Assign `LocalSaveService` to both persistence components.
3. Give `BossEncounterPersistence` a unique stable ID, e.g. `level_01_echoing_ravine.guardian_encounter`.
4. Keep the Guardian's defeated flag ID identical in `EnemyWorldPersistence` and `LevelFlowController`.
5. Add the Guardian to `AriaDeathRespawnController.enemiesToReset`.
6. Ensure there is only one LocalSaveService instance in the gameplay scene.

## Known scope limits

- Boss position is not saved; player returns to the last checkpoint.
- Attack windups, attack cooldowns, AI state, special-attack selection and exact poise recovery lockout are not saved.
- Poise regeneration between save-triggering events is captured on the next health change or application pause/quit; it is not written every frame.
- A broken poise state resumes with the configured break duration, not its exact remaining time.
- The system currently targets bosses with the required three components and does not automatically add itself to every boss.
- Application pause/quit callbacks are best-effort platform lifecycle hooks; they do not guarantee a write if the operating system terminates the process without a callback.

## Verification

- GitHub accepted the code and documentation commits.
- Files were fetched again after writing.
- Static review checked schema acceptance/migration paths, event subscriptions, respawn integration and brace balance.
- No Unity Editor compile, Play Mode, actual schema-3 migration fixture, save corruption test, application pause/quit test, or Android device test has been performed.
