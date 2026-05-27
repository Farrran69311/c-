param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64",
    [switch]$SelfContained = $true
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "DesktopPet.WinForms\DesktopPet.WinForms.csproj"
$publishRoot = Join-Path $root "artifacts\publish"
$output = Join-Path $publishRoot "$Runtime-$Configuration"

New-Item -ItemType Directory -Force -Path $publishRoot | Out-Null

$selfContainedValue = if ($SelfContained) { "true" } else { "false" }

dotnet publish $project `
    -c $Configuration `
    -r $Runtime `
    --self-contained $selfContainedValue `
    /p:PublishSingleFile=true `
    /p:IncludeNativeLibrariesForSelfExtract=true `
    /p:EnableCompressionInSingleFile=true `
    -o $output

Write-Host ""
Write-Host "Publish completed:"
Write-Host "  $output"
