# First Unity Editor Run Checklist

Project: original Android action game prototype
Locked Editor: Unity 6000.6.12f1
Target device class: Android phone

This checklist is for the first supported desktop session. The current working environment is phone-only, so these steps are not marked complete until an actual Unity Editor session is performed.

## A. Install the Editor

In Unity Hub, install Editor 6000.6.12f1 and include these modules:
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

Use the SDK, NDK, and OpenJDK versions supplied by Unity Hub. Avoid replacing them with independently downloaded versions unless a documented compatibility need is established.

## B. Open the repository

1. Clone the repository from GitHub.
2. In Unity Hub, choose Add project from disk and select the repository root (the folder containing Assets, Packages, and ProjectSettings).
3. Open it with Editor 6000.6.12f1.
4. Let the first import and package resolution finish.
5. Open Window > General > Console.
6. Record all red errors before attempting fixes. Do not treat yellow warnings as compile errors.
7. Confirm whether Unity generates the missing default ProjectSettings assets and .meta files. Commit generated project metadata only after confirming the project opens cleanly.

## C. Package setup

1. Open Window > Package Manager.
2. Confirm core packages supplied by this Editor are available.
3. Add Universal Render Pipeline (URP) through Package Manager using the compatible released version offered for this Editor.
4. Do not select preview/experimental packages for the first playable build.
5. Create the URP Pipeline Asset and Renderer Asset through the Editor's asset creation menu.
6. Assign the pipeline asset in Project Settings > Graphics and the appropriate Quality levels.
7. Confirm existing materials render correctly; do not convert all materials until a test scene exists.

The project manifest intentionally does not hard-code a URP version before the Editor can show the compatible package version.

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
- Wait for script compilation to finish.
- Confirm the Console contains no red compile errors.
- Check that all 34 existing C# scripts are imported.
- Confirm Unity generated a .meta file for each imported asset.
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
5. Combat, target lock, parry, and stagger components.
6. Animator components and the two Animator Bridge scripts after placeholder rigs and Animator Controllers exist.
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
- One basic attack can register a hit.
- Health and energy HUD update.
- Checkpoint save and respawn work.
- No repeated Console errors occur during the test.

Record device model, Android version, build configuration, frame-rate observations, and any reproducible issue. Do not optimize from guessed performance numbers.

## Current status

- Checklist prepared: yes.
- Unity Editor installed: not verified.
- First Editor import: not performed.
- C# compile: not performed.
- URP asset created: not performed.
- Android build: not performed.
- Device test: not performed.
