using System.IO;
using Microsoft.Win32;
using System.Security;
using System.Windows;

namespace UI.Services;

public interface ISystemAppearanceProvider
{
    bool IsDark { get; }
    bool IsHighContrast { get; }

    event EventHandler? AppearanceChanged;
}

public sealed class WindowsSystemAppearanceProvider : ISystemAppearanceProvider, IDisposable
{
    private const string PersonalizationKey =
        @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    public bool IsDark
    {
        get
        {
            try
            {
                var usesLightTheme = Registry.GetValue(PersonalizationKey, "AppsUseLightTheme", 1);
                return usesLightTheme is int value && value == 0;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
                                                  or SecurityException)
            {
                return false;
            }
        }
    }

    public bool IsHighContrast => SystemParameters.HighContrast;

    public event EventHandler? AppearanceChanged;

    public WindowsSystemAppearanceProvider()
    {
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    public void Dispose()
    {
        SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;
    }

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        AppearanceChanged?.Invoke(this, EventArgs.Empty);
    }
}