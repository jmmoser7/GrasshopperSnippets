# Rhino 9 validation

The example was inserted through Grasshopper Snippets 2.1 into a blank Grasshopper document in Rhino 9.0.26300.9401 on Windows. The Rhino model started in feet with 0.001 ft absolute tolerance and 1° angle tolerance. It had no geometry or block definitions. The test folder had no model references or input folder.

| Check | Result |
|---|---|
| Insertion | 547 objects. No missing top-level components. |
| Default solution | 223.2 seconds on the test computer. No top-level errors or warnings. |
| Output | 5,330 valid Breps and 1,410 valid block instances. The data tree retains 1,794 empty positions. |
| Document changes | No Rhino objects or block definitions created. |
| Nested checks | Four errors and 88 components with warnings in the first level of clusters. Details below. |

## Known messages and limits

Two **Is Planar** components report that a surface plane could not be found. Two **Center** components report a null input in an optional sorting branch. The same four messages occurred in the model-backed run. Several downstream inputs receive empty branches. These messages remain visible when inspecting the clusters.

The result matched the model-backed counts at 538 retained top-level objects. Two routing parameters now carry the 295 grid and level shapes instead of a file path. Matching counts do not establish that every face is identical. The screen previews show the Brep surfaces in illustrative colors and omit the separate fixture instances. Check intersections and tolerances after changing dimensions. This is a design study.

## File checks

The scan covered the root and 224 distinct nested archives, 4,030 stored geometry records and 71 shapes in eleven embedded fixture definitions. It found no active model or file readers, export scripts, external geometry IDs, original user or project markers, or stored file paths. The helper uses the Rhino and Grasshopper SDKs. Its [component list](components.csv) includes the other required add-ons.

The release build omits the source revision stamp. Its compiled methods and embedded resource were checked against the full-solution build. SHA-256 checksums for the distributed files follow.

| File | SHA-256 |
|---|---|
| Vaulted Shell.gh | `b7610cb1b6e9a13759b884a4bf30a94a1f1a71370441639b6c2bcc458f3e2115` |
| EnvelopeTools.gha | `6273bb7d46b71d1cdc2cd6e4793d2a2bf16f78d98c27d2f63dfa1122b269c374` |
