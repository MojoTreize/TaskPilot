# Creates a Desktop shortcut (.lnk) that launches Taskflow directly.
# Points to the built Release executable and uses the app icon.
param(
    [string]$ProjectRoot = (Split-Path $PSScriptRoot -Parent),
    [string]$Configuration = "Release"
)

$exePath = Join-Path $ProjectRoot "Taskflow.App\bin\$Configuration\net9.0-windows\Taskflow.App.exe"
$iconPath = Join-Path $ProjectRoot "Taskflow.App\Assets\app.ico"

if (-not (Test-Path $exePath)) {
    Write-Error "Executable not found: $exePath. Build the app in $Configuration first."
    exit 1
}

$desktop = [Environment]::GetFolderPath('Desktop')
$shortcutPath = Join-Path $desktop "Taskflow.lnk"

$shell = New-Object -ComObject WScript.Shell
$sc = $shell.CreateShortcut($shortcutPath)
$sc.TargetPath = $exePath
$sc.WorkingDirectory = (Split-Path $exePath -Parent)
$sc.IconLocation = "$iconPath,0"
$sc.Description = "Taskflow - Azubi App"
$sc.WindowStyle = 1
$sc.Save()

Write-Host "Desktop shortcut created: $shortcutPath"
Write-Host "  -> Target: $exePath"
