# Stage 85 — Interaction and Environment Systems Audit

## Status
Source review and targeted corrections completed. This stage does not claim Unity compilation, Play Mode, scene validation, or Android testing.

## Files reviewed
- `Assets/Game/Scripts/Abilities/AriaInteractionController.cs`
- `Assets/Game/Scripts/Abilities/IPlayerInteractable.cs`
- `Assets/Game/Scripts/Abilities/CrystalEnergyPickup.cs`
- `Assets/Game/Scripts/Abilities/WorldDoorInteractable.cs`
- `Assets/Game/Scripts/Abilities/ResonanceInteractable.cs`
- `Assets/Game/Scripts/Abilities/ResonanceGate.cs`
- `Assets/Game/Scripts/Abilities/ResonancePulseController.cs`
- `Assets/Game/Scripts/Save/LocalSaveService.cs`
- `Assets/Game/Scripts/Inventory/InventoryService.cs`
- `Assets/Game/Scripts/Enemies/EnemyWorldPersistence.cs`
- `Assets/Game/Scripts/Level/LevelFlowController.cs`
- `Assets/Game/Scripts/UI/InteractionPromptHUD.cs`
- Relevant setup guides for abilities and interaction prompt UI.

## Confirmed findings and corrections

### 1. Persistent gate could advance without a successful save
Previously, `ResonanceGate.ActivateResonance()` set `isOpen = true` and invoked `Opened` even when `SetWorldFlag` failed. That could advance level flow while the world flag remained false; subsequent pulse attempts would not retry because the gate was already marked open.

Correction:
- A configured persistent gate now requires an available `LocalSaveService`.
- It writes the open flag before changing runtime state.
- If the service is missing or the write fails, the gate stays closed and does not invoke `Opened`, allowing a later retry.
- A gate with an intentionally blank persistent flag remains session-only.
- `OnEnable` now applies the current saved state immediately as well as subscribing to future `WorldStateLoaded` events. This covers objects re-enabled after the initial save load.

### 2. Interaction prompt could remain stale when the same object changed state
Previously, the controller only emitted `PromptChanged` when the selected object reference changed. A door could remain the selected object while its prompt changed from `Open door` to `Close door`; the HUD would keep showing the old text.

Correction:
- `AriaInteractionController` now caches the current prompt.
- It emits `PromptChanged` when either the selected target or its prompt text changes.
- It clears both cached target and prompt when disabled.

## Checks that passed by source inspection
- Interaction chooses one nearest valid candidate, rather than invoking every overlapping interactable on one button press.
- The interaction button performs an immediate target refresh before invoking the selected object, reducing stale-target interactions.
- The overlap query uses a reusable 24-collider buffer and warns once if full.
- Component lookup uses a reusable list rather than allocating a new component array for each collider.
- Crystal pickups restore energy and write the collected flag plus resulting energy in one save operation; if the save fails, energy is rolled back and the pickup remains available.
- Persistent doors save the next state before applying it in memory; failed saves leave the door state unchanged.
- Resonance pulse deduplicates interface instances with a HashSet, so multiple colliders on one object do not activate it repeatedly during one cast.
- Pickup, door, gate, enemy persistence, and level-flow event subscriptions have corresponding unsubscribe paths.
- The HUD subscribes to prompt changes and hides its text/button when it receives an empty prompt.

## Remaining limitations / Unity validation required
- No Unity Editor compile or Play Mode test was run.
- No scene, collider, layer-mask, Inspector-reference, Canvas, touch-button, or Android-device test was run.
- The interaction prototype still does not perform line-of-sight obstruction checks.
- The 24-collider buffers can omit candidates when saturated; the existing one-time warnings make this visible but do not dynamically expand the buffers.
- Runtime correctness still depends on unique and stable world-flag IDs and correctly assigned scene references.
- The pulse currently spends its configured energy cost when a valid cast is attempted, even if no resonance object is found; this is existing ability behavior, not changed in this audit.

## Files changed
- `Assets/Game/Scripts/Abilities/ResonanceGate.cs`
- `Assets/Game/Scripts/Abilities/AriaInteractionController.cs`
- `Assets/Game/Scripts/Abilities/ABILITIES_SETUP.md`
- `Assets/Game/Scripts/UI/INTERACTION_PROMPT_SETUP.md`
- This report.

## Verification boundary
All changed files must be fetched again from the repository after commit and checked for the intended content. Structural source checks are not a substitute for Unity compilation or runtime testing.
