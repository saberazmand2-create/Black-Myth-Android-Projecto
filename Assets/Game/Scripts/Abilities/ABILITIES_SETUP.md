# Aria abilities setup

## Required components
Add ResonancePulseController and ReflectiveGuardController to Aria's root.
Assign AriaPlayerInput and AriaEnergy in the Inspector.

## Mobile input
- Call AriaPlayerInput.PressAbility() from the crystal pulse UI button.
- Call AriaPlayerInput.PressGuard() from the guard UI button.

## Resonance gate
Add ResonanceGate to a world object, assign its visual child to Gate Visual,
and ensure its collider is on a layer included in Interactable Layers.
The gate opens upward after a pulse reaches it.

## Reflective guard
The controller exposes IsActive and DamageMultiplier. AriaHealth applies this
multiplier when calculating incoming damage.

## Player interaction system

Add AriaInteractionController to Aria's root. Assign AriaPlayerInput and,
optionally, a child transform as Interaction Origin. Configure Interactable
Layers to include the layers used by nearby interactable objects.

- A mobile UI button should call AriaPlayerInput.PressInteract().
- Subscribe the UI prompt to AriaInteractionController.PromptChanged.
  An empty prompt means no usable object is currently in range.
- Add CrystalEnergyPickup to a crystal pickup object and assign AriaEnergy.
- Add WorldDoorInteractable to a door object. Set its open local offset and
  movement speed. The door's collider should be included in Interactable Layers.

The interaction controller selects the closest usable object in range and
checks that it is generally in front of Aria. This is a prototype proximity
system; it does not yet include line-of-sight obstruction checks.

## Prototype limits
Pulse uses a simple overlap sphere and activates every matching interactable
collider it finds. Add line-of-sight checks, feedback, VFX, audio, animation,
and interaction filtering after the first scene test.
No Unity compilation or device test has been performed.
