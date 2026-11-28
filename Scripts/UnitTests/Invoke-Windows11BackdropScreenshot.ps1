# UnitTest-CI: exclude
<#
.SYNOPSIS
    Captures Windows 11 Mica and Acrylic theme screenshots for PR drafts.
.DESCRIPTION
    Loads Debug TestForm and hosts Windows11BackdropThemesDemo for Mica Light,
    Mica Dark, Acrylic Light, and Acrylic Dark. Saves PrintWindow PNGs under Documents/PR/.
    DWM composition is not in the PrintWindow bitmap (the client is the colour key), so each
    shot is also saved with a one-pixel inflate, which uses CopyFromScreen of the composited window.
.EXAMPLE
    powershell -NoProfile -ExecutionPolicy Bypass -STA -File .\Scripts\UnitTests\Invoke-Windows11BackdropScreenshot.ps1
#>
#Requires -Version 5.1
[CmdletBinding()]
param(
    [string]$Configuration = 'Debug',
    [string]$TargetFramework = 'net472',
    [string]$BinDir
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing

. (Join-Path $PSScriptRoot 'UnitTestCommon.ps1')
$repoRoot = Get-UnitTestRepoRoot
$bin = Get-UnitTestBinDir -RepoRoot $repoRoot -Configuration $Configuration -TargetFramework $TargetFramework -BinDir $BinDir
Register-UnitTestAssemblyResolver -BinDir $bin
Initialize-UnitTestNativeInput

foreach ($name in @('Krypton.Interop.dll', 'Krypton.Resources.dll', 'Krypton.Toolkit.dll', 'Krypton.Themes.dll', 'TestForm.exe')) {
    $path = Join-Path $bin $name
    if (-not (Test-Path -LiteralPath $path)) {
        throw "Missing $path - build TestForm Debug $TargetFramework first."
    }

    [void][Reflection.Assembly]::LoadFrom($path)
}

$outDir = Join-Path $repoRoot 'Documents\PR'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null

$demoType = [Type]::GetType('TestForm.Windows11BackdropThemesDemo, TestForm', $true)
$comboField = $demoType.GetField('cmbTheme', [Reflection.BindingFlags]'Instance, NonPublic')
if ($null -eq $comboField) {
    throw 'Windows11BackdropThemesDemo.cmbTheme was not found.'
}

$modes = @(
    @{ File = 'windows11-mica-light.png'; Index = 0 },
    @{ File = 'windows11-mica-dark.png'; Index = 1 },
    @{ File = 'windows11-acrylic-light.png'; Index = 2 },
    @{ File = 'windows11-acrylic-dark.png'; Index = 3 }
)

[System.Windows.Forms.Application]::EnableVisualStyles()

foreach ($entry in $modes) {
    $form = [Activator]::CreateInstance($demoType)
    $form.StartPosition = [System.Windows.Forms.FormStartPosition]::Manual
    $form.Location = New-Object System.Drawing.Point(220, 140)
    $form.TopMost = $true
    $form.Show()
    $form.Activate()
    $form.BringToFront()
    [void][UnitTestNative]::SetForegroundWindow($form.Handle)
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 400

    $combo = $comboField.GetValue($form)
    $combo.SelectedIndex = $entry.Index
    [System.Windows.Forms.Application]::DoEvents()
    Start-Sleep -Milliseconds 500

    $out = Join-Path $outDir $entry.File
    # Inflate so the helper uses CopyFromScreen. PrintWindow records the colour-key client, not the DWM material.
    Save-UnitTestWindowPng -Form $form -Path $out -InflateX 1 -InflateY 1 -SettleMs 400

    Write-Host "Saved $out"
    $form.Close()
    $form.Dispose()
}
