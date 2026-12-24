# Stage 84 — Player Defeat and Respawn Lifecycle Audit

Date: 2026-12-24
Status: Source-level review completed; one consistency fix committed and verified.

## Reviewed files

- `Assets/Game/Scripts/Player/AriaDeathRespawnController.cs`
- `Assets/Game/Scripts/Player/AriaPlayerInput.cs`
- `Assets/Game/Scripts/Player/AriaPlayerMotor.cs`
- `Assets/Game/Scripts/Player/AriaHealth.cs`
- `Assets/Game/Scripts/Player/AriaEnergy.cs`
- `Assets/Game/Scripts/Combat/AriaCombatController.cs`
- `Assets/Game/Scripts/Combat/AriaTargetLockController.cs`
- `Assets/Game/Scripts/Camera/AriaCameraController.cs`
- Relevant checkpoint and save-restore paths in `LocalSaveService.cs`

## Confirmed lifecycle behavior

1. Player defeat is observed through `AriaHealth.Defeated`.
2. The respawn controller prevents duplicate concurrent respawn routines with `respawnInProgress`.
3. Player movement is disabled, input is blocked and cleared, and any active combo is cancelled.
4. After the configured delay, the controller tries to restore the saved checkpoint; if that fails, it uses the configured fallback spawn.
5. Motion state is reset before movement is re-enabled.
6. Input is cleared again before input is re-enabled.
7. Optional enemies are reset, while persistently defeated enemies are skipped and boss persistence is given its own reset path.
8. The save service restores player resources and persistent snapshots, including rebinding the inventory snapshot selected for the restore.

## Defect found and fixed

The defeat flow cancelled the player's attack and blocked input, but did not clear the active target lock. A still-active enemy could therefore remain selected and continue influencing camera tracking after the player returned.

Fix:
- Added an `AriaTargetLockController` reference to `AriaDeathRespawnController`.
- Auto-resolves it from the player root when not assigned in the Inspector.
- Clears the target immediately when defeat handling begins.

The existing target-lock clear path also clears the camera controller's lock target and publishes `TargetChanged(null)`, allowing subscribed UI to synchronize.

Commit: `5ceb7829c5e12063b996b716c3dd5991fa207d86`
Verified content SHA: `384865e9244c37c57a02ed1904c4fe1b87e18583`

## Verification performed

- Re-fetched the modified source from GitHub.
- Confirmed the new reference, auto-resolution, and clear call are present.
- Confirmed target lock is cleared before the respawn coroutine starts.
- Confirmed the reviewed flow still contains attack cancellation, motion reset and input clearing.

## Remaining risks / not tested

- No Unity compilation, Play Mode, animation test, Android build or device test was performed.
- The Animator's defeat/recovery transitions and any visual reset still need validation in Unity.
- The camera's normal follow target and transform hierarchy must be assigned correctly in the scene.
- The fallback spawn is only useful if a valid Transform is assigned.
- The enemy reset list and persistence components must be wired correctly in the Inspector.
- Disabling the respawn controller or its GameObject while its coroutine is running can interrupt the routine; scene-transition policy should be decided and tested when scene management is implemented.
- This review does not certify every possible event ordering or gameplay timing edge case.

## Result

One concrete stale-target issue was fixed and verified at source level. No claim is made that the lifecycle has passed Unity or Android runtime testing.
