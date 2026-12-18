# World, Environment & Streaming Architecture

**Project:** Original third-person Android action-adventure  
**Engine target:** Unity 6 + URP (proposed; not yet implemented)  
**Status:** Architecture proposal only  
**Cost:** $0; no paid services or external API required

## 1. Purpose

Define a scalable approach for building a distinctive world that can run within mobile memory, thermal and performance limits. The world should feel connected to the story while being divided into manageable playable spaces.

This is not a copy of any existing game's map, landmarks, visual identity or assets. All locations and visual designs described here are original project concepts.

## 2. World structure

Use a hub-and-region structure rather than one enormous seamless map for the first release.

Proposed world regions:
- **Echoing Ravine:** opening region; cliffs, dry riverbed, ancient stone structures and crystal echoes.
- **Veiled Canopy:** a later forest region with layered paths, dense foliage pockets and ruins reclaimed by roots.
- **Glasswind Expanse:** a later open plateau with wind-shaped rock formations and reflective mineral fields.
- **The Sunken Archive:** a later underground/temple region focused on exploration, environmental puzzles and vertical spaces.

Only Echoing Ravine is in the first prototype scope. Other regions are placeholders for future design, not promises of production.

## 3. Echoing Ravine environment zones

Break Level 01 into compact spaces connected by authored transitions:
1. Awakening Shelf — safe introduction and movement tutorial.
2. Broken Causeway — navigation and basic traversal.
3. Resonance Hall — crystal interaction puzzle.
4. Guardian Basin — first major encounter.
5. Sealed Passage — exit and transition point.

Each zone should have a clear entrance, gameplay purpose, visual landmark and exit route. Avoid large empty areas that add cost without gameplay value.

## 4. Environment art direction

Original visual language:
- Weathered sandstone, dark slate and mineral deposits.
- Cool blue-green crystal light as a rare navigation and story signal.
- Warm indirect sunlight contrasted with cool shaded interiors.
- Distinct silhouettes: narrow cliff bridges, tilted monoliths, collapsed arches and mineral growths.
- Restrained environmental storytelling through abandoned tools, worn paths and damaged mechanisms.

Use crystal color consistently to communicate interactive objects, but add shape, animation and sound cues so color is not the only signal.

## 5. Modular environment kit

Create reusable modules rather than unique meshes for every wall and rock:
- Cliff and ground segments.
- Small, medium and large rock clusters.
- Wall, arch and pillar sections.
- Stair, ramp and bridge pieces.
- Crystal nodes and sockets.
- Door frames and simple gates.
- Non-interactive debris and vegetation clusters.

Modules should use consistent scale, pivots, collision conventions and material assignments. Keep collision meshes simpler than visual meshes.

## 6. Lighting and atmosphere

For the initial mobile scene:
- Prefer a small number of important real-time lights.
- Use baked lighting where the scene and workflow allow it.
- Use fog sparingly and measure its GPU cost on target devices.
- Avoid excessive transparent particles and overlapping effects.
- Use reflection probes only where they materially improve the scene.
- Keep a readable silhouette around the player and interactive objects.

These are design defaults, not guaranteed performance settings. Profile the actual Android build and adjust.

## 7. Vegetation, weather and effects

First prototype:
- Sparse dry grasses and a few clustered shrubs.
- Static environmental dust accents, with limited particle bursts.
- A simple wind cue on selected cloth or vegetation only if affordable.
- No dynamic weather simulation in the opening level.

Later regions may add canopy motion, rain or stronger wind as localized effects. Do not run expensive world-wide simulations for effects the player cannot see.

## 8. World streaming and scene organization

For the first prototype, use separate scenes or additive scene loading only where it clearly helps organization. Keep Level 01 as one compact scene initially; split it only after profiling or when content size requires it.

Possible future organization:
- Bootstrap scene: persistent services and loading flow.
- Main Menu scene.
- Level 01 scene.
- Shared environment asset collection.
- Shared character and UI assets.

Do not introduce a complex streaming framework or Addressables before the prototype demonstrates a real need. A simple, deterministic scene transition is easier to debug.

## 9. Visibility and mobile performance

Use visibility-aware design:
- Keep distant areas occluded by terrain, walls or turns where natural.
- Use level-of-detail variants for important meshes when measurements justify them.
- Use occlusion culling only after checking its build-time and runtime trade-offs.
- Limit shadow-casting objects.
- Combine static environment geometry selectively; do not combine objects that must be independently hidden or interacted with.
- Avoid excessive material variety and draw calls.

No universal polygon, texture or draw-call budget is asserted here. Establish budgets through profiling on the actual target phone and lower-end reference hardware.

## 10. Asset and texture policy

- Prefer original project-made or properly licensed assets.
- Record source, creator, license and modifications for each imported asset.
- Use texture compression supported by the target device.
- Reuse materials and texture atlases when they help memory and rendering.
- Keep texture resolution proportional to on-screen size.
- Avoid importing large source textures into the runtime build unnecessarily.

Do not use extracted assets from commercial games or assets whose license is unclear.

## 11. Navigation and collision

- Use simple collision shapes for cliffs, floors and walls.
- Ensure all traversable paths have clear collision and safe boundaries.
- Keep decorative debris non-blocking unless it has an intentional gameplay role.
- Define explicit traversal routes; do not assume every visible surface is climbable.
- Test player movement at edges, ramps, stairs and narrow bridges.
- Add navigation data for enemies only where enemy movement requires it.

## 12. Environmental interaction

For the opening level, limit interactions to:
- Crystal sockets that respond to Aria's resonance device.
- One gate controlled by the crystal puzzle.
- A few readable environmental clues.
- Checkpoint activation objects.

Each interaction should use a shared interaction interface and clear feedback. Avoid bespoke scripts for every similar object.

## 13. Build and profiling sequence

1. Graybox the five zones with primitive shapes.
2. Test traversal, camera and collision.
3. Add a small modular art kit.
4. Add materials and basic lighting.
5. Add only essential interactive crystals and gate.
6. Build an Android APK.
7. Profile frame time, memory, heat and battery on real hardware.
8. Reduce or simplify assets based on measured bottlenecks.
9. Add decorative effects only after the core scene is stable.

## 14. Acceptance criteria

The first environment prototype is acceptable when:
- All five zones can be traversed without getting stuck.
- The player can identify the main route and key landmarks.
- Crystal interactions are visually and audibly readable.
- The gate and checkpoint objects work.
- No obvious collision holes or unintended falls remain.
- The Android build runs stably during a repeatable test route.
- Performance is measured on a real device rather than inferred from the Editor.

## 15. Current limitations and next dependency

This document is architecture only. No terrain, 3D environment, textures, lighting setup, Unity scene or APK has been created. Full Unity Editor scene construction still requires a compatible computer or a verified cloud workflow. No paid tool, API, asset pack or Hoosha credit is authorized.

**Decision:** begin with a small graybox of Echoing Ravine, validate gameplay and device performance, then add original environment art incrementally.
