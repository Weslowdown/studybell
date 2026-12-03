$ErrorActionPreference = "Stop"

$root = Split-Path $PSScriptRoot -Parent
$exe = Join-Path $root "dist\StudyBell.exe"
if (-not (Test-Path -LiteralPath $exe)) {
    throw "Build StudyBell first with scripts\build.ps1."
}

$desktop = [Environment]::GetFolderPath("Desktop")
if (-not (Test-Path -LiteralPath $desktop)) {
    throw "Windows did not return an available Desktop folder."
}

$shortcutPath = Join-Path $desktop "StudyBell 学习铃.lnk"
$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($shortcutPath)
$shortcut.TargetPath = $exe
$shortcut.WorkingDirectory = Split-Path $exe -Parent
$shortcut.Description = "StudyBell 学习铃：离开电脑太久时提醒你回来学习"
$shortcut.Save()
Write-Host "Desktop shortcut created: $shortcutPath"
