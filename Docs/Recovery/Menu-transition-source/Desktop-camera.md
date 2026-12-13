# Desktop camera/aspect and backdrop source audit — 13 December 2026

Read-only; no Editor calls or source assemblies executed. Own Mono.Cecil reader reads original Assembly-CSharp.dll as data. Selected receipts in this directory; full setter-search dumps remain external under the current chat work/aspect-source; complete source prefabs remain external in Box-complete-source.

## Desktop camera

BoxCamera.GetCameraPosition begins with UniversalInputManager.UsePhoneUI. Only true branch interpolates min/wide/extra-wide bones with TransformUtil.GetAspectRatioDependentPosition. Desktop false branch directly returns normal Closed/ClosedTutorial/ClosedTutorialPreviewRight/ClosedWithDrawer/Opened bone world position. No aspect interpolation for desktop is established; alternate bones should not be applied just because a desktop viewport is narrow.

TheBox prefab TheBoxCamera has vertical field of view20.7, perspective projection, rect0,0,1,1, near5/far425 and no additional aspect-sizing script. Serialized MonoBehaviours are BoxCamera,FullScreenEffects(disabled),FreezeFrame,UniversalAdditionalCameraData,ScreenEffectsRender. Source camera receipt includes all components.

Own Cecil call search across Assembly-CSharp for Camera.set_fieldOfView finds only BoardCameras.TweenCameraFieldOfView.MoveNext (gameplay). Camera.set_aspect only LegendarySkin.Awake and LuckyDrawIgmBackground.Awake; set_rect only OffScreenRenderFX.SetupCamera; set_pixelRect/set_projectionMatrix no calls. Firstpass/Core/UI.Core/GraphicsManagerInterface/URP were additionally searched for FOV,rect,aspect setters without extra callers. This is strong evidence for fixed20.7 desktop FOV and normal pose bones. It is not a claim to have audited every shader/render feature or serialized event/camera pass. No current real-client screenshot run at1200x900 was performed.

NativeMenuPresentation and NativeCollectionPresentation previously multiplied tangent FOV by max(1,(16/9)/aspect), expanding20.7 to27.37 at4:3, preserving horizontal bounds by shrinking content vertically. That policy was adapter code, not recovered desktop source. Literal20.7 FOV is best-supported source behavior to test; peripheral frame cropping may be expected. Verify actual interactive controls stay inside viewport before adopting.

## Backdrop

Original TheBox.TableTop is active, renderer enabled on layer0. Its material FrontScreen_TableTop (guid0cc0d80fe76634b4187f5816c3229b76) uses Hero/Self-Illumin_Diffuse, original TheBox_Table.png (guid8f02f00840b492747a06ef3ec3843058); tint(.5411765,.5411765,.5411765,1), _LightingBlend0,_Illum approximately1. Original mesh/paint and material are already imported. Source TableTop local pos(.09,-1.32,-.02), uniformscale1.0946997; source TransformOverride stores identical tablet/default transforms. TableTopMgr.Start on desktop sets m_activefalse and disables the component, leaving renderer unchanged; its renderer hide path is mobile-only/tutorial behavior. No missing desktop backdrop asset or source desktop hide is proven.

BlackFillQuad uses source BlackColorOnly/UtilityBlack with no paint; restoring it only restores black. InsideGlow uses original additive BoxGlowInside1 and remains an unbound effect, not a replacement backdrop. Current compatibility shader uses CullOff, so missing backsides are not established as cause of narrow gaps. Original source material runtime richness remains separate from the established camera/scene readiness defects.

## Recommendation

Use original fixed desktop FOV and normal bones, inspect at16:9 and4:3, retain original asset transforms. Do not use mobile bones or stretch/paint a replacement to fill gaps. Keep effects/shader parity claims limited; source evidence above addresses camera and concrete assets only.
