# Local save and checkpoint setup

## Add the save service
1. Create a persistent scene object named `LocalSaveService`.
2. Add the `LocalSaveService` component.
3. Assign Aria's root Transform, AriaHealth and AriaEnergy in the Inspector.
4. Keep one service instance in the gameplay scene.

## Add a checkpoint
1. Create a checkpoint object with a Collider and enable `Is Trigger`.
2. Add `CheckpointBeacon`.
3. Give it a unique ID such as `ravine_start`, `echo_hall` or `guardian_arena`.
4. Add a child Transform named `SpawnPoint` and place it at the safe respawn position.
5. Assign that Transform to Spawn Point.
6. Ensure Aria has the Player tag and a Collider/CharacterController.

## Behaviour
- Entering a checkpoint trigger writes the local save.
- The save stores checkpoint position/rotation, health and energy.
- On the next gameplay scene start, the service restores those values.
- A backup file is retained before replacing an existing save.
- Save data stays on the device in Unity's persistent data directory.

## Current prototype limits
- One local save slot and schema version 1.
- Checkpoint position is saved as a world position; scene geometry must remain compatible.
- Story flags, opened gates, collected pickups, menu UI and scene transitions are not yet persisted.
- Do not put multiple LocalSaveService instances in the same scene.
- Unity compilation and Android device testing are still required.
