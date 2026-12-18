# Vaulted Shell

[Download Vaulted Shell for Rhino 9](https://github.com/jmmoser7/GrasshopperSnippets/releases/download/vaulted-shell-v1.0.0/Vaulted-Shell-Rhino9.zip) · [Component list](components.csv) · [Helper source](EnvelopeTools/) · [Test results](Validation.md)

| Roof and skylight | Soffit and cladding |
|---|---|
| ![Oblique view of the modeled shell](Snippets/Vaulted%20Shell.png) | ![View of the ceiling from below](Underside.png) |

Explore a vaulted interior, skylight, soffit panels and fixtures in a single editable Grasshopper definition. This advanced example uses **eight additional plugins** and takes several minutes to solve. The [63 core examples](../../README.md) stay independent of this download.

The saved settings produced 5,330 valid Breps and 1,410 block instances in Rhino 9. Four existing component errors remain inside clusters. See the [validation notes](Validation.md) before editing those branches.

## First run on Windows

1. In Rhino 9, run [`PackageManager`](https://docs.mcneel.com/rhino/8/help/en-us/commands/packagemanager.htm). On the **Online** tab, install the seven packages below. Get **TreeSloth** separately from [David Stasiuk’s download page](https://www.grasshopper3d.com/group/treesloth).
2. In Grasshopper, choose **File → Special Folders → Components Folder**. Leave the folder open and close Rhino. Right-click the downloaded ZIP, choose **Properties**, check **Unblock** if shown and select **Extract All**. Keep the extracted files in a local folder.
3. Copy `EnvelopeTools.gha` and the separately downloaded TreeSloth GHA into the Components Folder. Keep only one installed copy of each. Restart Rhino.
4. Create an empty Rhino model in **feet**. Set **absolute tolerance to 0.001 ft** and **angle tolerance to 1°**. Open `Snippets/Vaulted Shell.gh` in Grasshopper. Allow the solution to finish, then use **Zoom Extents** in Rhino. If Grasshopper reports missing components, close without saving, install the missing packages and reopen.

**Using the Snippets browser** — With [Grasshopper Snippets 2.1](../../README.md) installed, choose **Snippets → Choose snippets folder…** and select the extracted `Snippets` folder. Browse for **Vaulted Shell** and click **Insert** on a blank canvas. To keep it alongside an existing collection, copy the entire extracted `Snippets` folder into your library as a new subfolder called `Vaulted Shell`. This preserves the thumbnail, tags and your existing catalog.

## Required plugins

| Install from | Tested packages and versions |
|---|---|
| Included in the ZIP | EnvelopeTools 1.0.0 |
| Rhino Package Manager | flexibility 40.6.0, Heteroptera 8.2.2, MeshEdit-Components 2.0.0.0, Parakeet 1.2.0 |
| Rhino Package Manager | Pufferfish 3.0.0, Sasquatch 1.0.0, WombatGH 1.3.0 |
| [Separate download](https://www.grasshopper3d.com/group/treesloth) | TreeSloth, assembly 2016.12.12.1 |

## What to edit

The **Active dimensions in feet** panel on the left drives the fillets, gaps and trim. Edit a value and keep its key intact. The adjacent alternate schedule is disconnected. The seven geometry parameters store 119 opening shapes, 4 panel cutters, 279 grid curves, 16 level surfaces and 7 guide curves. The helper rebuilds 11 fixture definitions from 71 embedded shapes. No base model, external reference folder or server connection is required.

The rightmost **Shell and fixtures** parameter collects the model objects. Use the layer menus immediately upstream to explore individual assemblies. Automatic export and bake controls have been removed. Review geometry and tolerances when changing the input profiles.

[MIT](EnvelopeTools/LICENSE) covers the helper code. The definition and embedded geometry are an example for design study. See the [project notices](../../NOTICE.txt). Third-party plugins are distributed separately by their authors.
