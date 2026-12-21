# Unity Project Setup

## Locked editor version

- Unity Editor: **6000.6.12f1 (Unity 6.7 LTS)**
- Target platform: Android
- Render pipeline: URP is the intended target, but its package is deliberately not pinned here until its exact version is confirmed in this Editor release.

The editor version is recorded in `ProjectSettings/ProjectVersion.txt`. Do not open and resave the project with a different Editor version without reviewing the upgrade.

## Android modules

When installing this Editor through Unity Hub on a supported desktop computer, include:
1. Android Build Support
2. Android SDK & NDK Tools
3. OpenJDK

Unity Editor is not supported as a normal Android-phone editor. A phone can review and edit text files, but it cannot perform the full Unity scene, Inspector, compilation, or Android build workflow.

## First Editor opening checklist

1. Clone or download the repository on a supported desktop.
2. Open the repository root as the Unity project using Editor 6000.6.12f1.
3. Allow Package Manager to resolve `Packages/manifest.json`. Unity UI (UGUI) is supplied as a Unity core package; keep the Editor-matched package version rather than pinning an arbitrary version here.
4. Wait for asset import to finish and inspect the Console.
5. Confirm the existing C# scripts compile before adding new packages or changing code.
6. Add the matching URP package through Package Manager only after confirming the version offered as compatible with this Editor. Then create and assign the URP pipeline assets in the Editor.
7. Create the first scene under `Assets/Game/Scenes/`; do not hand-author Unity scene YAML.
8. Add Android Build Support modules and switch the active build platform to Android.
9. Set the application identifier only after the project owner chooses a permanent studio/domain identifier.
10. Configure landscape orientation, IL2CPP, and ARM64 in Player Settings, then validate on a real Android device.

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

## Current limitations

This stage adds project metadata and setup instructions only. It does not create a Unity scene, prefab, URP asset, Android build profile, APK, or device test. Unity Editor must generate and validate those assets.
