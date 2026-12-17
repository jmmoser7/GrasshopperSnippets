# Grasshopper Snippets

Browse local Grasshopper definitions and insert them into the current canvas in Rhino 9 for Windows. The starter library includes concentric circles, a polygon tower and a sphere array. All three use components included with Grasshopper.

[Download the Rhino 9 ZIP](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnippets-Rhino9-Windows.zip) · [All releases](https://github.com/jmmoser7/GrasshopperSnippets/releases)

## Install

1. In Grasshopper, choose **File → Special Folders → Components Folder**. Keep the folder open and close Rhino.
2. Download the ZIP above. In Windows Explorer, right-click it and choose **Properties**. If Windows shows **Unblock**, check it and click **OK**. Choose **Extract All**.
3. Copy the extracted folder **GrasshopperSnippets** into the Components Folder. Keep `GrasshopperSnipets.gha` and `Snippets` together inside it. Remove older copies of this plugin from Grasshopper's load folders.
4. Start Rhino 9 and open Grasshopper. Choose **Snippets → Browse snippets…**, select **Polygon tower**, then click **Insert**. Adjust the sliders to change the shape.

If you have your own collection, you can install the [GHA alone](https://github.com/jmmoser7/GrasshopperSnippets/releases/latest/download/GrasshopperSnipets.gha) and choose **Snippets → Choose snippets folder…**. The filename uses the original spelling for compatibility. If you only see the Templates tab, try **Templates → General → Browse Snippets**.

## Build a library

Add `.gh` and `.ghx` files in any subfolder of `Snippets`, then reopen the browser. Search by filename, folder or tag. Select **Use bundled snippets** from the Snippets menu to switch back to the folder beside the GHA.

- Add a preview with the same filename and a `.png`, `.jpg` or `.jpeg` extension.
- Add optional tags in a [ProjectToolsTags.csv](Samples/Grasshopper/ProjectToolsTags.csv) file alongside your definitions.
- The category components on the **Templates** tab look for matching folders. The browser works with any folder name.
- Only insert definitions you trust. Embedded scripts can run and change files or models. If a definition needs another plugin, install a compatible version separately and restart Rhino.

To uninstall, close Rhino and move the plugin folder out of the Components Folder. Keep a backup of your own definitions.

## Build from source

Install Rhino 9 for Windows with Grasshopper and the .NET 8 or newer SDK with the .NET 8 Windows targeting pack. From the repository root, run

```powershell
dotnet build GrasshopperSnipets.csproj -c Release
```

The output is `bin/Release/net8.0-windows/GrasshopperSnipets.gha`. For a custom installation, add `-p:RhinoInstallDir="D:\Apps\Rhino 9"`. Run `.\Package.ps1` in PowerShell 7 to build the GHA and ZIP in `artifacts/dist`. Assemblies provided by Rhino stay on the build machine.

## License

[MIT](LICENSE) covers the plugin and starter examples in this repository. Other definitions and third-party plugins retain their own licenses.
