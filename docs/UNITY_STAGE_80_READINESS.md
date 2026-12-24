# Stage 80 — Unity Editor Readiness

## Scope

Technical preparation for the first real Unity Editor session. This stage updates documentation and aligns the quest journal runtime text with the project's English-only language decision. It does not claim that Unity has been installed, imported, compiled, or tested.

## Repository facts confirmed during this stage

- Editor version recorded in `ProjectSettings/ProjectVersion.txt`: `6000.7.0f1`.
- `Packages/manifest.json` still has an empty dependencies object. No package version was guessed or manually pinned in this stage.
- The previous first-run checklist incorrectly stated 45 C# scripts; the Stage 79 repository inventory counted 57 tracked `.cs` files.
- At the Stage 79 inventory, there were no tracked `.unity` scenes, `.prefab` files, `.asset` files, or `.meta` files.
- Unity Editor import, C# compilation, URP setup, Android build, and device tests remain unperformed.

## Changes made

1. Updated `docs/FIRST_UNITY_EDITOR_RUN.md`:
   - Corrected the script count to 57, with a reminder to recount at import time.
   - Clarified missing tracked metadata.
   - Added the English-only runtime UI rule and repository baseline.
2. Updated `docs/UNITY_PROJECT_SETUP.md` with the English-only runtime language requirement and a reminder that not all runtime strings have been audited.
3. Updated `Assets/Game/Scripts/UI/QuestJournalController.cs`:
   - Replaced the Persian player-facing journal title, status labels, objective names, story-event labels, and fallback text with English.
   - Re-fetched the file and confirmed that no Persian-script characters remain in this file.

## Verification

- All three modified files were fetched again from the default branch after the writes.
- GitHub code search for several of the replaced Persian phrases returned no results.
- The verification above is not a complete scan of all runtime C# strings. Other UI scripts and interactable prompt sources still require a repository-wide audit.
- No Unity compile, Play Mode, scene wiring, Android build, or device test was run.

## Next Editor gate

When a compatible Windows/macOS/Linux desktop with Unity Hub is available:
1. Install Editor 6000.7.0f1 with Android Build Support, SDK/NDK Tools, and OpenJDK.
2. Open the repository and let Unity import it.
3. Resolve uGUI and URP using Package Manager versions compatible with the locked Editor; commit the generated manifest/lock changes only after successful resolution.
4. Inspect the Console and fix compile errors in order.
5. Create the first scene and UI hierarchy in the Editor, then wire references using the setup documents.
6. Build and test a minimal Android development build on the target phone.

**Stage 80 status: documentation updated and quest journal language corrected; Unity readiness is prepared but not yet validated by the Editor.**
