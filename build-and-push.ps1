param(
    [string]$CsprojPath = "$PSScriptRoot\src\Persada.Pmo.ManagedService.WebApp\Persada.Pmo.ManagedService.WebApp.csproj",
    [string]$DockerfilePath = "$PSScriptRoot\src\Persada.Pmo.ManagedService.WebApp\Dockerfile",
    [string]$ImageName = "persada-pmo-managed-service",
    [string]$Registry = "ghcr.io/persada-itdev/persada-pmo-managed-service"
)

# Fail fast
$ErrorActionPreference = "Stop"

function Assert-Command($name) {
    if (-not (Get-Command $name -ErrorAction SilentlyContinue)) {
        Write-Error "$name is not installed or not in PATH."
        exit 1
    }
}

function Get-VersionNode($xml) {
    return $xml.SelectSingleNode("//Project/PropertyGroup/Version")
}

function Ensure-VersionNode($xml) {
    $node = Get-VersionNode $xml

    if (-not $node) {
        Write-Warning "<Version> not found. Creating one."

        $pg = $xml.SelectSingleNode("//Project/PropertyGroup")
        if (-not $pg) {
            throw "No <PropertyGroup> found in csproj."
        }

        $node = $xml.CreateElement("Version")
        $node.InnerText = "0.0.0"
        $pg.AppendChild($node) | Out-Null
    }

    return $node
}

function Push-Image($tag) {
    $proc = Start-Process docker `
        -ArgumentList @("push", $tag) `
        -NoNewWindow `
        -Wait `
        -PassThru

    return $proc.ExitCode
}

function Require-Docker {
    Assert-Command "docker"
}

function Require-File($path) {
    if (-not (Test-Path $path)) {
        Write-Error "File not found: $path"
        exit 1
    }
}

# --- PRECHECKS ---
Require-Docker
Require-File $CsprojPath

Write-Host "=========================================="
Write-Host "Reading current version..."
Write-Host "=========================================="

[xml]$xml = Get-Content $CsprojPath
$versionNode = Ensure-VersionNode $xml

$currentVersion = $versionNode.InnerText
Write-Host "Current version: $currentVersion"
Write-Host ""

$newVersion = Read-Host "Enter new version: "

if ([string]::IsNullOrWhiteSpace($newVersion)) {
    Write-Error "No version entered. Aborting."
    exit 1
}

# --- UPDATE VERSION ---
Write-Host ""
Write-Host "Updating version..."

$versionNode.InnerText = $newVersion
$xml.Save($CsprojPath)

# --- BUILD ---
Write-Host ""
Write-Host "=========================================="
Write-Host "BUILD"
Write-Host "=========================================="

docker build `
    -f src/Persada.Pmo.ManagedService.WebApp/Dockerfile `
    -t "${ImageName}:${newVersion}" .

if ($LASTEXITCODE -ne 0) { exit 1 }

# --- TAG ---
Write-Host ""
Write-Host "=========================================="
Write-Host "TAG"
Write-Host "=========================================="

docker tag "${ImageName}:${newVersion}" "${Registry}:${newVersion}"

if ($LASTEXITCODE -ne 0) { exit 1 }

# --- PUSH (attempt 1) ---
Write-Host ""
Write-Host "=========================================="
Write-Host "PUSH (attempt 1)"
Write-Host "=========================================="

$result = Push-Image "${Registry}:${newVersion}"

if ($result -ne 0) {
    Write-Warning "Push failed. Attempting docker login..."

    docker login ghcr.io
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Login failed. Aborting."
        exit 1
    }

    # --- PUSH (retry) ---
    Write-Host ""
    Write-Host "=========================================="
    Write-Host "PUSH (retry)"
    Write-Host "=========================================="

    $result = Push-Image "${Registry}:${newVersion}"
    if ($result -ne 0) {
        Write-Error "Push failed again. Aborting."
        exit 1
    }
}

Write-Host ""
Write-Host "Done. Version ${newVersion} built and pushed successfully."