# Original camera and viewport investigation

11 December2026. Read-only audit for the remaining mulligan composition gap.
Original source files were not modified, imported for execution, or invoked.
`Tools/PrepareMulliganProjectionEvidence.py` reproduces the focused metadata/IL
inspection and records original hashes under `Mulligan-projection-source/`.

## Serialized camera facts

Box-complete-source `BoardCameras.prefab` is in
`essential_base_qualityhigh_global-content-0.unity3d`, not the global prefab bundle.
Its Main Camera has:

- `field of view=34.870445`, perspective mode, near1/far30.
- `m_FOVAxisMode=0`: vertical-axis authoring. It is not a serialized horizontal
 34.87° field that was accidentally treated as vertical.
- `m_projectionMatrixMode=1`, `m_GateFitMode=2`, sensor36×24, focal50, no lens shift.
 These physical-camera metadata alone do not establish a runtime physical gate or
 a4:3 aspect correction. No client `Camera.set_usePhysicalProperties` call was found.
- Full normalized viewport `(0,0,1,1)` and no target texture.
- Main Camera localposition `(-7.795346,19.597504,-5.965445)`, quaternion
 `(.68707883,0,0,.7265829)`, scale1. Parent BoardCameras is position0/identity/scale1.
 No hidden parent scale explains the missing framing multiplier.

`BoardCameras::.ctor` defaults FOV34.87045 and zoomed25. MainCamera.Awake configures
URP camera stacking/MSAA and registers the base camera. CameraManager.set_BaseCamera
adds the overlay camera to the stack and changes its render type; it does not fit
or rescale the board projection. The earlier Mercenaries-only zoom25 finding stands.

## Broader camera-call audit

The own Mono.Cecil call reader scanned48non-Unity/non-framework Managed assemblies
for direct camera projection/aspect/rect/pixelRect/nonJitteredProjection/FOV setters.
Full source assembly paths/hashes, scan needles and positive caller IL are preserved
in `Mulligan-projection-source/Source.json` and neighbouring files.

- `Camera.set_projectionMatrix`: RenderToTextureUtils.LightWeightCamera only.
- `Camera.set_aspect`: LegendarySkin/LuckyDrawIgmBackground plus generic PlayMaker
 TweenCamera. No ordinary board/mulligan fit caller was found.
- `Camera.set_rect`: OffScreenRenderFX.SetupCamera plus generic PlayMaker TweenCamera.
 No pixelRect or nonJitteredProjection setter caller was found in these assemblies.
- `Camera.set_fieldOfView`: BoardCameras tween and generic PlayMaker camera actions.

A further route **does bypass Camera setters**: `CameraOverridePass` sets URP raster
view/projection matrices. Its only projection-override caller in the client is
`Hearthstone.UI.PopupRoot.SetMatrixProjection` (preserved focused IL). That method
uses the existing main-camera FOV/aspect and overlay WidthScale/HeightScale roots
to build a popup-specific perspective/depth matrix. It is not evidence of a global
4:3 board fit. Ordinary MulliganButton/banner prefabs have layer0 and no PopupRoot
components. This audit did not establish an ordinary mulligan activation of that
popup projection route; do not install it as though one was proven.

Additional URP-library inspection found no camera projection/aspect setter. Its
Matrix4x4.Perspective callers are stock RenderObjectsPass custom-camera handling
and light-cookie projection. No `overrideCamera:1` asset was found in the inspected
Box export. Exported assets do not prove the complete installed pipeline settings.

The literal1.333333 appears in client resolution filtering and aspect classification
(ScreenResizeDetector), not a recovered board camera correction. ScreenResizeDetector
updates screen dimensions/device data and dispatches resize events; the reviewed
method does not itself modify camera geometry.

## What the reference supports

The supplied620×350image is strongly consistent with a4:3-authored horizontal view
shown at a wider aspect. With source vertical FOV F and current aspect A, a
reference-fit compatibility projection can use:

```text
verticalFOV = 2 atan(tan(F/2) × (4/3) / A)
```

At A=620/350 this gives about26.60°, an image-space magnification of1.32857 against
current height-fit34.87°. The parent's independent geometric calculation moves
card spacing111→147, ConfirmcentreY276.6→309.96 and width55.44→73.66, close to the
previous approximate reference readings149/313/70–73. This is compelling **reference
framing evidence**, not proof of the current installed client's runtime camera law.
The reference's exact era/crop is unknown; a remaining small horizontal displacement
must not be dressed up as a recovered source transform.

Root is implementing this as an explicitly labelled reference-derived compatibility
projection for mulligan foreground only, retaining source worldpoints/assets and
preserving the approved normal board camera. That implementation and its actual
Unity verification are documented by root separately. This audit made no runtime,
scene or camera changes. No exact live-current/reference parity claim follows from
this source investigation.

## Header-specific follow-up

The original banner wrapper has no `AspectRatioDependentPosition` component.
`BoardStandardGame` has two such components, attached only to ManaTrayHiddenBone
and ManaTrayShownBone. ChoiceBanner→Bones→BoardStandardGame remains identity/unit
apart from ChoiceBanner's known position; none of those ancestors owns this aspect
component. The focused component data, source hashes and TransformUtil IL are now
included in the reproducible evidence.

Consequently, the small residual header displacement/clipping after a shared4:3
reference fit is not resolved by a recovered header aspect-dependent transform.
If a separate header viewport-margin adaptation is used to match the supplied
image, describe it as reference-derived compatibility layout. Do not present it as
original ChoiceBanner runtime movement or install an invented animation curve.
