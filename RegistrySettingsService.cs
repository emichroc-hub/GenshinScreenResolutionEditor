using Microsoft.Win32;

namespace GenshinRegistryEditor;

internal sealed class RegistrySettingsService
{
    private const string RegistryPath = @"Software\miHoYo\Genshin Impact";
    private const string FullscreenValueName = "Screenmanager Is Fullscreen mode_h3981298716";
    private const string HeightValueName = "Screenmanager Resolution Height_h2627697771";
    private const string WidthValueName = "Screenmanager Resolution Width_h182942802";

    public RegistryValues Load()
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryPath, writable: false);
        if (key is null)
        {
            throw new InvalidOperationException(
                $"Registry key not found: HKEY_CURRENT_USER\\{RegistryPath}");
        }

        return new RegistryValues(
            ReadDwordValue(key, FullscreenValueName),
            ReadDwordValue(key, WidthValueName),
            ReadDwordValue(key, HeightValueName));
    }

    public void Save(RegistryValues values)
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath, writable: true)
            ?? throw new InvalidOperationException(
                $"Unable to open or create registry key: HKEY_CURRENT_USER\\{RegistryPath}");

        key.SetValue(FullscreenValueName, values.FullscreenMode, RegistryValueKind.DWord);
        key.SetValue(WidthValueName, values.Width, RegistryValueKind.DWord);
        key.SetValue(HeightValueName, values.Height, RegistryValueKind.DWord);
    }

    private static int ReadDwordValue(RegistryKey key, string valueName)
    {
        object? rawValue = key.GetValue(valueName);
        if (rawValue is null)
        {
            throw new InvalidOperationException($"Registry value not found: {valueName}");
        }

        return rawValue switch
        {
            int intValue => intValue,
            _ => int.TryParse(rawValue.ToString(), out int parsed)
                ? parsed
                : throw new InvalidOperationException(
                    $"Registry value '{valueName}' is not a valid decimal number.")
        };
    }
}

internal sealed record RegistryValues(int FullscreenMode, int Width, int Height);
