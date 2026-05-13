param(
    [string]$GodotExecutable
)

$ErrorActionPreference = "Stop"

$projectRoot = Split-Path -Parent $PSScriptRoot
$projectRoot = Split-Path -Parent $projectRoot

if ([string]::IsNullOrWhiteSpace($GodotExecutable))
{
    $godotCommand = Get-Command "godot-mono.console.exe" -ErrorAction SilentlyContinue
    if ($null -ne $godotCommand)
    {
        $GodotExecutable = $godotCommand.Source
    }
}

if ([string]::IsNullOrWhiteSpace($GodotExecutable))
{
    $fallbackPath = Join-Path $env:USERPROFILE "scoop\apps\godot-mono\current\godot-mono.console.exe"
    if (Test-Path $fallbackPath)
    {
        $GodotExecutable = $fallbackPath
    }
}

if ([string]::IsNullOrWhiteSpace($GodotExecutable) -or -not (Test-Path $GodotExecutable))
{
    throw "Godot mono console executable not found. Pass -GodotExecutable with a valid path."
}

& $GodotExecutable `
    --headless `
    --path $projectRoot `
    --scene "res://Scenes/Tests/TestRunner.tscn"

exit $LASTEXITCODE
