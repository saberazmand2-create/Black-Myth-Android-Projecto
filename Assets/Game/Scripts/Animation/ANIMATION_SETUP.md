# Animation bridge setup

These scripts connect gameplay code to Animator Controllers. They do not contain
animation clips, character models, rigs, or finished motion capture.

## Aria Animator parameters
Create these parameters with the exact spelling and type:
- MoveSpeed — Float
- IsGrounded — Bool
- IsDodging — Bool
- IsAttacking — Bool
- IsGuarding — Bool
- AttackStep — Int
- Jump — Trigger
- Hit — Trigger
- ParrySuccess — Trigger
- IsDefeated — Bool

Suggested first transitions:
- Idle/Locomotion driven by MoveSpeed.
- Jump/Fall/Land driven by IsGrounded and Jump. AriaPlayerInput raises JumpPressed when PressJump() is accepted; AriaAnimatorBridge listens to that event and fires the Jump trigger automatically. The UI jump button only needs to call PressJump().
- Dodge driven by IsDodging. Use a short dodge clip and return to locomotion when IsDodging becomes false.
- Staff attack states selected by AttackStep while IsAttacking is true. Use three distinct attack states or a blend/state routing setup for combo steps 1–3.
- AttackStep represents the strike that is currently playing. It should remain unchanged throughout that swing and change only when the next combo strike actually starts.
- For chained attacks, configure transitions between Attack 1, Attack 2, and Attack 3 using the next AttackStep value while IsAttacking remains true. Do not rely only on a brief IsAttacking=false pulse between chained strikes.
- Set each attack state's clip length and transition timing to match the Combat component's attackDuration. Tune hitMoment to the visible contact point in that clip, and keep comboInputWindow plus comboInputPreBuffer inside the intended late portion of the swing.
- Until real clips are assigned and tested, the default timing values are placeholders rather than validated animation timings.
- Guard state entered while IsGuarding is true and exited when it becomes false. A successful timed parry also fires ParrySuccess; route it to a brief original defensive reaction, then return to the current state.
- Hit Reaction entered by the Hit trigger after a non-lethal damage event. Give this transition suitable priority over locomotion/attack/guard states, then return according to the current gameplay parameters.
- Defeat entered when IsDefeated becomes true. This should take priority over Hit Reaction.

## Guardian Animator parameters
Create:
- IsMoving — Bool
- IsAttacking — Bool
- IsDefeated — Bool
- Hit — Trigger (light hit reaction)
- HitHeavy — Trigger (heavy hit reaction)
- IsStaggered — Bool
- IsPoiseBroken — Bool (bosses only)
- SpecialAttackType — Int (0 = none, 1 = Ground Slam, 2 = Heavy Strike)
- SpecialAttackTelegraph — Trigger

Suggested transitions:
- Idle to locomotion when IsMoving is true.
- Locomotion to attack when IsAttacking is true.
- Any suitable state to the light Hit Reaction when Hit is triggered; use HitHeavy for a stronger reaction. Both should return according to the current AI state.
- Give ordinary hit reactions a short, non-looping duration. The bridge suppresses repeated reactions during a short lock window (0.22 seconds by default); a heavy hit may replace an active light reaction, but not vice versa.
- Priority order: IsDefeated, then IsStaggered / IsPoiseBroken, then HitHeavy, then Hit. Stagger and poise-break must not be interrupted by ordinary hit reactions.
- Enter the Stagger state while IsStaggered is true. This should interrupt movement and attack, then return to the state selected by the AI when the bool becomes false.
- Give IsDefeated the highest priority, followed by IsStaggered; defeat must override hit and stagger reactions.
- When SpecialAttackTelegraph is triggered, route to a readable anticipation pose/animation based on SpecialAttackType. Return to the appropriate state after the special attack resolves. If the AI cancels the windup (for example, due to stagger/parry), the bridge resets the pending trigger and clears SpecialAttackType so a stale telegraph does not play afterward.
- When the AI cancels a normal attack windup, the bridge resets the pending AttackTelegraph trigger. Verify the Animator transitions return cleanly to the current AI state.
- The AI emits SpecialAttackTelegraphed with attack type, effect radius, and warning duration; use these values for a future ground warning decal/ring and animation timing. The bridge currently triggers Animator parameters only; it does not create a visible ground marker.

## Placement
- Put AriaAnimatorBridge on the GameObject that owns Aria's Animator, or assign
  references manually in the Inspector.
