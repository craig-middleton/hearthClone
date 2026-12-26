# HearthClone development tools

The checked-in scene and imported assets are the starting point. Opening the project, playing a match and editing a script require no installer. Follow the [rolling handoff](../HANDOFF.md) and [roadmap](../Docs/ROADMAP.md). The [Phase 1 review](../Docs/Recovery/Phase-1-code-review.md#historical-authoring-hazards) explains the previous overwrite risks.

## Which tools to use

| Purpose | Scope |
| --- | --- |
| Verify behaviour | Run the relevant verifier in a disposable project with an isolated product name and preference directory. Some fixtures change the current match. VerifyFrontEnd also uses in-memory deck storage. |
| Maintain a specific binding | Review the exact input and output paths of the relevant installer. For example, InstallCollectionBook binds the existing book art. Run only the intended operation in a clean copy. |
| Regenerate source candidates | PrepareNativeMenu and PrepareNativeCollection validate original exports. The optional output is for review outside Unity. |
| Replace a stage or proof | InstallNativeMenu, InstallNativeCollection, InstallNativePlayableBoard, CreateRecoveredBoardProof and CreateRecoveredCardProof require explicit `regenerate: true` in their C# Main call. Use a separate disposable export and review the resulting diff. They can replace later bindings, prefabs or materials. |
| Understand a retired setup | Read [Historical](Historical/). These are text records. The Editor helper refuses both the old filenames and the archived paths. |

The retired tools cover the TestScene copy and frontend replacement (BuildHearthstoneTable, InstallFrontEnd), old card values and pool edits (InstallMageSpells, InstallKeywordMinions), obsolete plates and interface bindings (InstallBoardPlates, RefineHeroPortraits, RefineTableInterface, InstallBattlePresentation, InstallDeckPockets) and the rejected mesh study (RebuildNativeBoard). Their previous installation order is obsolete. Preserve the authored table, original assets, current card data and stored deck IDs.

## Scene authoring

[HearthSceneAuthoring](../Assets/_Project/Editor/HearthSceneAuthoring.cs) is an Editor-only dependency of scene writers. Open just the intended, clean scene in stopped Edit mode outside Prefab Mode. The helper checks path, GUID, scene count and editability before the tool proceeds. It rechecks the active save target and treats save failure as an error. A proof generator can save a newly created scene only to its designated proof path.

| Intended scene in Assets/Scenes | Tools |
| --- | --- |
| RecoveredOrgrimmarProof.unity | CreateRecoveredBoardProof, RefineRecoveredBoardLighting |
| RecoveredInterfaceProof.unity | CreateRecoveredCardProof, AddRecoveredControlsProof |
| HearthstoneTable.unity | All other scene writers |

Some tools open proofs as input. The table stays the save target. Keep unrelated edits out of the authoring copy. Scene checks cannot roll back importer, prefab, material or project setting changes. Some installers still call AssetDatabase.SaveAssets. Asset-only tools and other recovery scripts have their own requirements. Review each before use. Never load client code, run a historical chain over the working game or substitute missing original assets.

## Menu and collection source validation

Use Python 3.10+ with PyYAML. Supply the Assets directory of a complete external export. The menu retains its existing default Box-complete-source location if `--source` is omitted. Both commands validate without publishing by default.

```sh
python3 -B Tools/PrepareNativeMenu.py --source "$MENU_ASSETS"
python3 -B Tools/PrepareNativeCollection.py --source "$COLLECTION_ASSETS"
```

For a candidate add `--output "$REVIEW/NativeMenu"` or `--output "$REVIEW/NativeCollection"`. The parent must already exist outside the project and source export. Use a new directory per run. Asset copies, metadata, configuration and manifest are prepared in memory. Missing dependencies, ambiguous seeds, conflicting paths or invalid configuration stop publication. A successful run publishes the complete folder by renaming a temporary sibling. A hard interruption can leave temporary files outside the project. There is no automatic installation.

Compare the candidate with the matching folder under Assets/_Project/Art. Check GUIDs, original source hashes, existing material shader bindings and importer settings. The manifest records project-relative destinations and any assets reused by GUID. The candidate intentionally omits unrelated custom files. Never replace the whole art directory. The Unity regeneration checks expect the reviewed 149 menu and 217 collection entries under their respective Source folders. Review the manifest and update those checks deliberately if the inputs change. The collection export's lambert2 uses Unity's built-in shader GUID. Its historical shader label remains unresolved. Missing external shader dependencies are errors.

## Regression checks

Run `python3 -B -m unittest discover -s Tools/Tests -v` from the repository root. The Python checks use temporary fixtures and mock the Editor connection.

For [VerifySceneAuthoring](Tests/VerifySceneAuthoring.cs), use a disposable export of the tracked Assets, Packages and ProjectSettings with product name `HearthCloneAuthoringScratch`. Set XDG_CONFIG_HOME to a disposable directory. Copy the fixture into Assets/_Project/Editor and the 33 Tools scripts calling HearthSceneAuthoring.Save into Assets/_Project/Editor/Batch8. Run Unity 6000.7.1f1 with `-batchmode -quit -projectPath "$SCRATCH" -executeMethod VerifySceneAuthoring.Run` and check for AUTHORING PASS. The fixture switches scenes and marks scratch scenes dirty. It exercises refusal paths and reads both installed manifests. It never enters Play mode or runs a successful regeneration.
