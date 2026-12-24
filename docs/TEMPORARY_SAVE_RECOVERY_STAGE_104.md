# Stage 104 — Temporary Save Recovery

**Repository:** `saberazmand2-create/Black-Myth-Android-Projecto`  
**Branch:** `main`  
**Scope:** Implement deterministic startup recovery for a validated temporary save while preserving the previous backup.  
**Code changes:** Yes — `LocalSaveService.cs`; save setup documentation updated.

## 1. Recovery precedence

The save service now evaluates candidates in this order:

1. A valid main save always wins. It is the committed save.
2. If the main save is missing or invalid, the service validates both the temporary file (`aria_save.json.tmp`) and backup (`aria_save.json.bak`).
3. If only one recovery candidate is valid, that candidate is selected.
4. If both are valid and both `savedAtUtc` values parse successfully, the newer timestamp wins.
5. If timestamps are equal, or either timestamp is missing/invalid, the backup wins as the conservative previously committed recovery point.

A timestamp is used only to compare two already validated candidates. It does not make an invalid save acceptable.

## 2. Temporary-file promotion

When the validated temporary candidate wins:

- The parsed data is returned for normal load/respawn handling.
- The service attempts to copy the temporary file to the main path using overwrite mode.
- It does not delete the temporary file before the copy.
- The backup is not modified during recovery.
- If promotion fails, the already parsed data remains usable in memory and the temporary file is retained for a later recovery attempt.

This reduces the previous first-save recovery gap and can recover a completed staged write interrupted before promotion.

## 3. Backup protection

The previous backup-only flag was generalized to a recovery-source flag. If the service loaded from either the backup or temporary recovery candidate, the next save does not copy a potentially corrupt main file over the valid backup. A successful new save clears the flag.

The existing direct-checkpoint-save safeguard remains: when no recovery source was selected, WriteSave independently validates the current main and backup before deciding whether the backup can be replaced.

## 4. Static scenario review

| Main | Temporary | Backup | Expected selection |
|---|---|---|---|
| Valid | Any | Any | Main |
| Missing/invalid | Valid | Missing/invalid | Temporary |
| Missing/invalid | Missing/invalid | Valid | Backup |
| Missing/invalid | Valid newer timestamp | Valid older timestamp | Temporary |
| Missing/invalid | Valid older timestamp | Valid newer timestamp | Backup |
| Missing/invalid | Valid | Valid, equal/unusable timestamp | Backup |
| Missing/invalid | Invalid | Invalid | No save; normal new-game fallback |

## 5. Files changed

- `Assets/Game/Scripts/Save/LocalSaveService.cs`
- `Assets/Game/Scripts/Save/README.md`
- `docs/TEMPORARY_SAVE_RECOVERY_STAGE_104.md`

No save schema version change was required. The persisted data structure remains schema 5.

## 6. Remaining limitations and tests

- This does not claim fully atomic replacement. File-copy semantics and interruption behavior must be tested on the actual Unity/Android target.
- A failure during promotion may leave a partially copied main file; the retained temporary file and backup remain recovery candidates on the next launch, but this needs fault-injection verification.
- Timestamp ordering assumes the device clock and saved timestamps are sufficiently trustworthy. Equal or unusable timestamps deliberately fall back to the backup.
- Unity compilation, Edit Mode/Play Mode tests, first-save interruption, interruption during promotion, corrupt-main recovery, low-storage behavior, and Android device testing have not been performed.

**Result:** Source-level implementation and documentation are committed. Runtime recovery is not yet verified in Unity or on Android.
