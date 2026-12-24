# Stage 82 — Dependency and Compatibility Audit

## Scope

Read-only review of the current Unity C# source and cross-script contracts, followed by two targeted fixes where the audit found concrete runtime consistency defects. This is a source review only; it is not a Unity compilation or runtime test.

## Main dependency paths reviewed

- `LocalSaveService` with `GameSaveData`, inventory, world progress, boss encounter, and story progress data.
- `LevelFlowController` with `ResonanceGate`, `EnemyHealth`, and `LocalSaveService`.
- `AriaInteractionController` with `IPlayerInteractable`, `AriaPlayerInput`, and `InteractionPromptHUD`.
- `BossEncounterPersistence` with `EnemyHealth`, `BossPoiseController`, `BossPhaseController`, `IronstoneGuardianAI`, and `LocalSaveService`.
- `QuestObjectiveMarkerController` and `QuestNotificationController` with the level-flow state events.

## Confirmed fixes

### 1. Boss poise snapshots were not saved on ordinary poise changes

**Finding:** `BossEncounterPersistence` subscribed to `PoiseBroken` and `PoiseRecovered`, but not `BossPoiseController.PoiseChanged`. Therefore intermediate poise damage could be lost if the application paused or closed before the poise-break/recovery event.

**Fix:** Added a `PoiseChanged(float currentPoise, float maximumPoise)` subscription and handler. The handler saves a boss snapshot while the snapshot is not being applied and the boss is not defeated. The subscription is removed in `OnDisable`.

**Verification:** Re-fetched the modified file from GitHub and confirmed both subscription and handler are present.

### 2. Respawn restore could retain an inventory snapshot different from the selected save file

**Finding:** `RestoreCheckpointForRespawn` reads the main save or backup file and restores world, boss, and story progress, but did not rebind the inventory service to the inventory contained in the selected file. If the backup was selected, the in-memory inventory could remain inconsistent with the restored save snapshot.

**Fix:** Added `BindInventory(data.inventory)` during checkpoint restore, before world/story restoration events are raised.

**Verification:** Re-fetched the modified file from GitHub and confirmed the inventory rebind is present.

## Other source-contract checks

- The interaction controller and HUD use matching prompt event/property and input methods.
- The level flow controller uses save-service methods and events present in the inspected service source.
- Boss persistence calls restore/save methods present on the corresponding health, poise, phase, and save-service classes.
- The save data model exposes schema version 5 and the inventory, world, boss, and story data members referenced by the save service.

These checks support source-level consistency but do not prove that every source file compiles together.

## Remaining validation

- No Unity Editor compile was performed.
- No Play Mode, scene, Inspector reference, Animator, UI, or Android device test was performed.
- The full 57-script set has not been compiled as a single Unity project.
- Unity-generated metadata, package resolution, and scene/prefab references remain unverified.
- A full compiler pass is still required on a desktop Unity Editor installation.

**Stage 82 status: two concrete source-level defects fixed and verified on GitHub; full Unity compilation remains pending.**
