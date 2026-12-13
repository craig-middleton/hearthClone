# Original door / collection scene order — 13 December 2026

Read-only original client metadata/IL, never assembly execution. The bundled Mono
runtime executes only our InspectManagedMetadata.exe, which opens Assembly-CSharp
with Mono.Cecil ReadAssembly. No Unity API or repo mutation performed.

## Source identity

Original installed Assembly-CSharp.dll SHA256: `2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb`.
Exact original excerpts: Scene-order.il.txt. Full dumps and original sources remain external in the current chat work/door-source and work/thebox-il.txt.

## Enter collection

1. SceneMgr Mode values HUB3 -> COLLECTIONMANAGER5. Before unloading old HUB,
   Box.OnScenePreUnload calls Box.ChangeState(LOADING3).
2. LOADING config (InitializeStateConfigs IL0120..0174): logo HIDDEN1,
   door CLOSED0, disk LOADING0, drawer ignore=true, camera ignore=true,
   event dressing inactive0. From stable HUB_WITH_DRAWER this changes only disk
   mainmenu180 -> loading0. Do not close the drawer or move camera to closed bone.
3. SceneMgr.SwitchMode coroutine waits Box.HasPendingEffects()==false before
   unloading previous scene and loading next. Box pending counter is incremented
   by every changed part OnAnimStarted and decremented by OnAnimFinished; all
   changed part tweens must complete, not just the door.
4. CollectionManagerScene instantiates the actual original CollectionManager
   prefab. Its readiness coroutine waits CollectibleDisplay.IsReady().
   CollectibleDisplay.ShouldStartShown()==true; AbsSceneDisplay initialises its
   SlidingTray immediately at shown state (animate=false).
5. SceneMgr.NotifySceneLoaded adds the source .15s loaded delay for collection
   (ShouldUseSceneLoadDelays=true); this is a post-readiness delay, not timeout.
6. Only then Box.OnSceneLoaded -> ChangeStateToReflectSceneMode -> OPEN7.
   Thus ready collection content is already present behind the opening doors.
7. OPEN config (IL021f..0273): logoHIDDEN1, doorOPENED1,diskLOADING0,
   drawerCLOSED_BOX_OPENED1,cameraOPENED4,eventdressinginactive0.
   Disk already LOADING so no second disk state-change tween/sound.

## Return hub

1. Box.OnScenePreUnload sees next HUB3 and calls ChangeStateToReflectSceneMode(HUB),
   targeting HUB_WITH_DRAWER6 before collection unload.
2. HUB6 config: logoHIDDEN1,doorCLOSED0,diskMAINMENU1,drawerOPENED2,
   cameraCLOSED_WITH_DRAWER3,eventdressingactive1.
3. SceneMgr.SwitchMode still waits Box.HasPendingEffects()==false. Collection
   scene remains alive during closing doors/camera/drawer. Only after all source
   box motion finishes does CollectionManagerScene.Unload run.
4. Collection is NOT hidden at return entry. Its camera/display pose must remain
   consistent under the common source Box camera until source doors cover it.

## Source timing

Existing source configuration already contains original values: disk loading/main
state delay .1 + duration .17 ease0(easeInQuad) => .27s stage when changed;
doors .35s ease0; camera .7s ease4(easeOutCubic); desktop drawer1s linear21
close / easeOutBounce24 open. LOADING ignores drawer/camera. On OPEN disk is
unchanged after loading stage. Return completion waits1s drawer, not.35s doors.

LoadingScreen.DoesShowLoadingScreen returns true only if either mode GAMEPLAY4.
HUB/collection has no source fade, so do not add a black fade as a repair.

## Limits

This establishes scene/content order and original box state config, not complete
original collection cover/page capture/material/shader fidelity. Source cover is
still missing from current selected export and must not be synthesized. Original
network/streaming readiness is adapted locally; do not invent fixed network delay.
