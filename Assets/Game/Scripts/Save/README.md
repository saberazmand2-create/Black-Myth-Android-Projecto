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
- Checkpoint position and rotation are saved as world-space values; scene geometry must remain compatible. Loaded rotations are checked for finite, non-zero components and normalized before being applied.
- Story flags, opened gates, collected pickups, menu UI and scene transitions are not yet persisted.
- Do not put multiple LocalSaveService instances in the same scene.
- Unity compilation and Android device testing are still required.


## Player defeat and respawn

1. Add `AriaDeathRespawnController` to Aria's root.
2. Assign AriaHealth, AriaPlayerMotor, AriaPlayerInput and LocalSaveService.
3. Optionally assign a safe Fallback Spawn Point for a new game without a save.
4. Set Respawn Delay, Health On Respawn and Energy On Respawn.
5. Add any enemies that should reset after player respawn to Enemies To Reset.
6. Ensure each listed enemy has both IronstoneGuardianAI and EnemyHealth.

When Aria's health reaches zero, movement is disabled, all incoming mobile input is blocked, and any active player combo is cancelled. The controller
then restores the saved checkpoint and configured health/energy amounts. Input is re-enabled after respawn setup completes. If no
valid save exists, it uses the fallback spawn point and restores the configured
resource amounts. Listed guardian enemies are reactivated and reset.

The prototype does not yet show a defeat screen, play a death animation, reset
all enemy types, or persist enemy defeat/arena progression. Those need scene and
gameplay integration and device testing.
