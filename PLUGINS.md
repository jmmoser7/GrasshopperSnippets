# Components in the 42 examples

Use **Rhino 9 for Windows with Grasshopper** and **Grasshopper Snippets 2.1**. The [combined download](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnippets-Rhino9-Windows.zip) supplies the GHA, definitions, tags and previews. You can work offline.

- Rhino supplies Grasshopper, Rhino model tools, C# scripting and Kangaroo 2. If any of those components are missing, check the Rhino installation and Grasshopper’s disabled plugins.
- The GHA supplies the browser, Launcher and helpers referenced by the examples. The helpers load with the definitions and stay hidden in the toolbar. Update older copies of the GHA before opening the files.
- The saved examples need no separate component packs, project server or external model. To use the model, layer and export tools, supply your own objects and check the target folder. Export and launcher buttons are manual actions.

## Replacements in this release

These helpers use distinct component IDs and implement the operations needed by the included examples. Other definitions that use the original plugins still need those plugins.

| Earlier library | Operations included in the GHA |
|---|---|
| HoneyBadger2024, a custom plugin | GetY, GetZ, Inflection Points, ShortSort, numeric Tween, Universal Flipper, ExtendCurve, Smooth, Orthotope |
| TreeSloth | Shift Paths and Flip Last |
| Heteroptera | Normalizer and Center |
| Weaverbird | Naked mesh boundaries |
| MeshEdit Components | Mesh Area and Mesh Volume with centroids |
| Pufferfish | Offset Mesh and Offset Surface |
| Sasquatch | Shrink Trimmed Faces |
| GrasshopperSnipets | Launcher, included under the original component ID |

## By definition

Every row uses Grasshopper. The middle column lists additional Rhino tools. A dash means the definition uses no components from that column.

| Definition | Included with Rhino | Included in the GHA |
|---|---|---|
| Canopies - 01 Smooth centerline | Kangaroo 2 (Anchor, Rod, ZombieSolver) | Inflection Points |
| Canopies - 02 Offset edges | — | GetY, GetZ, Normalizer, Shift Paths, ShortSort, Tween (Any), Universal Flipper |
| Canopies - 03 Loft roof arcs | — | Flip Last, GetZ |
| Canopies - 04 Shape louvers | — | ExtendCurve, Flip Last, GetZ, Normalizer, Shift Paths |
| Canopies - Estimate rain coverage | C# | GetZ, Naked Boundary, Orthotope, Smooth |
| Concentric circles | — | — |
| Connections - Bolted splice | Rhino model tools | Launcher |
| Connections - High strength | Rhino model tools | Launcher |
| Connections - Tapered pin | Rhino model tools | Launcher |
| Connections - Timber end | Rhino model tools | Launcher |
| Connections - Universal pin | Rhino model tools | Launcher |
| Coordinates - Combine transforms | Rhino model tools | — |
| Coordinates - Orient between frames | Rhino model tools | — |
| Coordinates - Rotate to north | Rhino model tools | — |
| Coordinates - Translate between origins | Rhino model tools | — |
| Curves - Bend through anchors | C# | — |
| Curves - Relax with bending goals | Kangaroo 2 (Anchor, Collider, OnPlane, Rod, Solver) | Normalizer |
| Curves - Rolling ball fillet | C# | — |
| Curves - Smooth a spline | — | Smooth |
| Data - Explore tree operations | — | Launcher, Shift Paths |
| Data - Sort geometry by area and volume | — | Mesh Area, Mesh Volume |
| Data - Trim ranges along lines | — | Normalizer, Shift Paths |
| Files - Export model objects | C#, Rhino model tools | — |
| Landscape - Form mesh mounds | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer |
| Landscape - Patch raised ground | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer, Orthotope |
| Landscape - Shape planting mounds | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer, Orthotope |
| Layers - Rename by color | Rhino model tools | — |
| Massing - Preserve total floor area | Rhino model tools | — |
| Panels - Add gaps on curved surfaces | — | Flip Last, Shift Paths, Tween (Any) |
| Panels - Square aspect ratio | C# | — |
| Panels - Subdivide a curved surface | — | — |
| Panels - Transfer surface trims | — | — |
| Patterns - Alternate grid cells | — | — |
| Patterns - Aperiodic hat tiles | C# | — |
| Patterns - Filter geometry by boundary | — | — |
| Polygon tower | — | — |
| Solids - Convert extrusions to BReps | — | — |
| Sphere array | — | — |
| Structures - Inflate an ETFE cushion | — | — |
| Structures - Ionic column | C# | GetZ |
| Structures - Rectangular Y columns | Rhino model tools | Center, GetZ, Offset Surface, Shift Paths, ShortSort, Shrink Trimmed Faces |
| Structures - Smooth Y joints | Kangaroo 2 (MultiPipe), Rhino model tools | Flip Last, GetZ, Offset Mesh, Offset Surface, Shift Paths, ShortSort |

The [component inventory](https://github.com/jmmoser7/GrasshopperSnippets/blob/main/docs/components.csv) lists the distinct top-level component names and assemblies recorded for each definition in Rhino 9. The nested frame selector uses standard Grasshopper components.

## How the examples were checked

Each file was opened, inserted through the plugin into an empty Grasshopper document, and solved with its saved inputs in Rhino 9.0.26300.9401 on Windows. The checks cover missing components, object counts, failed objects, solver errors and warnings. They do not exercise every slider combination, certify engineering results or press buttons that write files. Data operations may show no viewport geometry until you supply model objects.

Project names and server paths have been removed. Examples with site-specific inputs use demonstration data. Original previews are retained where suitable. Other previews show the Grasshopper canvas. Closed mesh boundaries may start at a different vertex, so the rain example’s smoothing can differ slightly from the original. The Ionic column opens at detail level 1 to keep generation time manageable. Level 2 adds ornament and may take longer than the script’s time limit.
