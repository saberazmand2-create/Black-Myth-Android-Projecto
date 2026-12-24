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
The gate opens upward after a pulse reaches it. Its configured persistent world flag
must be saved successfully before the gate changes to the open state or raises
the Opened event. If the save service is unavailable or the write fails, the
gate remains closed and can be activated again after the save issue is resolved.
When the gate is enabled after the initial save load, it also applies the current
saved flag immediately.

## Reflective guard
The controller exposes IsActive and DamageMultiplier. AriaHealth applies this
multiplier when calculating incoming damage. The first 0.22 seconds after guard
activation are a one-hit parry window by default. A valid hit from an object
implementing IParryReactive is cancelled and interrupts that attacker; otherwise
the hit uses the normal guard damage reduction. Tune Parry Window Duration in
the Inspector. The parry window is consumed only when a compatible attacker is
identified.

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

## Persistent world objects (Stage 71)

- Put exactly one LocalSaveService in the gameplay scene and assign its player
  references as described in the Save README. Pickups and doors try to locate
  this service automatically, but explicit Inspector assignment is preferred.
- For every CrystalEnergyPickup, set a unique worldFlagId. The default ID is
  level_01_echoing_ravine.crystal_energy_pickup_01; change it for every
  additional pickup. Do not reuse IDs between different objects.
- A crystal is hidden after collection and remains hidden after reload. The
  energy reward and collected flag are written together. If the save operation
  fails, the energy is rolled back and the pickup remains available.
- For every WorldDoorInteractable that should persist, assign a unique
  worldFlagId and LocalSaveService. An empty ID means the door is session-only.
  A configured persistent door cannot be interacted with if no save service is
  available. Open and closed states are restored from the world flag.
- Keep persistent IDs stable across scene edits and releases. Renaming a flag
  after players have save data will make the old state unreachable unless a
  migration is added.
- World flags are stored as booleans. A flag value of false represents the
  default/closed/uncollected state when no saved entry exists.

## Prototype limits
Pulse uses a reusable NonAlloc overlap buffer and activates each distinct ResonanceInteractable at most once per cast, even if it has multiple colliders. If the 24-entry buffer fills, the controller logs one warning; increase its capacity if nearby objects are being missed. The interaction controller refreshes its target every 0.1 seconds by default and refreshes immediately when the interact button is pressed. It reuses a component list while checking collider parents instead of allocating a new component array for each collider. The 24-collider overlap buffer also reports once if it fills, because nearby interactables may then be missed. Tune the interval and buffer capacity in the Inspector. Line-of-sight checks, feedback, VFX, audio, and animation remain future work.
No Unity compilation or device test has been performed.

## Timed parry
- Keep ReflectiveGuardController on Aria's root with the existing input and energy references.
- The existing Guard UI button still calls PressGuard(); no extra button is required.
- The parry window starts when the guard activates. The default window is 0.22 seconds and allows one successful parry per guard activation.
- The Guardian implements IParryReactive. Its normal or special attack passes its own Transform to AriaHealth, allowing a successful parry to cancel damage and interrupt the Guardian for the configured parry stagger duration.
- Other enemies can support parry reactions by implementing IParryReactive and passing their Transform to AriaHealth.ReceiveDamage(amount, attacker).
- If the attacker does not implement IParryReactive, the incoming hit is not cancelled; normal guard reduction applies.


## Interaction prompt UI (Stage 78)

- Add `InteractionPromptHUD` to an always-active UI controller object.
- Assign the `AriaInteractionController`, `AriaPlayerInput`, prompt root, prompt Text and interact-button root.
- Connect the mobile Button's OnClick event to `InteractionPromptHUD.OnInteractButtonPressed`.
- The prompt and interact button are visible only while a valid nearby interactable is selected.
- Use English prompt strings to match the game's primary language. Full setup instructions are in `Assets/Game/Scripts/UI/INTERACTION_PROMPT_SETUP.md`.
