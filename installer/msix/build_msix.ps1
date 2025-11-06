param(
  [string]$Publisher = "CN=piratebomber",
  [string]$Version = "1.24.5.0",
  [string]$Configuration = "Release"
)

# build_msix.ps1 — builds Cradle MSIX from dist\cradle, signing if CERT_* provided
$ErrorActionPreference = 'Stop'

function Ensure-Tools {
  if (-not (Get-Command makeappx.exe -ErrorAction SilentlyContinue)) {
    Write-Host "[msix] makeappx.exe not found; ensure Windows SDK is installed on runner"
  }
  if (-not (Get-Command signtool.exe -ErrorAction SilentlyContinue)) {
    Write-Host "[msix] signtool.exe not found; ensure Windows SDK is installed on runner"
  }
}

function Build-Bundle {
  $root = Split-Path -Parent $MyInvocation.MyCommand.Path | Split-Path -Parent
  # If dist exists and not empty, skip; else build
  $dist = Join-Path $root 'dist/cradle'
  if (Test-Path $dist -and (Get-ChildItem $dist -Recurse | Measure-Object).Count -gt 0) { return }
  Write-Host "[msix] Preparing dist via CMake + dotnet"
  & "$root/installer/wix/build_msi.ps1" -Configuration $Configuration
}

function Build-MSIX {
  $root = Split-Path -Parent $MyInvocation.MyCommand.Path | Split-Path -Parent
  $msixDir = Join-Path $root 'installer/msix'
  $layout = Join-Path $msixDir 'layout'
  $outDir = Join-Path $msixDir 'msix'
  $dist = Join-Path $root 'dist/cradle'
  if (Test-Path $layout) { Remove-Item -Recurse -Force $layout }
  if (Test-Path $outDir) { Remove-Item -Recurse -Force $outDir }
  New-Item -ItemType Directory -Force -Path $layout | Out-Null
  New-Item -ItemType Directory -Force -Path (Join-Path $layout 'Assets') | Out-Null
  New-Item -ItemType Directory -Force -Path $outDir | Out-Null

  Copy-Item "$dist/*" $layout -Recurse -Force

  # Create tiny placeholder logo
  $logo = Join-Path $layout 'Assets/Square44x44Logo.png'
  [IO.File]::WriteAllBytes($logo, [Convert]::FromBase64String('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR4nGNgYAAAAAMAASsJTYQAAAAASUVORK5CYII='))

  # Generate manifest
  $template = Get-Content (Join-Path $msixDir 'AppxManifest.template.xml') -Raw
  $manifest = $template.Replace('[PUBLISHER]', $Publisher).Replace('[VERSION]', $Version)
  $manifestPath = Join-Path $layout 'AppxManifest.xml'
  Set-Content -Path $manifestPath -Value $manifest -Encoding UTF8

  # Pack
  $msixPath = Join-Path $outDir 'Cradle.msix'
  Write-Host "[msix] Packing $msixPath"
  & makeappx.exe pack /v /o /f (Get-ChildItem -Path $layout -Recurse | ForEach-Object { $_.FullName }) /p $msixPath /d $layout

  # Sign if secrets present
  if ($env:CERT_BASE64 -and $env:CERT_PASSWORD) {
    Write-Host "[msix] Signing MSIX"
    $certDir = Join-Path $msixDir 'signing'
    New-Item -ItemType Directory -Force -Path $certDir | Out-Null
    $certPath = Join-Path $certDir 'cert.pfx'
    [IO.File]::WriteAllBytes($certPath, [Convert]::FromBase64String($env:CERT_BASE64))
    & signtool.exe sign /fd SHA256 /tr http://timestamp.digicert.com /td SHA256 /f $certPath /p $env:CERT_PASSWORD $msixPath
    Write-Host "[msix] Signed"
  } else {
    Write-Host "[msix] Skipping signing (CERT_BASE64/CERT_PASSWORD not set)"
  }

  Write-Host "[msix] Done: $msixPath"
}

Ensure-Tools
Build-Bundle
Build-MSIX
