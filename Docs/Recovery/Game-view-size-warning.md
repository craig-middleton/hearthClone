# Repeated GameView size warning fixed

3 December2026. User explicitly requested the fix. Editor GameView was selected at
4K UHD3840x2160 on a renderer reporting128MB graphics memory. Installed Unity6.6
metadata shows GameViewSizes.GetRenderTargetSize allows
memoryMB*.2/12*1024*1024 pixels:2,236,962 here.4K exceeds it. Its clamp formula produces
1121.735798x630.976386, exactly the logged dimensions. GameView.OnGUI logs on EVERY
repaint when m_TargetClamped is true; no once-only guard exists. This explains the
flood independently of game shaders or card motion. LowResolution toggle does not
bypass the fixed-resolution budget.

Tools/SetSafeGameViewResolution.cs selects the existing FullHD1920x1080 preset
(2,073,600pixels, belowbudget), repaints30times and checks m_TargetClamped=false.
It also updates an active reference fixture's saved restore index so cleanup cannot
put the unsafe4K choice back. No console filter/warning suppression, scene setting,
player graphics quality, assets or resolution limit was modified. The current local
Editor layout stores this choice; GitHub clones rerun the tool if needed.

Actual live verification: target1920x1080, clampedfalse,128MB confirmed; old Console
cleared then the repair/repaint probe repeated while Play/auto-tick active and fresh
Console reported0errors/0warnings. Then Play stopped and auto-tickoff.4K andQHD exceed
this renderer's reportedbudget; FullHD and1136x768 reference captures fit. Metadata
inspection only: UnityEditor.CoreModule.dll, GameView.OnGUI IL02eb-0324;
GameViewSizes.GetRenderTargetSize IL00ed-01a9. Bulk local IL dump is outsideGit at
/tmp/hc-gameview-sizing-il.txt; this note records exact methods/conditions/numericproof.
