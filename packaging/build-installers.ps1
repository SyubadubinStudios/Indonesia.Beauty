param(
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
$relDir = Join-Path $repo "releases"
$appProj = Join-Path $repo "src\IndonesianBeauty.App\IndonesianBeauty.App.csproj"
$iconPng = Join-Path $repo "src\IndonesianBeauty.UI\Assets\Art\app-emblem.png"
New-Item -ItemType Directory -Force -Path $relDir | Out-Null

# 1. Windows x64 (Self-contained -> Inno Setup .exe + Portable .zip)
Write-Output "=== [1/4] Publishing Windows x64 ==="
$winOut = Join-Path $relDir "publish-win-x64"
if (Test-Path $winOut) { Remove-Item -Recurse -Force $winOut }
dotnet publish $appProj -c Release -r win-x64 --self-contained true -p:DebugType=None -p:DebugSymbols=false -o $winOut
if ($LASTEXITCODE -ne 0) { throw "win-x64 publish failed" }

$winZip = Join-Path $relDir "IndonesianBeauty-v$Version-win-x64-portable.zip"
if (Test-Path $winZip) { Remove-Item -Force $winZip }
Compress-Archive -Path "$winOut\*" -DestinationPath $winZip -CompressionLevel Optimal

$iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
if (-not (Test-Path $iscc)) { $iscc = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" }
if (Test-Path $iscc) {
    Write-Output "=== Compiling Windows Setup Installer via Inno Setup 6 ==="
    & $iscc (Join-Path $repo "packaging\windows\IndonesianBeauty.iss")
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed" }
}

# 2. Linux x64 (Self-contained + install-linux.sh -> .tar.gz)
Write-Output "=== [2/4] Publishing Linux x64 ==="
$linStage = Join-Path $relDir "stage-linux-x64"
if (Test-Path $linStage) { Remove-Item -Recurse -Force $linStage }
$linApp = Join-Path $linStage "IndonesianBeauty-v$Version-linux-x64\app"
dotnet publish $appProj -c Release -r linux-x64 --self-contained true -p:DebugType=None -p:DebugSymbols=false -o $linApp
if ($LASTEXITCODE -ne 0) { throw "linux-x64 publish failed" }
Copy-Item -Force $iconPng (Join-Path $linApp "app-icon.png")
Copy-Item -Force (Join-Path $repo "packaging\linux\install-linux.sh") (Join-Path $linStage "IndonesianBeauty-v$Version-linux-x64\install-linux.sh")
# Ensure LF line endings on install-linux.sh
$shPath = Join-Path $linStage "IndonesianBeauty-v$Version-linux-x64\install-linux.sh"
$shText = ([System.IO.File]::ReadAllText($shPath)).Replace("`r`n", "`n")
[System.IO.File]::WriteAllText($shPath, $shText, (New-Object System.Text.UTF8Encoding($false)))

$linTar = Join-Path $relDir "IndonesianBeauty-v$Version-linux-x64.tar.gz"
if (Test-Path $linTar) { Remove-Item -Force $linTar }
& tar -czf $linTar -C $linStage "IndonesianBeauty-v$Version-linux-x64"
if ($LASTEXITCODE -ne 0) { throw "tar linux-x64 failed" }

# 3. macOS Apple Silicon (osx-arm64) & Intel (osx-x64) .app Bundles
foreach ($mac in @(
    @{ Rid = "osx-arm64"; Name = "macos-arm64" },
    @{ Rid = "osx-x64";   Name = "macos-x64" }
)) {
    Write-Output "=== [3-4/4] Publishing macOS ($($mac.Rid)) ==="
    $macStage = Join-Path $relDir "stage-$($mac.Name)"
    if (Test-Path $macStage) { Remove-Item -Recurse -Force $macStage }
    $bundleRoot = Join-Path $macStage "Indonesian Beauty.app"
    $macOsDir = Join-Path $bundleRoot "Contents\MacOS"
    $resDir = Join-Path $bundleRoot "Contents\Resources"
    New-Item -ItemType Directory -Force -Path $macOsDir, $resDir | Out-Null

    dotnet publish $appProj -c Release -r $mac.Rid --self-contained true -p:DebugType=None -p:DebugSymbols=false -o $macOsDir
    if ($LASTEXITCODE -ne 0) { throw "$($mac.Rid) publish failed" }

    Copy-Item -Force (Join-Path $repo "packaging\macos\Info.plist") (Join-Path $bundleRoot "Contents\Info.plist")
    Copy-Item -Force $iconPng (Join-Path $resDir "app-icon.png")

    $macZip = Join-Path $relDir "IndonesianBeauty-v$Version-$($mac.Name).zip"
    if (Test-Path $macZip) { Remove-Item -Force $macZip }
    Compress-Archive -Path $bundleRoot -DestinationPath $macZip -CompressionLevel Optimal
}

Write-Output "=== ALL PLATFORM INSTALLERS READY ==="
Get-ChildItem $relDir -File | Select-Object Name, @{N="MB";E={[Math]::Round($_.Length/1MB,2)}} | Format-Table -AutoSize
