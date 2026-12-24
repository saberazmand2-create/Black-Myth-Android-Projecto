# Unity Project Setup

## Locked editor version

- Unity Editor: **6000.7.0f1 (Unity 6.7 LTS)**
- Target platform: Android
- Render pipeline: URP is the intended target, but its package is deliberately not pinned here until Package Manager confirms the compatible released version for this Editor.

The exact Editor version is recorded in `ProjectSettings/ProjectVersion.txt`. Use that version for the first project opening. Do not upgrade or downgrade the project without reviewing the release notes and recording the decision.

## Android modules

When installing this Editor through Unity Hub on a supported desktop computer, include:
1. Android Build Support
2. Android SDK & NDK Tools
3. OpenJDK

Use the toolchain versions supplied by Unity Hub unless a documented compatibility need is established.

Unity Editor is not supported as a normal Android-phone editor. A phone can review and edit text files, but it cannot perform the full Unity scene, Inspector, compilation, or Android build workflow.

## Package manifest policy

- `Packages/manifest.json` currently contains an empty dependencies object intentionally.
- Unity UI (uGUI, `com.unity.ugui`) is required by existing `UnityEngine.UI` references. Resolve it through Package Manager before treating the first compile result as a meaningful code baseline.
- Do not guess or hard-code a package version in the manifest. Use the released version offered as compatible with Editor 6000.7.0f1, then retain Unity's generated manifest and lock-file changes.
- URP is not yet pinned. Add it through Package Manager only after recording the first compile baseline; then commit the resulting manifest and lock-file changes produced by Unity.

## First Editor opening checklist

1. Clone or download the repository on a supported desktop.
2. Open the repository root as the Unity project using Editor **6000.7.0f1**.
3. Allow initial import to finish.
4. Resolve the required Editor-compatible uGUI package (`com.unity.ugui`) through Package Manager because runtime scripts use `UnityEngine.UI`.
5. Wait for package resolution and script recompilation, then inspect the Console and record the first complete errors.
6. Establish a clean compile baseline before adding optional rendering packages.
7. Add the matching URP package through Package Manager only after confirming the compatible released version. Then create and assign the URP pipeline assets in the Editor.
8. Create the first scene under `Assets/Game/Scenes/`; do not hand-author Unity scene YAML.
9. Confirm Android Build Support, SDK/NDK and OpenJDK are installed; switch the active build platform to Android.
10. Set the application identifier only after the project owner chooses a permanent studio/domain identifier.
11. Configure landscape orientation, IL2CPP, and ARM64 in Player Settings, then validate on a real Android device.

## Android build settings to review in Editor

- Platform: Android
- Orientation: Landscape (left or right)
- Scripting Backend: IL2CPP
- Target Architectures: ARM64
- Graphics APIs: retain Unity defaults initially; change only after device testing.
- Minimum API level: select a value supported by the installed Unity Android toolchain and the intended device range; do not guess it from this document.
- Texture compression: choose ASTC or ETC2 after testing compatibility and visual quality on target devices.

## Repository hygiene

Commit source assets and their `.meta` files. Do not commit generated `Library`, `Temp`, `Obj`, local build output, or user-specific Editor settings. The root `.gitignore` covers the common generated folders.

## Runtime language requirement

English is the only in-game language in the current release scope. All player-facing runtime strings must be English. Persian may be used in project documentation and development notes only. Review UI scripts and interactable prompt text during the first Editor audit; this document does not certify that every runtime string has already been scanned.

## Current limitations

The repository currently contains scripts and documentation but no Unity scenes, prefabs, generated ScriptableObject assets, or imported production art. This setup document does not create those assets, a URP asset, an Android build profile, an APK, or a device test. Unity Editor must generate and validate them.
