# First Unity Editor Run Checklist

Project: original Android action game prototype
Locked Editor: Unity **6000.7.0f1 (Unity 6.7 LTS)**
Target device class: Android phone

This checklist is for the first supported desktop session. The current working environment is phone-only, so these steps are not marked complete until an actual Unity Editor session is performed.

## A. Install the Editor

In Unity Hub, install Editor **6000.7.0f1** and include these modules:
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

Use the SDK, NDK, and OpenJDK versions supplied by Unity Hub. Avoid replacing them with independently downloaded versions unless a documented compatibility need is established.

## B. Open the repository and resolve the required UI dependency

1. Clone the repository from GitHub.
2. In Unity Hub, choose Add project from disk and select the repository root (the folder containing Assets, Packages, and ProjectSettings).
3. Open it with Editor 6000.7.0f1.
4. Let the initial import finish.
5. Open Window > Package Manager.
6. Verify that the Editor-compatible uGUI Core Package (`com.unity.ugui`) is installed and available because existing scripts use `UnityEngine.UI`.
7. If it is absent, install the released version offered as compatible by this Editor. Do not guess or manually pin a version.
8. Wait for package resolution and script recompilation. Record the resolved version and retain Unity's generated manifest/lock-file changes.
9. Open Window > General > Console. Capture the earliest complete red error, including file and line; do not treat yellow warnings as compile errors.
10. Confirm whether Unity generates the missing default ProjectSettings assets and .meta files. Commit generated project metadata only after confirming the project opens cleanly.

## C. Add the render pipeline after the first compile baseline

1. First resolve the required uGUI dependency and record the initial meaningful compile result.
2. Add Universal Render Pipeline (URP) through Package Manager using the compatible released version offered for Editor 6000.7.0f1.
3. Do not select preview/experimental packages for the first playable build.
4. Allow package resolution and script recompilation to finish.
5. Create the URP Pipeline Asset and Renderer Asset through the Editor's asset creation menu.
6. Assign the pipeline asset in Project Settings > Graphics and the appropriate Quality levels.
7. Confirm existing materials render correctly; do not convert all materials until a test scene exists.

The project manifest intentionally does not hard-code URP or uGUI versions before the Editor can resolve the compatible Core Package and released URP version. Commit the resolved manifest and lock-file changes after the first successful import.

## D. Android platform setup

1. Open File > Build Profiles (or the platform build window provided by this Editor).
2. Select Android and switch the active platform.
3. In Player Settings, set the application orientation to Landscape Left and Landscape Right only.
4. Set Scripting Backend to IL2CPP.
5. Enable ARM64.
6. Keep graphics APIs at their Unity defaults for the first device test.
7. Do not choose a Minimum API Level by guesswork. Select a value supported by the installed Editor/toolchain and the target device range.
8. Keep the application identifier temporary until the project owner chooses a permanent identifier.

IL2CPP and ARM64 are the intended Android release configuration. Confirm the settings in the actual Editor before building.

## E. First compile gate

Before building a scene:
- Wait for script compilation to finish after required uGUI package resolution.
- Confirm the Console contains no red compile errors.
- Check that all **57 currently tracked C# scripts** are imported (recount the repository at the time of import in case this number has changed).
- Confirm Unity generated a `.meta` file for each imported asset. The repository currently has no tracked `.meta` files, so do not assume scene, prefab, or asset metadata already exists.
- Do not rename or move scripts in the Project window during this first pass.
- Do not create assembly definition files yet; keep the initial project on Unity's default assembly compilation until dependencies are understood.

If a compile error occurs, capture the complete first error including file path and line number. Fix the earliest error first, then recompile.

## F. First scene and component wiring order

Create the first scene at `Assets/Game/Scenes/EchoingRavine.unity`.

Suggested order:
1. Ground, walls, lighting, and a simple test arena.
2. Player root with CharacterController and the player input/motor/health/energy components.
3. Camera and touch-look setup.
4. Enemy root with CharacterController, EnemyHealth, and IronstoneGuardianAI.
5. Connect combat and interaction components only after their references and behavior have been checked in the Editor.
6. Animator components and the Animator Bridge scripts after placeholder rigs and Animator Controllers exist.
7. Canvas and HUD references after the UI hierarchy exists.
8. Checkpoint/save service and one checkpoint beacon.
9. One resonance object, one gate, and one energy pickup.

Use the setup documents in each script folder for serialized references. Do not assume that a script is fully functional merely because it compiles.

## G. First device test

The first test is a minimal development build, not a content-complete game:
- App launches without crashing.
- Landscape orientation is correct.
- Player can move using touch controls.
- Camera look responds correctly.
- One enemy can detect and approach the player.
- Basic interaction and hit-registration behavior can be checked safely in the prototype.
- Health and energy HUD update.
- Checkpoint save and respawn work.
- No repeated Console errors occur during the test.

Record device model, Android version, build configuration, frame-rate observations, and any reproducible issue. Do not optimize from guessed performance numbers.

## Language rule for runtime UI

The only supported in-game language is **English**. All runtime UI labels, mission names, objective text, notifications, interaction prompts, and player-facing messages must be English. Persian is allowed in development documentation, but must not appear in text rendered to players. Audit runtime strings when opening the project; do not assume every UI script has already been checked.

## Repository baseline

At the Stage 80 audit, the repository had 57 C# scripts and no tracked Unity scenes (`.unity`), prefabs (`.prefab`), ScriptableObject assets (`.asset`), or `.meta` files. The first scene and its UI hierarchy therefore still need to be created in Unity Editor. These counts can change as development continues.

## Current status

- Checklist prepared: yes.
- Unity Editor installed: not verified.
- First Editor import: not performed.
- C# compile: not performed.
- uGUI package resolution: not performed.
- URP asset created: not performed.
- Android build: not performed.
- Device test: not performed.
