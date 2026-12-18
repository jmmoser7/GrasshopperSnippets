# Components in the 63 examples

For the separate **Vaulted Shell** example, see its [installation guide](Advanced/VaultedShell/) and [list of components, library IDs and counts](Advanced/VaultedShell/components.csv).

Use **Rhino 9 for Windows with Grasshopper** and **Grasshopper Snippets 2.1**. The [combined download](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnippets-Rhino9-Windows.zip) supplies the GHA, definitions, tags and previews. You can work offline.

- Rhino supplies Grasshopper, Rhino model tools, C# scripting and Kangaroo 2. If any of those components are missing, check the Rhino installation and Grasshopper’s disabled plugins.
- The GHA supplies the browser, Launcher and helpers referenced by the examples. The helpers load with the definitions and stay hidden in the toolbar. Update older copies of the GHA before opening the files.
- The saved examples need no separate component packs, project server or external model. To use the model, layer and export tools, supply your own objects and check the target folder. Export and launcher buttons are manual actions.

## What changed in library 2.2

The 21 [new examples](https://github.com/jmmoser7/GrasshopperSnippets/blob/v2.2.0/GALLERY.md) work with the existing 2.1 GHA. Their original project files used additional tools. The public versions use sample geometry and focus on the operations below.

| Earlier dependency | Public example and scope |
|---|---|
| Ladybug Tools | The daylight example uses a geometric sun path and ray tests in C#. It estimates clear-sky hours and omits weather, diffuse light and reflections. |
| Isopod and Isopod2 | The two setback examples sample distances and smooth the resulting contours in Grasshopper. |
| Heron and Impala | The terrain example starts with XYZ points, culls duplicates and triangulates in XY. It does not import LAZ files or resample an external point cloud. |
| Grasshopper_UI and horsterCameraControl | The named-view and camera examples use RhinoCommon with manual buttons. The soffit example uses ordinary controls. |
| HoneyBadger2024 and TreeSloth | The sightline example uses native mesh rays and bundled helpers for bounds and tree paths. |
| Sasquatch and Pufferfish | The structural and floor examples use Grasshopper geometry operations and the helpers below where needed. |

The vault, louvers and soffit examples demonstrate geometry and layout. Site grids, openings, office materials, fabrication details and automatic model publishing are excluded. The model-layer example uses sample objects in memory. No external logging is required by the new examples.

## Included helpers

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
| Analysis - Map sightlines | C# | Orthotope, Shift Paths |
| Canopies - 01 Smooth centerline | Kangaroo 2 (Anchor, Rod, ZombieSolver) | Inflection Points |
| Canopies - 02 Offset edges | — | GetY, GetZ, Normalizer, Shift Paths, ShortSort, Tween (Any), Universal Flipper |
| Canopies - 03 Loft roof arcs | — | Flip Last, GetZ |
| Canopies - 04 Shape louvers | — | ExtendCurve, Flip Last, GetZ, Normalizer, Shift Paths |
| Canopies - Estimate rain coverage | C# | GetZ, Naked Boundary, Orthotope, Smooth |
| Canopies - Size a roof for angled rain | C# | GetZ, Mesh Area, Naked Boundary, Orthotope |
| Circulation - Model an escalator | C# | — |
| Concentric circles | — | — |
| Connections - Bolted splice | Rhino model tools | Launcher |
| Connections - High strength | Rhino model tools | Launcher |
| Connections - Tapered pin | Rhino model tools | Launcher |
| Connections - Timber end | Rhino model tools | Launcher |
| Connections - Universal pin | Rhino model tools | Launcher |
| Coordinates - Align a directional marker | — | — |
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
| Daylight - Estimate direct sun hours | C# | — |
| Facades - Sweep a mullion profile | — | GetZ |
| Facades - Vary louver spacing | — | GetZ, Normalizer |
| Files - Export model objects | C#, Rhino model tools | — |
| Landscape - Form mesh mounds | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer |
| Landscape - Patch raised ground | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer, Orthotope |
| Landscape - Shape planting mounds | Kangaroo 2 (TriRemesh) | GetZ, Naked Boundary, Normalizer, Orthotope |
| Landscape - Trace setbacks from a solid | C# | Orthotope |
| Landscape - Trace setbacks | C# | Orthotope |
| Landscape - Triangulate survey points | C# | GetZ |
| Layers - Group objects by color | C#, Rhino model tools | — |
| Layers - Rename by color | Rhino model tools | — |
| Lighting - Arrange soffit strips | C# | — |
| Massing - Preserve total floor area | Rhino model tools | — |
| Massing - Rebuild rounded floor plates | — | GetZ |
| Meshes - Split with a cutter | C# | — |
| Panels - Add gaps on curved surfaces | — | Flip Last, Shift Paths, Tween (Any) |
| Panels - Square aspect ratio | C# | — |
| Panels - Subdivide a curved surface | — | — |
| Panels - Transfer surface trims | — | — |
| Patterns - Alternate grid cells | — | — |
| Patterns - Aperiodic hat tiles | C# | — |
| Patterns - Filter geometry by boundary | — | — |
| Polygon tower | — | — |
| Roads - Build a three-way junction | C# | — |
| Solids - Convert extrusions to BReps | — | — |
| Sphere array | — | — |
| Structures - Diamond Y columns | Rhino model tools | GetZ, Shift Paths, ShortSort |
| Structures - Inflate an ETFE cushion | — | — |
| Structures - Ionic column | C# | GetZ |
| Structures - Paired timber Y columns | Rhino model tools | GetZ, Offset Surface, Shift Paths, ShortSort |
| Structures - Rectangular Y columns | Rhino model tools | Center, GetZ, Offset Surface, Shift Paths, ShortSort, Shrink Trimmed Faces |
| Structures - Sculpt a ribbon arch | Rhino model tools | Center, GetZ, Orthotope, Shift Paths |
| Structures - Smooth Y joints | Kangaroo 2 (MultiPipe), Rhino model tools | Flip Last, GetZ, Offset Mesh, Offset Surface, Shift Paths, ShortSort |
| Structures - Timber barrel vault | Rhino model tools | Flip Last, GetY, GetZ, Offset Surface, Shift Paths, ShortSort |
| Views - Preview a camera path | C# | — |
| Views - Restore a named view | C# | — |

The [component inventory](https://github.com/jmmoser7/GrasshopperSnippets/blob/main/docs/components.csv) lists the distinct top-level component names and assemblies recorded for each definition in Rhino 9. The nested frame selector uses standard Grasshopper components.

## How the examples were checked

Each file was opened, inserted through the plugin into an empty Grasshopper document, and solved with its saved inputs in Rhino 9.0.26300.9401 on Windows. The checks cover missing components, object counts, failed objects, solver errors and warnings. The saved and inserted wire counts matched in each of the 63 definitions. They do not exercise every slider combination, certify engineering results or press buttons that write files. Data operations may show no viewport geometry until you supply model objects.

Project names and server paths have been removed. Examples with site-specific inputs use demonstration data. Original previews are retained where suitable. Other previews show the Grasshopper canvas. Closed mesh boundaries may start at a different vertex, so the rain example’s smoothing can differ slightly from the original. The Ionic column opens at detail level 1 to keep generation time manageable. Level 2 adds ornament and may take longer than the script’s time limit.
