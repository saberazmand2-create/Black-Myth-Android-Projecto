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

Suggested first transitions:
- Idle/Locomotion driven by MoveSpeed.
- Jump/Fall/Land driven by IsGrounded and Jump.
- Dodge driven by IsDodging. Use a short dodge clip and return to locomotion when IsDodging becomes false.
- Staff attack states selected by AttackStep while IsAttacking is true. Use three distinct attack states or a blend/state routing setup for combo steps 1–3.
- Guard state entered while IsGuarding is true and exited when it becomes false.

## Guardian Animator parameters
Create:
- IsMoving — Bool
- IsAttacking — Bool
- IsDefeated — Bool

Suggested transitions:
- Idle to locomotion when IsMoving is true.
- Locomotion to attack when IsAttacking is true.
- Any suitable state to defeat when IsDefeated is true.

## Placement
- Put AriaAnimatorBridge on the GameObject that owns Aria's Animator, or assign
  references manually in the Inspector.
- Put GuardianAnimatorBridge on the GameObject that owns the Guardian Animator.
- Assign gameplay references if they are not found in parent objects.

## Current limitation
The bridges only send parameters. AriaAnimatorBridge now sends IsGuarding from ReflectiveGuardController.IsActive. Actual animation clips, Avatar setup, transitions,
blend trees, animation events, and visual testing still need to be created in Unity.
No proprietary game animations or Black Myth: Wukong assets are included.
