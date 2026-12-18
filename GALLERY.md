# New in the 2.2 library

[Download all 63 examples with the plugin](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnippets-Rhino9-Windows.zip) · [Update only the library](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/Snippets.zip) · [Install on Windows](README.md#install-on-windows)

Open **Snippets → Browse snippets…** and search by the title or tags below. Select **Insert** to add a copy to the current document. Geometry previews show selected outputs at the saved settings. Colors and camera angles may differ in Rhino.

## Study light and shelter

| Estimate direct sun hours | Map sightlines | Size a roof for angled rain |
|---|---|---|
| ![Preview of estimate direct sun hours](Snippets/Daylight%20-%20Estimate%20direct%20sun%20hours.png) | ![Preview of map sightlines](Snippets/Analysis%20-%20Map%20sightlines.png) | ![Preview of size a roof for angled rain](Snippets/Canopies%20-%20Size%20a%20roof%20for%20angled%20rain.png) |
| Trace half-hourly rays from a sample courtyard to an approximate sun path. This geometric estimate excludes weather, diffuse light and reflections. | Test lines between two sample meshes against three screens. Vertex colors show how much is visible. | Project rays from a protected area to estimate the roof outline needed at the selected height and rain angle. |

## Shape terrain

| Triangulate survey points | Trace setbacks | Trace setbacks from a solid |
|---|---|---|
| ![Preview of triangulate survey points](Snippets/Landscape%20-%20Triangulate%20survey%20points.png) | ![Preview of trace setbacks](Snippets/Landscape%20-%20Trace%20setbacks.png) | ![Preview of trace setbacks from a solid](Snippets/Landscape%20-%20Trace%20setbacks%20from%20a%20solid.png) |
| Cull duplicate points, triangulate in XY and shade by elevation. Replace the sample points with your own XYZ data. | Trace nine setback loops around a curved footprint using a sampled distance field. | Project a solid to its footprint, then trace and smooth distance contours. |

## Detail a facade or ceiling

| Sweep a mullion profile | Vary louver spacing | Arrange soffit strips |
|---|---|---|
| ![Preview of sweep a mullion profile](Snippets/Facades%20-%20Sweep%20a%20mullion%20profile.png) | ![Preview of vary louver spacing](Snippets/Facades%20-%20Vary%20louver%20spacing.png) | ![Preview of arrange soffit strips](Snippets/Lighting%20-%20Arrange%20soffit%20strips.png) |
| Build a section from two rectangles and sweep the profile along a curved rail. | Edit the spacing graph and blade depth on two curved facade panels. | Divide a vaulted soffit into panels and adjust the spacing, orientation and width of light strips. |

## Build with timber

| Timber barrel vault | Diamond Y columns | Paired timber Y columns |
|---|---|---|
| ![Preview of timber barrel vault](Snippets/Structures%20-%20Timber%20barrel%20vault.png) | ![Preview of diamond y columns](Snippets/Structures%20-%20Diamond%20Y%20columns.png) | ![Preview of paired timber y columns](Snippets/Structures%20-%20Paired%20timber%20Y%20columns.png) |
| Build a vaulted roof with timber framing and soffit louvers along a centerline. | Loft branching guides through diamond profiles to generate six columns. | Generate paired arms, connectors and stems along a line of columns. |

## Model buildings and circulation

| Sculpt a ribbon arch | Rebuild rounded floor plates | Model an escalator |
|---|---|---|
| ![Preview of sculpt a ribbon arch](Snippets/Structures%20-%20Sculpt%20a%20ribbon%20arch.png) | ![Preview of rebuild rounded floor plates](Snippets/Massing%20-%20Rebuild%20rounded%20floor%20plates.png) | ![Preview of model an escalator](Snippets/Circulation%20-%20Model%20an%20escalator.png) |
| Adjust smoothing and compression to shape a solid arch from a curved strip. | Reconstruct rounded slabs from lines and three-point arcs at their original heights. | Adjust the incline, steps, handrails and landings. Dimensions in meters convert to the active model units. |

## Work with geometry

| Split with a cutter | Build a three-way junction | Align a directional marker |
|---|---|---|
| ![Preview of split with a cutter](Snippets/Meshes%20-%20Split%20with%20a%20cutter.png) | ![Preview of build a three-way junction](Snippets/Roads%20-%20Build%20a%20three-way%20junction.png) | ![Preview of align a directional marker](Snippets/Coordinates%20-%20Align%20a%20directional%20marker.png) |
| Move the cutter across a mesh sphere and inspect the inside and outside pieces. | Build a junction boundary and three road decks from editable centerlines, lane widths, lane counts and a setback. | Move and rotate a sample arrow by mapping the world plane to a plane 12 units east and 3 north, turned 30 degrees. |

## Organize the model and views

| Preview a camera path | Restore a named view | Group objects by color |
|---|---|---|
| ![Preview of preview a camera path](Snippets/Views%20-%20Preview%20a%20camera%20path.png) | ![Preview of restore a named view](Snippets/Views%20-%20Restore%20a%20named%20view.png) | ![Preview of group objects by color](Snippets/Layers%20-%20Group%20objects%20by%20color.png) |
| Move a camera along a sample path. Preview its sight line and lens before applying a single camera pose with a button. | List saved Rhino views and restore the selected view with a momentary button. An empty model displays instructions. | Group sample objects by display color and create a matching model layer for each group. |

## Using the examples

The sunlight graph estimates clear-sky exposure from half-hour samples. It does not read weather files. The rain, visibility and setback examples sample geometry, so their results depend on resolution. The architectural examples use editable demonstration geometry and focus on form and layout. Check dimensions, tolerances and conditions in your own model before design use.

The camera and named-view examples wait for a button press before changing your view. Save a named view in Rhino to try the restore button.

[Component list and limitations](PLUGINS.md) · [Test results](docs/validation.csv)

## Additional download

[![Vaulted Shell with panelized ceiling and skylight](Advanced/VaultedShell/Snippets/Vaulted%20Shell.png)](Advanced/VaultedShell/)

[Vaulted Shell](Advanced/VaultedShell/) is an advanced architectural definition with internalized grids, openings, level surfaces and fixtures. It uses eight extra plugins. [Download the example and helper](https://github.com/jmmoser7/GrasshopperSnippets/releases/download/vaulted-shell-v1.0.0/Vaulted-Shell-Rhino9.zip).
