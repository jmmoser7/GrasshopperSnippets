#Requires -Version 7.0
param([string]$RhinoInstallDir = "$env:ProgramFiles\Rhino 9")
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'GrasshopperSnipets.csproj'
dotnet build $project -c Release "-p:RhinoInstallDir=$RhinoInstallDir"
if ($LASTEXITCODE) { throw 'Release build failed.' }

$dist = New-Item -ItemType Directory -Force "$PSScriptRoot/artifacts/dist"
$binary = 'GrasshopperSnipets.gha'
Copy-Item -LiteralPath "$PSScriptRoot/bin/Release/net8.0-windows/$binary" -Destination $dist.FullName -Force

# Only package the three built-in examples, even when other libraries are in the checkout.
$files = [ordered]@{
    $binary = "$dist/$binary"
    'LICENSE' = "$PSScriptRoot/LICENSE"
    'Install.txt' = "$PSScriptRoot/Install.txt"
}
foreach ($name in 'Concentric circles.ghx','Polygon tower.ghx','Sphere array.ghx','ProjectToolsTags.csv') {
    $files["Snippets/Grasshopper/$name"] = "$PSScriptRoot/Samples/Grasshopper/$name"
}
$path = Join-Path $dist.FullName 'GrasshopperSnippets-Rhino9-Windows.zip'
$stream = [IO.File]::Create($path)
try {
    $zip = [IO.Compression.ZipArchive]::new($stream, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($entry in $files.GetEnumerator()) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $entry.Value, "GrasshopperSnippets/$($entry.Key)") | Out-Null
        }
    } finally { $zip.Dispose() }
} finally { $stream.Dispose() }
Get-FileHash -LiteralPath "$dist/$binary",$path -Algorithm SHA256
