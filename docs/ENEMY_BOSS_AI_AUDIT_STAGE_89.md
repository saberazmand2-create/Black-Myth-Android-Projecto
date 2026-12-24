# Stage 89 — Enemy and Boss AI Audit

## Scope

Reviewed the current source for:
- `Assets/Game/Scripts/Enemies/IronstoneGuardianAI.cs`
- `Assets/Game/Scripts/Enemies/EnemyHealth.cs`
- `Assets/Game/Scripts/Enemies/BossPhaseController.cs`
- `Assets/Game/Scripts/Enemies/BossPoiseController.cs`
- `Assets/Game/Scripts/Enemies/EnemyWorldPersistence.cs`
- `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`
- `Assets/Game/Scripts/Combat/AriaTargetLockController.cs`
- `Assets/Game/Scripts/Level/LevelFlowController.cs`

## Confirmed finding and correction

### Boss PoiseChanged event was not unsubscribed on disable

`BossEncounterPersistence.OnEnable` subscribes to `BossPoiseController.PoiseChanged`, but `OnDisable` previously removed only `PoiseBroken` and `PoiseRecovered`. As a result, a disabled persistence component could continue receiving normal poise updates and attempting save operations.

Correction:
- Added `PoiseChanged -= HandlePoiseChanged` to `OnDisable`.
- Removed a redundant duplicate `PoiseChanged -= HandlePoiseChanged` line in `OnEnable`.
- Re-fetched the file and verified that enable and disable subscription paths are paired.

## Other reviewed behavior

- Guardian AI has explicit Idle, Pursue, Attack, SpecialAttack, Staggered and Defeated states.
- Normal and special attack windups are cancelled on stagger/parry, target defeat, and relevant disengagement paths.
- Special attacks are phase-gated; the phase controller supplies movement, damage, cooldown and windup multipliers.
- Target hit detection uses non-allocating overlap/raycast buffers and checks target health and line of sight for attacks that require it.
- Enemy defeat, revival and stagger events are connected to AI state transitions.
- Boss encounter persistence records health, poise, phase and poise-broken state; the earlier Stage 82 fix ensures intermediate poise changes are saved.
- Persistent enemy defeat and boss encounter resume paths are present and connected to the save service.
- Level flow uses persistent flags and mission progress to restore the first level's objective state.
- No additional source-level defect was confirmed in the reviewed AI state and persistence paths.

## Files changed

1. `Assets/Game/Scripts/Enemies/BossEncounterPersistence.cs`
2. `docs/ENEMY_BOSS_AI_AUDIT_STAGE_89.md`

The source file was fetched again after the update. The report was also fetched again after creation.

## Verification limits

This was a source-level audit and GitHub content verification only. No Unity compilation, Play Mode, AI simulation, Animator validation, scene/Inspector setup, performance profiling, Android build or device test was performed. Actual AI balance, pathing around level geometry, hitbox placement, difficulty progression and boss encounter feel remain unverified until Unity Editor and device testing.
