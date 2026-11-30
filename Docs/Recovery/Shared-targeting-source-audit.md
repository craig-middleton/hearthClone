# Shared native targeting feedback

29 November 2026. This pass shares the already installed original targeting parts
between selected minion attacks, held targeted hand spells and the existing power
path. No original client logic is executed or imported, and no art or replacement
animation curves were added. Runtime verification belongs in the checkpoint handoff.

## Source evidence

Geometry, atlas partitions and original material identities remain documented in
`Interface/Targeting-source-findings.md`. Installed `NativeTargetPart` geometry uses
the original head, hollow ring and dash vertices/UVs. The missing shader remains a
compatibility render; this pass does not certify original lighting or depth response.

The installed client's `Hearthstone_Data/Managed/Assembly-CSharp.dll` was read with
the existing Mono.Cecil metadata tools, never loaded as gameplay. SHA-256:
`2408c5eae3d5ab083b8b290a7278147159e79a3c6e72e1d922ef44028ed16afb`.

- `InputManager.ShowBullseyeIfNeeded()` starts with false. Its normal option branch,
  IL005d–0074, asks `GameState.IsValidOptionTarget(m_mousedOverCard.GetEntity(),false)`.
  IL0075–007c passes that result to `TargetReticleManager.ShowBullseye(bool)`.
- The ordinary/default reticle branch of `ShowBullseye`, IL0025–004b, finds child
  `TargetArrow_TargetMesh` and calls `RenderUtils.EnableRenderers(child,bool)`.
  It toggles the ring, rather than tinting valid targets green or replacing artwork.
- `UpdateArrowOriginPosition`, IL0041–0055, derives nonhand origins from the source
  Card transform. IL005a–00b9 switches hand/useHandAsOrigin sources to friendly/enemy
  ZoneHand transforms. The clone maps these to the current minion UI view and owner
  hand-panel transform; these are explicit placement/projection adaptations.

Metadata also exposes a dynamic original link implementation: maximum15, spacing1.2,
normal parabola height1.5 and link animation speed.5. The existing UI adapter uses a
different static Bezier spacing/projection. This pass preserves that existing adapter
instead of inventing another motion approximation. Source world-space link animation,
perspective tilt, damage indicators and full held-card positioning remain unrecovered
runtime work. The existing dragged-card ghost is unchanged.

## Integration and boundaries

`CombatInputController.BindTargeting(ribbon,resolveCurrentView)` keeps the source
view fresh across board rebuilds. Its pure feedback predicate includes living sides,
active owner, attack eligibility and Taunt. `Combat.TryAttack` still owns acceptance
and mutation; merely aiming never damages, exhausts a minion or spends mana.

`CardDragResolver.BindTargeting(ribbon)` starts a session only for actual targeted
spells. `CardTargeting.TryResolveTarget` supplies target feedback; current mana,
card ownership and living heroes also gate the ring. Accepted-pointer movement is
forwarded from CardView after its existing left-button/pointer-owner checks. Foreign
pointers cannot move or finish the active aiming session. Actual drop classification,
rule validation, spending and resolution remain unchanged.

The shared ribbon uses owner-scoped cleanup. Cancel, accepted/invalid release,
timeout, menu and new-match reset clear the current session. Clearing an old attack
or drag owner cannot remove a newer power session. Session delegates and raycast hits
are released on hide. All targeting Graphics remain nonraycastable; feedback reads
the real EventSystem results beneath the decorative geometry/ghost.

The existing `Show(Transform)` API remains supported. Root composition binds the
two controllers explicitly and gives the power path an owner-scoped session using
the same read-only `HeroPower.IsValidTarget` boundary as accepted powers. No singleton
or runtime scene search is introduced.
`VerifySharedTargeting` covers the new presentation/input lifecycle with disposable
fixtures. `VerifyCardDragInput` remains the existing actual virtual Esc/right-input
regression; both should run after composition changes.
