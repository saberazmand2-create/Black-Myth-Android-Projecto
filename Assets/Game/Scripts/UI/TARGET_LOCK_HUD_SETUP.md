# Target Lock HUD Setup

## Components
1. Create a screen-space Canvas for the HUD (Overlay is simplest).
2. Under it, create a marker object with a RectTransform. Add a Slider for enemy health and a legacy UI Text for distance as children of the marker.
3. Add `AriaTargetLockHUD` to a HUD object.
4. Assign the `AriaTargetLockController`, gameplay Camera, Canvas, marker RectTransform, health Slider and distance Text.
5. Keep the marker initially active or inactive as desired; the script controls its visibility.

## Runtime
- The marker follows a point above the selected enemy.
- The health slider reflects the enemy's current and maximum health.
- The distance label displays the distance from the HUD component's GameObject to the target in metres. Place this component on Aria's root so the distance is measured from the player.
- The marker position is clamped to the screen edge when the target is near the edge. Targets behind the camera hide the marker.

## Notes
- Uses Unity's built-in `UnityEngine.UI.Text` and `Slider`; no TextMeshPro package is required.
- The HUD needs a Canvas and UI references assigned in the Inspector.
- For a Screen Space - Camera or World Space Canvas, assign its Render Camera.
- This is a basic prototype indicator; it does not draw an off-screen directional arrow or handle occlusion by walls.
- Unity compilation and device testing remain pending.
