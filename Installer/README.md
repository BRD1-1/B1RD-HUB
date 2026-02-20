# BakkesMod Installer - Fixed GitHub release install

This build is configured to always download and install from:

`https://github.com/BRD1-1/Bakkes-Mod/archive/refs/tags/isanefsea0321n.zip`

## Install behavior
- Downloads the ZIP from the URL above.
- Extracts it to a temporary folder.
- Copies all files into `%AppData%\\BakkesMod`.
- Tries to run `%AppData%\\BakkesMod\\Bakkesmod.exe` after install.

## Important
The installer also searches subfolders for `Bakkesmod.exe` and runs the first match it finds.

## Build one EXE (Windows)
This project is configured for single-file publishing.

### Option 1 (easy)
Run in PowerShell from `Installer/`:

```powershell
./publish.ps1
```

Output:
- `Installer/publish/Bakkesmod Installer.exe`

### Option 2 (manual)
```powershell
dotnet publish .\Installer.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true -o .\publish
```
