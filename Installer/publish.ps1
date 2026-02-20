$ErrorActionPreference = 'Stop'

# Run from Installer directory
# Produces: ./publish/Bakkesmod Installer.exe

dotnet publish .\Installer.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  /p:PublishSingleFile=true `
  /p:DebugType=None `
  /p:DebugSymbols=false `
  -o .\publish

Write-Host "Done. EXE: .\publish\Bakkesmod Installer.exe"
