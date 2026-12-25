# Local save and checkpoint setup

## Add the save service
1. Create a persistent scene object named LocalSaveService.
2. Add the LocalSaveService component.
3. Assign Aria's root Transform, AriaHealth and AriaEnergy in the Inspector.
4. Keep one service instance in the gameplay scene.

## Add a checkpoint
1. Create a checkpoint object with a Collider and enable Is Trigger.
2. Add CheckpointBeacon.
3. Give it a unique ID such as ravine_start, echo_hall or guardian_arena.
4. Add a child Transform named SpawnPoint and place it at the safe respawn position.
5. Assign that Transform to Spawn Point.
6. Ensure Aria has the Player tag and a Collider/CharacterController.

## Behaviour
- Entering a checkpoint trigger writes the local save.
- The save stores checkpoint position/rotation, health and energy.
- On the next gameplay scene start, the service restores those values.
- A backup file is retained before replacing an existing save.
- Save data stays on the device in Unity's persistent data directory.

## Current prototype limits
- One local save slot. Schema version 5 stores inventory, world progress, resumable boss encounter snapshots, mission progress and one-time story-event markers; versions 1-4 are migrated in memory and written as version 5 on the next successful save.
- Checkpoint position and rotation are saved as world-space values; scene geometry must remain compatible. Loaded rotations are checked for finite, non-zero components and normalized before being applied.
- World progress is stored as stable boolean flags. The Echoing Ravine ResonanceGate uses level_01_echoing_ravine.mechanism_open. Stage 71 also adds persistent collection for energy pickups and optional open/closed state for doors. Enemy defeat state and scene transitions use separate integrations; resumable boss snapshots and mission/story progress are stored in dedicated data collections.
- Assign the project's ItemCatalog asset to the Inventory section of LocalSaveService. Without a valid catalog, inventory add/remove operations are rejected; loaded entries are retained.
- Access runtime inventory through LocalSaveService.Inventory. Successful inventory changes trigger an immediate save while preserving the current saved checkpoint and player resource snapshot.
- Unknown item IDs are retained in the save data and are not silently deleted during load or subsequent inventory snapshots.
- Do not put multiple LocalSaveService instances in the same scene.
- Unity compilation and Android device testing are still required.

## Player defeat and respawn

1. Add AriaDeathRespawnController to Aria's root.
2. Assign AriaHealth, AriaPlayerMotor, AriaPlayerInput and LocalSaveService.
3. Optionally assign a safe Fallback Spawn Point for a new game without a save.
4. Set Respawn Delay, Health On Respawn and Energy On Respawn.
5. Add any enemies that should reset after player respawn to Enemies To Reset.
6. Ensure each listed enemy has both IronstoneGuardianAI and EnemyHealth.

When Aria's health reaches zero, movement is disabled, all incoming mobile input is blocked, and any active player combo is cancelled. The controller
then restores the saved checkpoint and configured health/energy amounts. Input is re-enabled after respawn setup completes. If no
valid save exists, it uses the fallback spawn point and restores the configured
resource amounts. Listed guardian enemies are reactivated and reset.

The prototype does not yet show a defeat screen, play a death animation, reset
all enemy types, or persist enemy defeat/arena progression. Those need scene and
gameplay integration and device testing.

## Backup integrity correction (Stage 69)

- Before copying the current main save over the backup, LocalSaveService now validates the main file with the same schema, checkpoint, numeric, rotation and inventory-structure checks used during loading.
- If the main file is invalid but the existing backup is valid, the backup is preserved instead of being overwritten by corrupt data. This also covers direct checkpoint saves, which may call WriteSave without first attempting a load.
- Every new save is first written to the temporary file and parsed/validated with the normal schema, checkpoint, numeric, rotation and inventory checks. If temporary validation fails, the current main save and backup are left untouched.
- If the main file is valid, it remains the source for the next backup as before.
- This protects the last known-good backup during this failure case. It does not make the file replacement fully atomic on every platform; Unity Editor and Android testing are still required.

## Save deletion and recovery cleanup (Stage 105)

- DeleteLocalSave removes the main save, backup and staged temporary file (`aria_save.json.tmp`).
- It also clears the in-memory recovery-source marker before resetting the runtime progress snapshots.
- This prevents a leftover temporary candidate from being selected again after the user intentionally deletes local progress.
- If filesystem deletion fails, the service logs the error; a complete deletion is not claimed. Unity and Android failure-path testing remains required.

## Temporary-save recovery (Stage 104)

- Startup still gives priority to a valid main save. If the main file is missing or invalid, the service validates both `aria_save.json.tmp` and `aria_save.json.bak`.
- If only one recovery candidate is valid, it is selected. If both are valid and both timestamps parse, the newer `savedAtUtc` wins. If timestamps tie or either timestamp is missing/invalid, the backup wins as the conservative previously committed copy.
- When the temporary candidate wins, the service attempts to copy it to the main path without deleting the temporary file first. The backup is left untouched. If promotion fails, the parsed temporary data is still used in memory and the temporary file is retained for another startup attempt.
- A recovery-source flag prevents the next successful save from copying a corrupt main file over a valid backup. A successful new save clears that flag.
- This is best-effort recovery, not a fully atomic filesystem transaction. A process interruption during copy/promotion, storage failure, and platform-specific file semantics still require fault-injection and Android device tests.

## Persistent world progress (Stage 70)

