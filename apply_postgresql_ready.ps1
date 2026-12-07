[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidateNotNullOrEmpty()]
    [string]$RepositoryRoot
)

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path -LiteralPath $RepositoryRoot).Path
$overlayRoot = Join-Path $PSScriptRoot 'overlay'
if (-not (Test-Path -LiteralPath $overlayRoot -PathType Container)) {
    throw "Overlay folder was not found: $overlayRoot"
}

$required = @(
    '10. Game Client-Server\FifteenGame\FifteenGame.Server.sln',
    '9. Game DB\EF\FifteenGame\FifteenGame.DataAccess.EF\FifteenGame.DataAccess.EF.csproj'
)
foreach ($relative in $required) {
    $candidate = Join-Path $root $relative
    if (-not (Test-Path -LiteralPath $candidate -PathType Leaf)) {
        throw "The repository root does not match the archive layout. Missing: $candidate"
    }
}

$files = Get-ChildItem -LiteralPath $overlayRoot -File -Recurse
foreach ($file in $files) {
    $relative = $file.FullName.Substring($overlayRoot.Length).TrimStart([char[]]@('\', '/'))
    $destination = Join-Path $root $relative
    $parent = Split-Path -Parent $destination
    if (-not (Test-Path -LiteralPath $parent)) {
        New-Item -ItemType Directory -Path $parent -Force | Out-Null
    }
    Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
    Write-Host "Updated: $relative"
}
Write-Host ''
Write-Host 'PostgreSQL overlay copied. Edit the Web API connectionStrings.config password before starting the API.'
