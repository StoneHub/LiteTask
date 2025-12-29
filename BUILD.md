# LiteTask Build Guide

## Prerequisites

1. **Windows 11 ARM64** (or x64 for testing)
2. **.NET 8 SDK** - Download from https://dotnet.microsoft.com/download/dotnet/8.0
   - Make sure to get the ARM64 version for ARM machines
3. **Windows App SDK 1.5+** - Installed via NuGet (automatic during build)

## Quick Build (Command Line)

### For ARM64 (Production):
```powershell
cd LiteTask
dotnet restore
dotnet build -c Release /p:Platform=ARM64
```

### For x64 (Testing on x64 machines):
```powershell
cd LiteTask
dotnet restore
dotnet build -c Release /p:Platform=x64
```

## Build Output Location

After building, the executable will be at:
```
LiteTask/bin/Release/net8.0-windows10.0.22621.0/win-arm64/LiteTask.exe
```

Or for x64:
```
LiteTask/bin/Release/net8.0-windows10.0.22621.0/win-x64/LiteTask.exe
```

## Running the Build

**Important:** LiteTask requires administrator privileges.

```powershell
# Navigate to output directory
cd bin/Release/net8.0-windows10.0.22621.0/win-arm64/

# Run as administrator (from elevated PowerShell)
.\LiteTask.exe
```

Or right-click `LiteTask.exe` and select "Run as administrator".

## Building in Visual Studio 2022

1. Open `LiteTask.csproj` in Visual Studio 2022
2. In the toolbar, select:
   - Configuration: **Release**
   - Platform: **ARM64** (or x64)
3. Build > Build Solution (or press Ctrl+Shift+B)
4. Right-click project > "Open Folder in File Explorer"
5. Navigate to `bin/Release/...` to find the executable

## Build Troubleshooting

### Error: "The Windows App SDK package was not found"
**Solution:** Restore NuGet packages:
```powershell
dotnet restore
```

### Error: "Target framework not installed"
**Solution:** Install Windows 11 SDK (version 10.0.22621.0 or later):
- Via Visual Studio Installer: Individual Components > Windows 11 SDK
- Or download from: https://developer.microsoft.com/windows/downloads/windows-sdk/

### Error: "Platform 'ARM64' is not supported"
**Solution:** Make sure you have .NET 8 ARM64 runtime installed:
```powershell
dotnet --info
```
Should show "RID: win-arm64" or ability to target arm64.

### Error: "MSBUILDDISABLENODEREUSE"
**Solution:** Sometimes MSBuild locks files. Run:
```powershell
dotnet build-server shutdown
dotnet build -c Release /p:Platform=ARM64
```

## Deployment

### Single Executable Deployment
To create a self-contained deployment (no .NET runtime required on target):

```powershell
dotnet publish -c Release /p:Platform=ARM64 --self-contained true -p:PublishSingleFile=true
```

Output will be in:
```
LiteTask/bin/Release/net8.0-windows10.0.22621.0/win-arm64/publish/
```

**Note:** Self-contained builds are larger (~70-80 MB) but don't require .NET runtime on target machine.

### Framework-Dependent Deployment (Smaller)
If .NET 8 is already installed on target:
```powershell
dotnet publish -c Release /p:Platform=ARM64 --self-contained false
```

Size: ~1-2 MB + requires .NET 8 ARM64 runtime on target machine.

## Creating a Shortcut with Admin Elevation

1. Right-click desktop > New > Shortcut
2. Browse to `LiteTask.exe`
3. Name it "LiteTask"
4. Right-click shortcut > Properties
5. Click "Advanced..."
6. Check "Run as administrator"
7. Click OK, OK

Now double-clicking the shortcut will always launch with admin privileges.

## Development Build (Debug)

For debugging and development:
```powershell
dotnet build -c Debug /p:Platform=ARM64
```

Debug builds include:
- PDB files for debugging
- No optimizations
- More verbose error messages

## Clean Build

If you encounter strange build errors:
```powershell
dotnet clean
dotnet restore
dotnet build -c Release /p:Platform=ARM64
```

## Build Performance

Typical build times on Snapdragon X Elite:
- Clean build: ~15-20 seconds
- Incremental build: ~3-5 seconds

## ARM64-Specific Notes

- LiteTask is fully native ARM64 (no emulation)
- All dependencies (WindowsAppSDK, CommunityToolkit.Mvvm) support ARM64
- Performance on ARM is identical to x64 (native code gen)
- Ensure you're using ARM64 .NET SDK, not x64-emulated

Check your SDK:
```powershell
dotnet --info
```

Look for "RID" (Runtime Identifier) - should show "win-arm64" on ARM machines.
