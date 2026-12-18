#Requires -Version 7.0
param([string]$RhinoInstallDir = "$env:ProgramFiles\Rhino 9")
$ErrorActionPreference = 'Stop'
dotnet build "$PSScriptRoot/GrasshopperSnipets.csproj" -c Release "-p:RhinoInstallDir=$RhinoInstallDir"
if ($LASTEXITCODE) { throw 'Release build failed.' }

$dist = New-Item -ItemType Directory -Force "$PSScriptRoot/artifacts/dist"
$binary = 'GrasshopperSnipets.gha'
Copy-Item -LiteralPath "$PSScriptRoot/bin/Release/net8.0-windows/$binary" -Destination $dist.FullName -Force
$library = Join-Path $PSScriptRoot 'Snippets'
$index = Join-Path $library 'ProjectToolsTags.csv'
$files = [ordered]@{
    'Snippets/ProjectToolsTags.csv' = $index
    'Snippets/NOTICE.txt' = "$PSScriptRoot/NOTICE.txt"
    'Snippets/PLUGINS.md' = "$PSScriptRoot/PLUGINS.md"
}
# Only files named by the reviewed manifest go in either download.
$seen = @{}
foreach ($row in Import-Csv -LiteralPath $index) {
    $name = $row.script
    if (!$name -or [IO.Path]::GetFileName($name) -ne $name -or $name -notmatch '\.ghx$' -or $name.Contains(':')) {
        throw "Invalid filename in ProjectToolsTags.csv ($name)"
    }
    $image = [IO.Path]::ChangeExtension($name, '.png')
    foreach ($file in $name, $image) {
        $source = Join-Path $library $file
        if ($files.Contains("Snippets/$file")) { throw "Duplicate file $file" }
        if (!(Test-Path -LiteralPath $source -PathType Leaf)) { throw "Missing $file" }
        $files["Snippets/$file"] = $source
    }
    $hash = (Get-FileHash -LiteralPath "$library/$name").Hash
    if ($seen.ContainsKey($hash)) { throw "Duplicate definitions $name and $($seen[$hash])" }
    $seen[$hash] = $name
}
if (!$seen.Count) { throw 'The library is empty.' }

function Write-SnippetPackage([string]$Name, [string]$Prefix, $Entries) {
    $zip = [IO.Compression.ZipFile]::Open("$dist/$Name.tmp-$PID", [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($entry in $Entries.GetEnumerator()) {
            [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $entry.Value, "$Prefix$($entry.Key)") | Out-Null
        }
    } finally { $zip.Dispose() }
    Move-Item -LiteralPath "$dist/$Name.tmp-$PID" -Destination "$dist/$Name" -Force
}
Write-SnippetPackage 'Snippets.zip' '' $files
$files[$binary] = "$dist/$binary"
$files['LICENSE'] = "$PSScriptRoot/LICENSE"
$files['Install.txt'] = "$PSScriptRoot/Install.txt"
Write-SnippetPackage 'GrasshopperSnippets-Rhino9-Windows.zip' 'GrasshopperSnippets/' $files
Write-Host "Packaged $($seen.Count) definitions and previews."
Get-FileHash -LiteralPath "$dist/$binary","$dist/Snippets.zip","$dist/GrasshopperSnippets-Rhino9-Windows.zip" -Algorithm SHA256