- GameSaveData schema 3 adds WorldProgressData without removing checkpoint, resource or inventory fields.
- Version 1 and version 2 saves are accepted and migrated in memory. Older saves start with an empty world-progress list; the next successful save writes schema 3.
- LocalSaveService.GetWorldFlag(id) reads a saved boolean flag.
- LocalSaveService.SetWorldFlag(id, value) saves a flag while preserving the saved checkpoint, resources and inventory.
- Flag IDs use the same stable lowercase ID rules as inventory IDs. Duplicate and malformed flag entries make a save invalid so a valid backup can be used.
- WorldStateLoaded is raised after load, after a no-save reset, after save deletion and after checkpoint restore so world objects can reapply their saved state.
- ResonanceGate reads and writes level_01_echoing_ravine.mechanism_open. Assign LocalSaveService and keep the default stable flag ID unless the project intentionally changes it.
- Unity compile, Play Mode, legacy-save migration and Android persistence tests remain outstanding.

## Resumable boss encounters (Stage 73)

- GameSaveData schema 4 adds a list of boss encounter snapshots while preserving checkpoint, resources, inventory and schema-3 world flags.
- Versions 1-3 are accepted. Legacy saves receive an empty boss encounter list; schema-3 world flags are preserved during migration.
- Each snapshot uses a unique stable encounter ID and stores boss health, poise, current phase and whether poise is broken.
- Attach `BossEncounterPersistence` to the same root GameObject as `EnemyHealth`, `BossPoiseController` and `BossPhaseController`.
- Health changes, phase changes, poise-break/recovery events, application pause and application quit trigger a snapshot save. Poise regeneration between events is captured on the next health change or app pause/quit.
- On load, the saved health, poise and phase are restored. On player respawn, the boss is reset first and its saved encounter snapshot is reapplied.
- Keep the Guardian's encounter ID unique and stable. The separate `EnemyWorldPersistence` defeated flag remains authoritative after a final boss defeat.
- This stage does not save in-progress attack windups, cooldown timers, exact poise recovery lockout, boss position, or player position during an encounter. Respawn still returns the player to the last checkpoint.
- Unity compile, save migration, app pause/quit, boss reload and Android device tests remain outstanding.

## Persistent pickups and doors (Stage 71)

- CrystalEnergyPickup uses a unique world flag and hides itself when that flag is active. Its energy reward and collection flag are saved in one save-file write through SetWorldFlagAndEnergy.
- The pickup restores its previous in-memory energy if the save write fails, so a failed transaction does not consume the crystal.
- SetWorldFlagAndEnergy updates only the saved energy value alongside the world flag. It preserves the saved checkpoint position, health snapshot and inventory.
- WorldDoorInteractable supports optional persistence. Give each persistent door a unique ID; an empty ID leaves the door session-only. The door changes state only after its flag is saved successfully.
- Assign one LocalSaveService in the scene. The objects can auto-find it, but explicit Inspector references are recommended.
- Stable IDs must not be reused by different objects or casually renamed after release.
- This stage adds code and setup documentation only. Unity compile, Play Mode, reload, save-failure and Android device tests have not been performed.


## Mission and story progress (Stage 74)

- GameSaveData schema 5 adds `StoryProgressData`, preserving the existing checkpoint, player resources, inventory, world flags and boss snapshots.
- Versions 1-4 are accepted. Schemas 1-2 receive empty world progress, schemas 1-3 receive empty boss snapshots, and schemas 1-4 receive empty story progress. Existing data from newer legacy schemas is preserved during migration.
- Mission records store a stable mission ID, lifecycle status (NotStarted, Active, Completed or Failed) and the current objective ID.
- Story-event markers store stable IDs only. They can prevent an event or dialogue trigger from being replayed, but this stage does not contain dialogue text, cutscene assets or a branching narrative engine.
- `LocalSaveService.TryGetMissionProgress`, `SetMissionProgress`, `HasHandledStoryEvent` and `MarkStoryEventHandled` provide the runtime API.
- Echoing Ravine's main mission is connected to the level flow. Its current objective is updated as the player activates the mechanism, reaches the Guardian encounter, defeats the Guardian and reaches the exit.
- Existing world flags remain the primary source for mechanism, Guardian-defeat and level-completion state. Mission progress is used as a fallback when those flags are unavailable, and older valid saves are backfilled with the matching mission objective.
- Stable IDs must not be casually renamed after release. Use unique IDs for each mission, objective and one-time event.
- Unity compilation, migration fixtures for schemas 1-4, save corruption tests, Play Mode and Android device tests remain outstanding.


## Quest journal UI (Stage 75)

- `QuestJournalController.cs` reads mission and handled-story-event snapshots from LocalSaveService and renders an English journal into a standard Unity UI Text component.
- The UI refreshes after story data loads, mission/story progress is saved, and LevelFlowController changes state.
- Public `ToggleJournal`, `ShowJournal`, `HideJournal` and `RefreshJournal` methods can be connected to Unity Buttons or called by other UI code.
- The controller must live on an active GameObject outside the optional journal panel. Otherwise hiding the panel would also disable the controller that reopens it.
- See `Assets/Game/Scripts/UI/QUEST_JOURNAL_SETUP.md` for Canvas, Scroll View, Text and Button wiring.
- This stage adds the controller and setup documentation only. It does not create the Canvas/panel/prefabs or test the layout on device.


## Quest notifications (Stage 76)

- `QuestNotificationController.cs` displays queued objective and level-state notifications using standard Unity UI Text and CanvasGroup.
- It listens to `LevelFlowController.StateChanged` for real transitions and `StateRestored` to silently synchronize after loading a save.
- Keep the controller on an always-active GameObject outside the toast panel. The panel itself may be disabled between messages.
- `ShowNotification(string)` is available to other gameplay systems for custom messages.
- See `Assets/Game/Scripts/UI/QUEST_NOTIFICATION_SETUP.md` for Inspector wiring and layout notes.
- No actual Canvas/panel/prefab or Android layout test is included in this code stage.
