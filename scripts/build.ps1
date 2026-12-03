$ErrorActionPreference = "Stop"

$root = Split-Path $PSScriptRoot -Parent
Push-Location $root
try {
    dotnet restore StudyBell.csproj
    dotnet publish StudyBell.csproj `
        -c Release `
        -r win-x64 `
        --self-contained false `
        -p:PublishSingleFile=false `
        -p:DebugType=None `
        -o dist
    Write-Host "StudyBell built at: $(Join-Path $root 'dist\StudyBell.exe')"
}
finally {
    Pop-Location
}

