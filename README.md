# Genshin Resolution Setter

Small touch-friendly Windows app for setting Genshin Impact to the current monitor resolution.

When opened, the app starts maximized and shows:

- The detected monitor resolution
- The current Genshin registry values
- One large button to apply the detected monitor resolution

The button writes these `DWORD` decimal registry values:

- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Is Fullscreen mode_h3981298716`
- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Resolution Width_h182942802`
- `HKEY_CURRENT_USER\Software\miHoYo\Genshin Impact\Screenmanager Resolution Height_h2627697771`

The app sets fullscreen mode to `1`, then sets width and height to the monitor where the maximized app is displayed.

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
- If you have multiple monitors, move the app to the target monitor before tapping the button.
