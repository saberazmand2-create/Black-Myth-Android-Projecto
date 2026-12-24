# Stage 81 — Runtime Language Audit

## Goal

Align player-facing runtime UI with the project's confirmed English-only language scope. Persian may remain in developer documentation, but must not be displayed to players.

## Files audited

The following runtime UI scripts were inspected for Persian-script text:
- `Assets/Game/Scripts/UI/AriaResourceHUD.cs`
- `Assets/Game/Scripts/UI/AriaTargetLockHUD.cs`
- `Assets/Game/Scripts/UI/BossHUDController.cs`
- `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`
- `Assets/Game/Scripts/UI/LevelObjectiveHUD.cs`
- `Assets/Game/Scripts/UI/QuestJournalController.cs`
- `Assets/Game/Scripts/UI/QuestNotificationController.cs`
- `Assets/Game/Scripts/UI/QuestObjectiveMarkerController.cs`

The following gameplay and interaction sources were also inspected because they can supply player-facing prompts or state:
- `Assets/Game/Scripts/Abilities/AriaInteractionController.cs`
- `Assets/Game/Scripts/Abilities/CrystalEnergyPickup.cs`
- `Assets/Game/Scripts/Abilities/ResonanceGate.cs`
- `Assets/Game/Scripts/Abilities/ResonanceInteractable.cs`
- `Assets/Game/Scripts/Abilities/WorldDoorInteractable.cs`
- `Assets/Game/Scripts/Level/LevelFlowController.cs`

## Findings and changes

Persian player-facing strings were found in three UI scripts:

1. `BossHUDController.cs`: attack warning, attack labels, and boss phase label.
2. `LevelObjectiveHUD.cs`: objective text and completion message.
3. `QuestNotificationController.cs`: objective, encounter, return, and mission-completion notifications.

All identified strings in these three files were converted to English. Each modified file was fetched again from GitHub after the update, and the returned content was checked for Persian-script characters.

The other inspected files listed above contained no Persian-script characters in their current source text.

## Scope limitation

This was a focused audit of the runtime UI and the interaction/level sources most likely to supply player-facing text. It was **not** a complete scan of all 57 C# files. Other runtime scripts, dynamically supplied text, future assets, and text stored in Unity scenes or prefabs still need review. The repository currently has no tracked Unity scenes or prefabs, so those cannot yet be audited.

## Verification status

- Three runtime UI files updated.
- All three updated files re-fetched from GitHub.
- Persian-script check passed for each modified file.
- No Unity Editor compile, Play Mode, UI rendering, font, localization, or Android device test was performed.
- English wording has been reviewed as source text only; visual layout and line wrapping still require Editor testing.

**Stage 81 status: focused runtime UI language audit completed; complete repository-wide language certification remains open.**
