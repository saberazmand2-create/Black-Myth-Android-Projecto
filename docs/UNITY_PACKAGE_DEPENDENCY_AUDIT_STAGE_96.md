# Stage 96 — Unity package dependency audit

Date: 2026-12-24  
Editor recorded in repository: Unity 6000.7.0f1  
Branch: main  
Status: source/configuration and official-documentation audit; no Unity Editor execution

## Repository facts verified

- `ProjectSettings/ProjectVersion.txt` records `6000.7.0f1`.
- `Packages/manifest.json` currently contains an empty dependencies object.
- Runtime UI source imports `UnityEngine.UI` and `UnityEngine.EventSystems`.
- The mobile input implementation uses `AriaPlayerInput` as a custom bridge. The joystick and camera-look scripts implement EventSystem pointer interfaces; the inspected scripts do not directly import or call the Input System API.
- No inspected runtime script imports `UnityEngine.Rendering.Universal`; URP is a planned render-pipeline choice, not a current C# compile dependency.
- The previous repository inventory found no URP pipeline asset, renderer asset, Unity scene, or prefab. Re-count at first Editor import.

## Dependency decisions

| Package/system | Need | Decision |
|---|---|---|
| uGUI `com.unity.ugui` | Required by current `UnityEngine.UI` and `UnityEngine.EventSystems` code | Verify/add the Editor-matched Unity 6000.7 Core Package through Package Manager before the meaningful first compile |
| Input System `com.unity.inputsystem` | Not directly required by current gameplay source | Unity 6000.7 provides it as a Core Package; do not add a separate version pin just for the current custom pointer bridge. Choose and test the matching EventSystem input module in Editor |
| URP | Intended rendering pipeline; not a current source namespace dependency | Use the Editor-matched Core Package through Package Manager after recording the initial uGUI compile baseline; create and assign pipeline/renderer assets in Editor |
| Cinemachine | No source dependency found in the reviewed project scope | Do not add now |
| TextMesh Pro | Current UI controllers use `UnityEngine.UI.Text`; no TMP dependency found in the reviewed UI sources | Do not add now |
| Addressables | No current source dependency identified | Do not add now |

## Touch UI integration note

The code implements pointer handlers, but that alone does not create a working touch interface. The first scene still needs a Canvas with a suitable GraphicRaycaster, an EventSystem, raycast-enabled UI graphics, and an input module compatible with the project's Active Input Handling setting. This must be verified in Play Mode on desktop and then on Android.

## First Editor sequence

1. Open with the recorded Unity 6000.7.0f1 Editor.
2. Let project import complete.
3. Verify/add the matching uGUI Core Package.
4. Resolve packages and record the first complete Console compile result.
5. Add/enable the Editor-matched URP Core Package; create the URP asset and renderer asset; assign them in Graphics and Quality settings.
6. Confirm the EventSystem input module and touch controls in Play Mode.
7. Only then create and wire the first gameplay scene and inventory assets.

## Documentation updates

- `docs/UNITY_PROJECT_SETUP.md`
- `docs/FIRST_UNITY_EDITOR_RUN.md`

Both updated files were re-fetched from GitHub and their content verified after commit.

## Verification limits

No Unity Editor import, Package Manager operation, C# compilation, Play Mode, scene creation, URP asset generation, Android build, or device test was performed. The exact resolved Core Package versions and EventSystem module remain to be confirmed in the actual Editor. No paid service or generation credits were used.

**Stage 96 status: dependency policy documented and repository setup instructions corrected; Unity execution remains pending.**
