# Stage 91 — First Unity Editor Session Plan

Date: 2026-12-24
Status: preparation and repository review only; no Unity Editor session performed.

## Goal

Prepare a safe, ordered first desktop Unity session without pretending that the project has compiled, imported, or run. This stage is designed to be completed from the phone through repository review and documentation.

## Repository facts verified for this stage

- Editor version recorded in `ProjectSettings/ProjectVersion.txt`: `6000.7.0f1`.
- `Packages/manifest.json` currently contains an empty dependencies object.
- Existing runtime UI scripts use `UnityEngine.UI`; uGUI availability must be confirmed in Package Manager before treating the first compile result as a code baseline.
- URP is the intended render pipeline, but no URP package version or pipeline assets are currently committed.
- The repository still has no committed Unity scene, prefab, ScriptableObject asset, or `.meta` files (last inventory was Stage 90; recount on the first Editor import).
- `Assets/Editor/InitialInventoryAssetGenerator.cs` provides the menu command `Eldara/Inventory/Create Initial Data Assets`.
- `Assets/Editor/InventoryValidationChecks.cs` provides `Eldara/Inventory/Run Validation Checks`.
- The inventory generator's numeric category and rarity values were compared with the current enums in `ItemDefinition.cs`; the values match the declared enum indices.
- The existing workflow in `.github/workflows` is a Pages deployment workflow, not a Unity compilation or Android build workflow.

## First desktop session — required order

### Gate 0: preserve the baseline

1. Confirm the repository is clean or record any intentional uncommitted changes before starting.
2. Clone the default branch and retain the current project version.
3. Do not upgrade Unity during the first import.

### Gate 1: install the matching Editor

Install Unity Editor `6000.7.0f1` through Unity Hub on a supported desktop. Include Android Build Support, Android SDK & NDK Tools, and OpenJDK. Prefer the toolchain versions supplied by that Editor installation.

### Gate 2: import and resolve the required UI dependency

1. Open the repository root as a Unity project.
2. Allow the initial import and Package Manager resolution to finish.
3. Open Window > Package Manager and verify that the Editor-compatible uGUI Core Package (`com.unity.ugui`) is installed and available.
4. If it is absent, install the released version offered as compatible by this exact Editor. Do not guess or manually pin a version.
5. Wait for package resolution and script recompilation to finish.
6. Record the resolved package version and commit Unity's generated manifest/lock-file changes after confirming the project remains consistent.

**Reason:** runtime scripts reference `UnityEngine.UI`; a compile result taken before resolving this required dependency may report missing UI types and would not be a clean baseline.

### Gate 3: first meaningful compile baseline

1. Open Window > General > Console.
2. Capture the earliest complete red error, including file path and line number. Keep warnings separate from errors.
3. Confirm the imported C# script count; the Stage 90 count was 57, including two Editor-only scripts, and may have changed.
4. Fix the earliest confirmed compile error first, then recompile and repeat.
5. Do not create scenes, add URP, or change unrelated code until a clean compile baseline is recorded.

### Gate 4: add the render pipeline after the baseline

1. Add the released URP version offered as compatible with this Editor; do not guess a version or select a preview package.
2. Allow Package Manager resolution and script recompilation to finish.
3. Create and assign the URP Pipeline Asset and Renderer Asset through Unity Editor menus.
4. Check a small test material/scene before attempting any broad material conversion.

### Gate 5: generate and validate inventory data

1. Run `Eldara/Inventory/Create Initial Data Assets` once.
2. Confirm that four item definitions and the catalog are created under `Assets/Game/Data/Inventory`.
3. Inspect the catalog and confirm it is valid.
4. Run `Eldara/Inventory/Run Validation Checks`.
5. Record the exact pass/fail summary. These lightweight checks do not replace Unity Test Framework or device tests.

### Gate 6: create the first scene

Create `Assets/Game/Scenes/L01_EchoingRavine.unity` in the Editor. Do not hand-author Unity scene YAML or invent GUIDs. Begin with a minimal graybox and wire systems incrementally, following `docs/ECHOING_RAVINE_SCENE_BLUEPRINT.md` and `docs/SCENE_COMPONENT_WIRING_MAP.md`.

Recommended order:
1. Ground, walls, lighting, and simple arena.
2. Player root, CharacterController, movement, health, energy, and input.
3. Camera and touch-look.
4. One enemy root and its health/AI references.
5. Combat and target lock.
6. Basic interaction and one gate.
7. HUD and Canvas references.
8. Checkpoint/save service.
9. Animator assets only after placeholder rigs and Animator Controllers exist.

### Gate 7: Android configuration and device build

Only after a clean Editor compile:
- Switch the active build platform to Android.
- Confirm Landscape orientation, IL2CPP, and ARM64.
- Keep default graphics API settings for the first device build.
- Choose Minimum API Level based on the installed toolchain and intended device range, not by guess.
- Build a development APK and test on a real Android device.

## Phone-only work possible before the desktop session

- Review and edit source/documentation through GitHub.
- Prepare scene/component wiring instructions.
- Record issues and acceptance criteria.
- Review build logs or Console errors supplied by the user.

The phone cannot perform the full Unity Editor import, scene/Inspector workflow, C# compilation, Play Mode, or local Android build.

## Explicit non-claims

At the end of Stage 91:
- Unity Editor has not been opened.
- No C# compile has been performed.
- No packages have been resolved.
- Inventory asset generation and validation checks have not been run.
- No scene, prefab, URP asset, APK, or device test has been created/performed.
- No paid service or generation credits have been used.

## Exit criteria

Stage 91 preparation is complete when this plan is committed and verified in GitHub. The first true Unity integration gate remains blocked until a supported desktop Unity Editor session is available.