- Put GuardianAnimatorBridge on the GameObject that owns the Guardian Animator.
- Assign gameplay references if they are not found in parent objects.

## Current limitation
The bridges only send parameters. AriaAnimatorBridge now sends IsGuarding from ReflectiveGuardController.IsActive. GuardianAnimatorBridge also forwards special-attack telegraph events to SpecialAttackType and SpecialAttackTelegraph. Actual animation clips, Avatar setup, transitions,
blend trees, animation events, and visual testing still need to be created in Unity. Hit triggers are emitted only for non-lethal damage. Since Stage 66, GuardianAnimatorBridge receives the Defeated event immediately; EnemyHealth keeps the GameObject active for a configurable defeat delay (2.5 seconds by default), allowing the Animator to play its defeat state before deactivation.
No proprietary game animations or Black Myth: Wukong assets are included.

## Timed parry animation hook
- AriaAnimatorBridge listens to AriaHealth.ParrySucceeded and fires the ParrySuccess trigger.
- Create a ParrySuccess — Trigger parameter in Aria's Animator Controller.
- Route it to a short defensive counter pose/reaction and return to the active locomotion or guard state. The clip itself is not included.
- The parry timing is gameplay-driven (0.22 seconds by default); tune the clip and window together only after testing in Unity.


## Stagger system notes
- EnemyHealth accumulates stagger separately from health. The default threshold is 100 points and the meter decays by 18 points per second when not full.
- Aria's combo steps apply 18, 24, and 40 stagger points respectively. These are prototype tuning values and can be changed in the Combat component Inspector.
- When the threshold is reached, IronstoneGuardianAI pauses its normal behavior for 1.15 seconds by default and exposes IsStaggered to the Animator bridge.
- Add an optional Stagger Meter UI later by listening to EnemyHealth.StaggerChanged and reading StaggerMeter / StaggerThreshold.
- This is a gameplay state hook only: an actual stagger animation clip and Animator transitions still need to be authored and tested in Unity.


## Boss poise setup
- Add BossPoiseController to a boss GameObject that also has EnemyHealth. EnemyHealth automatically forwards stagger power to BossPoiseController when both components are on the same GameObject.
- Suggested prototype defaults: 240 maximum poise, 12 poise recovery per second, 2 seconds in the broken state, 1.5 seconds before recovery resumes, and 35% poise restored after the break.
- BossPoiseController raises PoiseBroken when poise reaches zero. EnemyHealth forwards this as StaggerTriggered so the existing AI stagger reaction can pause the boss. The AI uses the boss break duration when BossPoiseController is present.
- The Animator bridge exposes IsPoiseBroken separately from IsStaggered. Use IsPoiseBroken for the boss-specific vulnerable/break animation and IsStaggered for the general hit-stun reaction.
- To make a normal enemy into a boss, add BossPoiseController to the same GameObject as EnemyHealth and configure the values in the Inspector. Do not add a second IDamageable component.
- The poise controller is a gameplay foundation only. Boss phase changes, unique attack patterns, vulnerability damage multipliers, and actual animation clips are separate future work.


## Guardian normal attack warning (Stage 34)

Add a Trigger parameter named `AttackTelegraph` to the Guardian Animator Controller. Connect it to a short, clearly readable normal-attack windup animation. `GuardianAnimatorBridge` fires this trigger when `IronstoneGuardianAI` begins a normal melee windup. Keep this cue visually distinct from `SpecialAttackTelegraph`, which is reserved for Ground Slam and Heavy Strike. The source event also drives the normal-attack countdown in `BossHUDController`. A successful parry or stagger cancels the normal attack warning; verify the transition back to the stagger animation in Unity.


## Guardian defeat animation lifecycle (Stage 66)

- Add a non-looping defeat clip and a transition driven by the `IsDefeated` Bool.
- Give the defeat transition the highest priority over movement, attack, hit and stagger states.
- `GuardianAnimatorBridge` sets `IsDefeated` directly when `EnemyHealth.Defeated` fires, rather than waiting for its next Update.
- `EnemyHealth.Defeat Deactivation Delay` must be long enough for the authored clip and transition to finish. Its default 2.5 seconds is only a placeholder and must be tuned to the real clip.
- The AI and CharacterController stop on defeat, but the Animator bridge remains active until the delayed GameObject deactivation.
- On respawn, the Guardian is reactivated and the Animator must return to a valid idle/locomotion state after `IsDefeated` becomes false.

The lifecycle is code-wired but still requires Animator Controller setup and Unity Play Mode verification.
