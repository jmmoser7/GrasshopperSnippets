# EnvelopeTools

These components support a parametric architectural shell in Rhino 9 for Windows. Grasshopper loads them from the supplied definition. They are hidden from the component ribbon.

## Use the compiled helper

1. Extract the downloaded ZIP to a local folder. In Grasshopper, choose **File → Special Folders → Components Folder**.
2. Close Rhino and copy one **EnvelopeTools.gha** into that folder. Keep only one copy installed.
3. Restart Rhino and open a model in feet. Install the other Grasshopper add-ons listed with the example before opening the definition.
4. If a component is missing, close the definition without saving. Check that its library is available, restart Rhino and reopen the example.

## Build from source

Install Rhino 9 for Windows with Grasshopper and a .NET SDK capable of targeting .NET 8 for Windows. Keep the C# files, project file and **Modules.pack** in one directory. From this directory run

```powershell
dotnet build EnvelopeTools.csproj -c Release
```

The output is **bin/Release/net8.0-windows/EnvelopeTools.gha**. For a custom Rhino installation, set the `RhinoPath` MSBuild property to the installation directory. Only the host SDK and .NET assemblies are referenced.

## Behavior and limits

- Embedded Modules reconstructs eleven named block definitions from 71 Breps embedded in the assembly. Definitions use feet. They exist in the Grasshopper data stream, and the helper leaves the Rhino block table unchanged.
- Attribute components use ordinary geometry user strings. Keys beginning with `__EnvelopeTools_v1__` hold optional display attributes. The suffixes are `Name`, `Layer`, `Color` (signed ARGB) and `Source` (Rhino object color source). These fields are excluded from design parameter lists.
- The paired profile, wall closure and skylight operations assume the supplied arrangement of edges and the original world-axis orientation. Check rim continuity and valid solids after changing the profiles.
- Length parsing, geometric tolerances, and dimension styles use the active Rhino document. Empty intersections produce empty geometry. Profiles too narrow for an inset are skipped with a Grasshopper warning.
- The helper performs no model import, baking, file export, network access or package installation.

The C# implementation is provided under the [MIT license](LICENSE). The Rhino SDK and separate Grasshopper libraries retain their own licenses.
