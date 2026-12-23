# Stage 66 — Guardian defeat and respawn lifecycle

## Goal

Keep the Guardian GameObject active long enough for its defeat animation to play, stop its gameplay movement immediately, and restore the encounter consistently when the player respawns.

## Changes

### 1. EnemyHealth

- Added a configurable `defeatDeactivationDelay` (default: 2.5 seconds).
- On lethal damage, `Defeated` is published first; GameObject deactivation is scheduled after the delay.
- Added a coroutine to deactivate the GameObject after the delay.
- `ResetForRespawn` cancels a pending deactivation before restoring health and poise.
- Added `Revived`, published only when a defeated enemy is actually restored.

### 2. IronstoneGuardianAI

- Cancels active normal and special attack warnings on defeat.
- Enters the terminal defeated state and disables its CharacterController.
- Disables only the AI component, leaving the Animator and Animator bridge active.
- Re-enables the CharacterController and AI during respawn reset.

### 3. GuardianAnimatorBridge

- Subscribes to `EnemyHealth.Defeated`.
- Immediately sets `IsDefeated` and clears movement, attack, stagger and poise-break Animator flags.
- Unsubscribes cleanly on disable.

### 4. LevelFlowController

- Removed ambiguous automatic selection of the first `EnemyHealth` in the scene.
- The exact Guardian reference must be assigned in the Inspector; a clear Console error is logged if missing.
- Subscribes to `EnemyHealth.Revived`.
- If the Guardian is revived after player death, the level state returns from `GuardianDefeated` to `GuardianEncounter`.
- A completed level remains completed if a revive event occurs afterward.

### 5. Documentation

Updated:
- `Assets/Game/Scripts/Enemies/ENEMY_SETUP.md`
- `Assets/Game/Scripts/Animation/ANIMATION_SETUP.md`
- `Assets/Game/Scripts/Level/LEVEL_FLOW_SETUP.md`

## Verification performed

- All four modified C# files were fetched again from GitHub after writing.
- The three setup documents were fetched again after writing.
- The exact Guardian binding and revive event wiring were checked in the fetched source.
- The defeat event, delayed deactivation, coroutine cancellation, controller disable/restore, and Animator defeat handler were checked by source inspection.

## Required Unity Editor checks

1. Configure a non-looping Guardian defeat clip and highest-priority transition driven by `IsDefeated`.
2. Tune `Defeat Deactivation Delay` to exceed the clip and transition duration.
3. Defeat the Guardian and verify the Animator plays while the AI and CharacterController are disabled.
4. Verify delayed deactivation after the clip.
5. Test player respawn both before and after the Guardian GameObject deactivates.
6. Confirm the Guardian's health, poise, AI and CharacterController restore correctly.
7. Confirm the level objective returns to the Guardian encounter after a defeated Guardian is revived.
8. Confirm the exact Guardian EnemyHealth is assigned in LevelFlowController.

## Limitations

This is a source-level implementation only. No Unity Editor compilation, Animator Controller validation, Play Mode test, scene wiring, APK build, or Android device test has been performed. The 2.5-second delay is a placeholder until the real defeat animation exists.
