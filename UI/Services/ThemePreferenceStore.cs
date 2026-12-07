using System.IO;

namespace UI.Services;

public sealed class ThemePreferenceStore
{
    private readonly string _settingsPath;

    public ThemePreferenceStore(string settingsPath)
    {
        _settingsPath = settingsPath;
    }

    public static string GetSettingsPath(string localApplicationDataPath)
    {
        return Path.Combine(
            DatabasePathResolver.GetApplicationDataDirectory(localApplicationDataPath),
            "theme.txt");
    }

    public ThemePreference Load()
    {
        try
        {
            if (!File.Exists(_settingsPath))
            {
                return ThemePreference.System;
            }

            return File.ReadAllText(_settingsPath).Trim().ToLowerInvariant() switch
            {
                "light" => ThemePreference.Light,
                "dark" => ThemePreference.Dark,
                _ => ThemePreference.System
            };
        }
        catch (Exception exception) when (IsFileAccessException(exception))
        {
            return ThemePreference.System;
        }
    }

    public bool TrySave(ThemePreference preference, out string? errorMessage)
    {
        try
        {
            var directory = Path.GetDirectoryName(_settingsPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_settingsPath, preference.ToString());
            errorMessage = null;
            return true;
        }
        catch (Exception exception) when (IsFileAccessException(exception))
        {
            errorMessage = $"No se pudo guardar la preferencia de apariencia. {exception.Message}";
            return false;
        }
    }

    private static bool IsFileAccessException(Exception exception)
    {
        return exception is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException;
    }
}