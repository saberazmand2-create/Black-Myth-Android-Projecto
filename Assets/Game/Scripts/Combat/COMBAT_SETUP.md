# Aria combat foundation

## Scripts
- `IDamageable.cs`: interface for any enemy that can receive gameplay damage.
- `AriaHealth.cs`: player's health pool and defeat event.
- `AriaEnergy.cs`: regenerating energy pool for crystal abilities.
- `AriaCombatController.cs`: three-step staff combo and short-range hit detection.

## Unity setup
1. Add `AriaHealth`, `AriaEnergy` and `AriaCombatController` to the Aria root.
2. Assign the same `AriaPlayerInput` to the combat controller.
3. Assign the `AriaEnergy` component to its Energy field.
4. Create an Enemy layer and assign it to the Enemy Layers mask.
5. Add a collider to each enemy and put it on the Enemy layer.
6. The enemy's health component must implement `IDamageable`.
7. Add a UI Button and connect its On Click event to `AriaPlayerInput.PressAttack`.

## Prototype behavior
- Three attack steps use configurable damage values.
- An attack press during an active strike is buffered for the next combo step.
- A single target can only be hit once by each strike.
- Energy cost defaults to zero until the crystal ability is implemented.
- Health and energy expose events for later UI bars.

## Health and energy bars
1. Create two UI Slider objects under the Canvas, one for health and one for energy.
2. Add `AriaResourceHUD` to a HUD GameObject.
3. Assign Aria's `AriaHealth` and `AriaEnergy` components, then assign both Sliders.
4. Disable Slider Interactable; these are display bars, not player controls.

## Not included yet
- Attack animations, hit-stop, sound, VFX, enemy reaction, stun, blocking or invulnerability frames.
- No enemy health implementation has been added in this step.
- This is abstract fantasy gameplay code only; tune and test it in Unity before relying on it.

## Validation
These scripts are committed as source only. They have not yet been compiled in Unity or tested on an Android device.
