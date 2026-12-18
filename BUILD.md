# Build and package

Use Rhino 9 for Windows with Grasshopper, PowerShell 7, and a .NET 8 or newer SDK with the .NET 8 Windows targeting pack.

```powershell
dotnet build GrasshopperSnipets.csproj -c Release
.\Package.ps1
```

The build writes `bin/Release/net8.0-windows/GrasshopperSnipets.gha`. The original spelling is part of the plugin’s identity. The packaging script rebuilds and creates the standalone GHA, `Snippets.zip` and the combined Windows ZIP in `artifacts/dist`. Set a custom Rhino path with `./Package.ps1 -RhinoInstallDir "D:\Apps\Rhino 9"`.

Only definitions listed in [ProjectToolsTags.csv](Snippets/ProjectToolsTags.csv) and matching PNGs enter the packages. Review definitions, embedded scripts, geometry and image metadata before adding a new file. The build references Rhino’s assemblies locally. The release contains no third-party plugin binaries.

## Release check

Extract the combined ZIP into a clean Grasshopper Components Folder. Verify that the browser shows the expected count and previews. Insert each example into a fresh document, run a solution and check for unresolved components, warnings, runtime errors and missing wires. Test model-changing controls only on a disposable model. The [component guide](PLUGINS.md) describes what the distributed examples use.
