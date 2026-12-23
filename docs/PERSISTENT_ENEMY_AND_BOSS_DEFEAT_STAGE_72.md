# Stage 72 — Persistent enemy and boss defeat

Status: implementation committed and source files re-fetched from GitHub. Unity compilation and runtime tests have not been performed.

## Goal

Extend schema-3 world flags so defeated enemies and the Guardian remain defeated after save loading and player respawn, while preserving the existing reset behaviour for enemies that are not configured for persistence.

## Changes

### 1. EnemyWorldPersistence

File: `Assets/Game/Scripts/Enemies/EnemyWorldPersistence.cs`

- Added a reusable component requiring `EnemyHealth`.
- Uses a stable, serialized defeated-flag ID and an optional `LocalSaveService` reference.
- Subscribes to `EnemyHealth.Defeated` and `LocalSaveService.WorldStateLoaded`.
- Saves the defeat flag on a normal defeat.
- If the flag is active after loading, restores the enemy to zero health, emits the defeat event for AI/animation listeners, and deactivates the GameObject.
- A failed save logs a warning and does not mark the enemy as persistently defeated.

### 2. EnemyHealth save restoration

File: `Assets/Game/Scripts/Enemies/EnemyHealth.cs`

- Added `ApplyPersistentDefeatFromSave()`.
- Cancels any pending deactivation routine, sets health and stagger to zero, publishes health/stagger updates, and publishes `Defeated` when needed.
- Deactivates the enemy after listeners have received the event.

### 3. Respawn protection

File: `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`

- The respawn reset loop checks `EnemyWorldPersistence.IsPersistentlyDefeated`.
- Enemies with a saved defeat are skipped and are not revived by `EnemyHealth.ResetForRespawn()`.
- Enemies without the persistence component retain the previous reset-on-respawn behaviour.

### 4. Guardian and level objective state

File: `Assets/Game/Scripts/Level/LevelFlowController.cs`

- Added references/IDs for the save service, mechanism-open flag, Guardian-defeated flag, and level-completed flag.
- Restores the objective state as Exploring, MechanismActivated, GuardianDefeated, or LevelCompleted when world state is loaded.
- Saves Guardian defeat and level completion.
- Does not persist the transient GuardianEncounter state in this stage.
- The Guardian's `EnemyWorldPersistence` flag ID must exactly match `LevelFlowController.guardianDefeatedFlagId`.

### 5. Setup documentation

Updated `Assets/Game/Scripts/Enemies/ENEMY_SETUP.md` with Inspector setup and a Unity verification checklist.

## Save compatibility

- No save schema change; schema version remains 3.
- Uses the existing boolean world-progress flags.
- No migration is required.

## Manual Unity setup required

1. Add `EnemyWorldPersistence` to the root of each enemy/boss that must remain defeated.
2. Assign `LocalSaveService` explicitly when possible.
3. Give each enemy a unique, stable flag ID.
4. For the Guardian, use the same flag ID in `EnemyWorldPersistence` and `LevelFlowController`.
5. Keep the Guardian in `AriaDeathRespawnController.enemiesToReset`; the persistence check prevents it from being revived after a saved defeat.
6. Assign the exact Guardian `EnemyHealth` to `LevelFlowController`.

## Verification and limitations

- GitHub accepted the source/documentation commits.
- Modified source files were fetched again for content verification.
- Static review checked the intended event and respawn flow; this is not a compiler test.
- No Unity Editor compile, Play Mode test, save/reload test, injected save-failure test, or Android device test has been performed.
- Ordinary enemies only persist if the component is added to them and their IDs are unique.
- This stage persists the Guardian defeat and level completion flags; it does not persist boss health/phase during an unfinished encounter, arbitrary arena object states, enemy positions, or transient combat state.
