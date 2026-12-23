# Stage 71 — Persistent pickups and doors

Status: implementation committed and all changed files re-fetched from GitHub; Unity runtime tests not performed.

## Goal

Extend schema-3 world flags to two additional world-object types without changing the save schema or replacing the saved checkpoint snapshot.

## Changes

### 1. Crystal energy pickup

File: Assets/Game/Scripts/Abilities/CrystalEnergyPickup.cs

- Added LocalSaveService reference with automatic scene lookup as a fallback.
- Added a stable world flag ID field. The default is level_01_echoing_ravine.crystal_energy_pickup_01; every placed pickup must be assigned a distinct ID.
- Subscribes to WorldStateLoaded and disables itself if its collection flag is active.
- On collection, restores energy and calls SetWorldFlagAndEnergy to write the collection flag and the resulting energy in the same save operation.
- If the save operation fails, restores the previous in-memory energy and leaves the pickup active.
- If a non-empty persistence ID is configured but no save service exists, interaction is rejected instead of silently consuming a non-persistent pickup.

### 2. Atomic world-flag and energy save

File: Assets/Game/Scripts/Save/LocalSaveService.cs

- Refactored flag snapshot creation into TryBuildWorldProgressUpdate.
- Added SetWorldFlagAndEnergy(flagId, isActive, energyValue).
- The new method validates the ID and energy value, clamps energy to the player's configured maximum, then writes the world flag and energy value in one save-file operation.
- It preserves checkpoint ID/position/rotation, saved health and inventory. Only playerEnergy is overridden.
- Existing SetWorldFlag behaviour remains available for gates and other boolean world state.

### 3. Persistent doors

File: Assets/Game/Scripts/Abilities/WorldDoorInteractable.cs

- Added optional LocalSaveService and world flag ID fields.
- A configured persistent door restores its open/closed state after WorldStateLoaded.
- The door changes its runtime state only after the new flag value has been saved successfully.
- An empty flag ID explicitly means session-only behaviour.
- A configured persistent door without an available save service cannot be interacted with.

### 4. Documentation

Updated:
- Assets/Game/Scripts/Abilities/ABILITIES_SETUP.md
- Assets/Game/Scripts/Save/README.md

Both documents explain Inspector references, unique stable IDs, failure behaviour and remaining test requirements.

## Manual Unity setup still required

1. Place one LocalSaveService in the gameplay scene and assign Player Root, Player Health and Player Energy.
2. Assign or verify the LocalSaveService reference on each CrystalEnergyPickup.
3. Give every pickup a unique stable ID; do not copy the default ID unchanged to multiple pickups.
4. For each door that should persist, assign LocalSaveService and a unique stable world flag ID. Leave the ID empty only when the door should reset each session.
5. Confirm the world object transforms and colliders are configured correctly in the scene.

## Verification and limitations

- GitHub writes were accepted for the implementation and documentation files.
- All six changed implementation/documentation files were fetched again from GitHub after the writes and their committed contents were confirmed.
- No Unity Editor compile, Play Mode test, save/reload test, injected save-failure test or Android device test has been performed.
- The save file still uses schema version 3; no migration is required for these additional flags.
- World flags are booleans. This stage does not yet persist enemy defeat, boss arena state, quest/story branches, ordinary pickups other than CrystalEnergyPickup, or scene transitions.
