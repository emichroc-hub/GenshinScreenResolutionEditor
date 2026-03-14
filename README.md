# Genshin Registry Editor

Small Windows app for editing these decimal registry values:

- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Is Fullscreen mode_h3981298716`
- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Resolution Width_h182942802`
- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Resolution Height_h2627697771`

## Build on Windows

1. Install the .NET 8 SDK from Microsoft if it is not already installed.
2. Open a terminal in this folder.
3. Run:

```powershell
dotnet build
```

To create a distributable executable folder:

```powershell
dotnet publish -c Release -r win-x64 --self-contained false
```

The published files will be under:

`bin\Release\net8.0-windows\win-x64\publish`

## Notes

- The app reads and writes the values as `DWORD` decimal numbers.
- If the game rewrites these settings on launch or exit, close the game before saving changes.
