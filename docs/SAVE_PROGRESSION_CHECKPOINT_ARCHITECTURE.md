# Save, Progression, Checkpoint & Main Menu Architecture

**Project:** Original third-person Android action-adventure  
**Engine target:** Unity 6 + URP (proposed; not yet implemented)  
**Status:** Architecture proposal only  
**Cost:** $0; no paid services or external API required

## 1. Goals

Provide a reliable single-player loop:
- Start a new game or continue an existing save.
- Save story and gameplay progress locally.
- Restore the player at the latest unlocked checkpoint.
- Keep menu, save data, gameplay and UI responsibilities separate.
- Make save data versionable so future updates can migrate older saves.

This document does not claim that a save system, menu, scene or APK has been built.

## 2. First prototype scope

For the first playable prototype, implement only:
1. One local save slot.
2. New Game and Continue.
3. Three checkpoint identifiers in Level 01.
4. Save on checkpoint activation and safe scene transitions.
5. A simple pause menu with Resume, Restart from Checkpoint and Main Menu.
6. A clear fallback if the save file is missing or invalid.

Do not add cloud saves, accounts, multiple profiles, online features, monetization or analytics in the prototype.

## 3. Main menu flow

Main Menu
- Continue: enabled only when a valid save exists.
- New Game: asks for confirmation before replacing the current slot.
- Settings: audio, graphics preset and control sensitivity (initially basic).
- Credits: project and contributor acknowledgements.

Pause Menu
- Resume
- Restart from Checkpoint
- Settings
- Return to Main Menu (confirm if there is unsaved progress)

The menu must not start gameplay twice if the player taps a button repeatedly. Disable or guard the transition while a scene is loading.

## 4. Checkpoint design for Level 01

Proposed checkpoint IDs:
- `ravine_start`: initial safe platform.
- `echo_hall`: after the crystal interaction puzzle.
- `guardian_arena`: before the guardian encounter.

Checkpoint activation should:
- Confirm the player is inside the activation area.
- Update the active checkpoint ID.
- Save the checkpoint and required progress flags.
- Show a brief, accessible confirmation in the UI.
- Avoid repeatedly writing the same unchanged data every frame.

Respawn restores the player to the active checkpoint, resets temporary encounter state, and preserves permanent progression flags. No graphic defeat presentation is required.

## 5. Save data model

Store only data needed to reconstruct progress. Suggested fields:

| Field | Purpose |
|---|---|
| schemaVersion | Save format version |
| saveSlotId | Stable local slot identifier |
| lastLevelId | Most recently reached level |
| checkpointId | Most recently activated checkpoint |
| storyFlags | Completed story events |
| unlockedItems | Permanently unlocked items |
| playerProgress | Health/energy upgrade progression, if introduced |
| settings | Audio and control preferences |
| savedAtUtc | Diagnostic timestamp |

Do not store transient data such as current animation frame, open menu panel, temporary hit effects or enemy position unless a later design specifically requires it.

## 6. Example data shape

This is an illustrative schema, not a live save file:

```json
{
  "schemaVersion": 1,
  "saveSlotId": "local_01",
  "lastLevelId": "level_01_echoing_ravine",
  "checkpointId": "echo_hall",
  "storyFlags": ["crystal_gate_open"],
  "unlockedItems": [],
  "playerProgress": {
    "maxHealthLevel": 1,
    "maxEnergyLevel": 1
  },
  "settings": {
    "musicVolume": 0.8,
    "effectsVolume": 0.9,
    "cameraSensitivity": 1.0
  },
  "savedAtUtc": "2026-12-18T00:00:00Z"
}
```

The example timestamp is illustrative only; the game must generate the actual save time at runtime.

## 7. Unity code responsibilities

Proposed components/services:
- `SaveData`: serializable data model only.
- `SaveService`: load, validate, write and migrate save data.
- `ProgressionService`: story flags and unlocks.
- `CheckpointController`: activation and checkpoint ID.
- `RespawnController`: restore player at checkpoint.
- `MainMenuController`: menu actions and navigation.
- `PauseMenuController`: pause/resume and pause UI.
- `SceneTransitionService`: guarded scene transitions.

Keep UI button handlers thin: they request an action from a service rather than directly editing save-file contents.

## 8. Local storage and reliability

For the initial offline prototype, use Unity's persistent application data directory rather than the project folder or temporary cache.

Recommended write strategy:
1. Serialize a complete snapshot.
2. Write to a temporary file.
3. Flush/close the file.
4. Replace the previous save using a platform-safe strategy.
5. Keep one previous backup where practical.

If the platform or filesystem does not support an atomic replacement operation, use a recoverable two-file strategy and validate before selecting the newest usable copy.

Never write the save every frame. Save after checkpoint activation, meaningful progression changes, settings changes, and before a deliberate return to the main menu.

## 9. Validation and recovery

On load:
- Check that the file exists and can be parsed.
- Check schema version and required fields.
- Confirm level and checkpoint IDs are known.
- Clamp settings to valid ranges.
- Reject malformed or impossible values safely.
- If invalid, try the backup.
- If no valid save exists, offer New Game without crashing.

Do not silently overwrite a damaged save. Explain that the save could not be read and ask the player before starting a replacement.

## 10. Version migration

Every saved file has a `schemaVersion`.
When the format changes:
- Add a migration step from each supported older version.
- Preserve fields that remain valid.
- Assign safe defaults to new fields.
- Validate the migrated result before writing it.
- Keep a backup before migration.

Do not assume that changing a C# class automatically upgrades existing JSON files.

## 11. Mobile UX and accessibility

- Large touch targets and readable labels.
- Support common Android aspect ratios and safe areas.
- Pause gameplay when the pause menu is open.
- Avoid tiny confirmation dialogs.
- Provide visible feedback while loading or saving.
- Do not rely on color alone to communicate save status.
- Prevent accidental New Game replacement with a confirmation step.

## 12. Test plan

1. First launch: Continue is disabled; New Game works.
2. Activate each checkpoint and restart the app; the latest checkpoint is restored.
3. Complete the crystal gate interaction; the story flag persists.
4. Open pause menu; gameplay pauses; Resume restores it.
5. Return to menu and Continue; progress is restored.
6. Simulate a missing or malformed save; the game offers safe recovery.
7. Test a save created by the previous schema version after a migration is added.
8. Test repeated taps during scene transitions.
9. Test on a real Android device; editor simulation alone is not sufficient.

## 13. Performance and privacy

The save payload should remain small. Do not introduce a database for this prototype. Keep saves local and do not transmit player data. Cloud synchronization can be evaluated later only if there is a clear need, an appropriate privacy design and explicit approval for any paid service.

## 14. Acceptance criteria

The prototype is accepted when:
- A new game can be started.
- Checkpoints persist across app restarts.
- Continue restores the correct level and checkpoint.
- Pause and resume work reliably.
- A damaged save does not crash the game or get silently overwritten.
- The system has a documented schema version and a migration approach.

## 15. Current limitations and next dependency

This is a design document only. No Unity scene, C# implementation, save file, menu artwork or APK has been created. Full Unity Editor setup and reliable device builds still require a compatible computer or a verified cloud build workflow. No paid tool, API or Hoosha credit is authorized by this document.

**Decision:** approve this architecture as the starting design for the first offline prototype; verify implementation on a real Android device before expanding the save system.
