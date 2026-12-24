# Stage 103 — Unexpected Shutdown and Save Recovery Audit

**Repository:** `saberazmand2-create/Black-Myth-Android-Projecto`  
**Branch:** `main`  
**Scope:** Static review of save writes, temporary-file validation, backup recovery, boss snapshot cadence, and Unity application pause/quit callbacks.  
**Code changes:** None.

## 1. Files inspected

- `Assets/Game/Scripts/Save/LocalSaveService.cs`
- `Assets/Game/Scripts/Save/GameSaveData.cs`
- `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`
- `Assets/Game/Scripts/Enemies/BossPoiseController.cs`
- `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`

A proposed `SaveIntegrityValidator.cs` was checked but does not exist in the repository; no such class is assumed by this audit.

## 2. What is already protected

### Staged write validation

`LocalSaveService.WriteSave()` writes JSON to `SavePath + ".tmp"`, then parses and validates that temporary file using the same `TryRead()` validation path before replacing the main save. If validation fails, it attempts to delete the temporary file and leaves the existing main and backup files untouched.

### Backup behavior

Before replacing a valid main save, the service copies it to the backup. When the main save cannot be read, `ReadSaveWithBackup()` tries the backup. The Stage 69 protection also avoids replacing a valid backup with a corrupt main file when a backup was used for recovery.

### Boss snapshot cadence

`BossEncounterPersistence` saves resumable boss state when health, poise, poise-break/recovery state, or phase changes. It also calls `SaveSnapshot()` from `OnApplicationPause(true)` and `OnApplicationQuit()`. Snapshot writes reject defeated bosses, so a zero-health resumable snapshot is not written by this component.

This means the latest successful event-triggered snapshot normally exists before the application lifecycle callback. Pause/quit callbacks provide an additional final save attempt, not the only save opportunity.

## 3. Confirmed limitations

1. **Lifecycle callbacks are not a crash guarantee.** Android may terminate a process without delivering `OnApplicationQuit`, and a pause callback can be interrupted. The game must rely on already completed writes, not assume a final callback always runs.
2. **A validated temporary file is not currently a recovery candidate.** Startup reads the main file and then the backup. It does not inspect `.tmp`. If the process stops after writing and validating the temporary file but before promoting it, the temporary candidate is ignored.
3. **First-save interruption has a weaker fallback.** If no previous valid main/backup exists and the first save is interrupted after the temporary file is written, there may be no recoverable committed save even though a valid temporary file remains.
4. **Promotion is not a single atomic replacement in the current implementation.** The current code deletes the main file and then moves the temporary file. The backup normally protects an existing save during this gap, but a first save has no prior backup.
5. **Synchronous writes can affect frame time.** Boss health/poise events may trigger disk writes during gameplay. The source does not establish how noticeable this is on target Android devices; profiling is required before changing the save cadence.

## 4. Recommendations

- Add a carefully ordered recovery policy for a valid temporary candidate, with explicit precedence among main, temporary, and backup files. Do not blindly prefer an old temporary file over a newer valid backup.
- Consider a platform-compatible atomic replacement strategy only after verifying the exact Unity/.NET API support on the chosen Android target.
- Keep the existing event-driven boss snapshots until profiling demonstrates a performance issue; any batching/debouncing must preserve the acceptable loss window and force a flush on pause.
- Add controlled fault-injection tests in a development build: interruption before temporary validation, after validation, during promotion, and after backup creation.
- Verify recovery on Android hardware and with a deliberately corrupted main save plus valid backup.

## 5. Result

**Static audit: PASS with identified recovery-hardening opportunities.** The current main/backup strategy provides meaningful protection for an existing save, and boss progress is saved during play rather than only on exit. However, the temporary file is not recovered at startup, and application lifecycle callbacks cannot guarantee a final write after abrupt termination.

No source change was made in this stage because recovery precedence and platform-specific file replacement need a deliberate design and tests; an unverified quick patch could select stale progress or weaken backup safety.

## 6. Not tested

Unity compilation, Android runtime, process kill/force-stop behavior, low-storage conditions, file-system interruption, write latency, pause/quit callback delivery, actual main/backup corruption recovery, and device profiling were not tested. This is a static source review only.
