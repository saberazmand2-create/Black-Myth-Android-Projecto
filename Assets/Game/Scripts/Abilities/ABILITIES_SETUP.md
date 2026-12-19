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
The controller exposes IsActive and DamageMultiplier.
AriaHealth should use DamageMultiplier when applying incoming damage.
This stage provides the defensive state but does not yet connect it to AriaHealth.

## Prototype limits
Pulse uses a simple overlap sphere and activates every matching interactable
collider it finds. Add line-of-sight checks, feedback, VFX, audio, animation,
and interaction filtering after the first scene test.
No Unity compilation or device test has been performed.
