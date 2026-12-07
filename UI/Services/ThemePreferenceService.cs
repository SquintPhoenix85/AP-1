using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace UI.Services;

public sealed class ThemePreferenceService : IDisposable
{
    private const string FluentLightThemeUri =
        "pack://application:,,,/PresentationFramework.Fluent;component/Themes/Fluent.Light.xaml";

    private const string FluentDarkThemeUri =
        "pack://application:,,,/PresentationFramework.Fluent;component/Themes/Fluent.Dark.xaml";

    private const string FluentHighContrastThemeUri =
        "pack://application:,,,/PresentationFramework.Fluent;component/Themes/Fluent.HC.xaml";

    private readonly ThemePreferenceStore _store;
    private readonly ISystemAppearanceProvider _systemAppearanceProvider;

    public ThemePreference CurrentPreference { get; private set; }
    public string? PersistenceError { get; private set; }

    public ThemePreferenceService(
        ThemePreferenceStore store,
        ISystemAppearanceProvider systemAppearanceProvider)
    {
        _store = store;
        _systemAppearanceProvider = systemAppearanceProvider;
        CurrentPreference = _store.Load();
        ApplyTheme();
        _systemAppearanceProvider.AppearanceChanged += OnAppearanceChanged;
    }

    public void SetPreference(ThemePreference preference)
    {
        if (!Enum.IsDefined(preference))
        {
            throw new ArgumentOutOfRangeException(nameof(preference));
        }

        CurrentPreference = preference;
        ApplyTheme();
        _store.TrySave(preference, out var errorMessage);
        PersistenceError = errorMessage;
    }

    public void Dispose()
    {
        _systemAppearanceProvider.AppearanceChanged -= OnAppearanceChanged;
    }

    private void OnAppearanceChanged(object? sender, EventArgs e)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            ApplyTheme();
        }
        else
        {
            dispatcher.BeginInvoke(new Action(ApplyTheme), DispatcherPriority.Normal);
        }
    }

    private void ApplyTheme()
    {
        var application = Application.Current;
        if (application is null)
        {
            return;
        }

        var highContrast = _systemAppearanceProvider.IsHighContrast;
        var isDark = CurrentPreference switch
        {
            ThemePreference.Dark => true,
            ThemePreference.Light => false,
            _ => _systemAppearanceProvider.IsDark
        };
        var themeUri = highContrast
            ? FluentHighContrastThemeUri
            : isDark
                ? FluentDarkThemeUri
                : FluentLightThemeUri;
        var dictionaries = application.Resources.MergedDictionaries;

        for (var index = dictionaries.Count - 1; index >= 0; index--)
        {
            var source = dictionaries[index].Source?.OriginalString;
            if (source?.Contains("PresentationFramework.Fluent", StringComparison.OrdinalIgnoreCase) == true)
            {
                dictionaries.RemoveAt(index);
            }
        }

        dictionaries.Insert(0, new ResourceDictionary { Source = new Uri(themeUri, UriKind.Absolute) });
        ApplyApplicationColors(application, isDark, highContrast);
    }


    private static void ApplyApplicationColors(Application application, bool isDark, bool highContrast)
    {
        if (highContrast)
        {
            application.Resources["AppBackgroundBrush"] = SystemColors.WindowBrush;
            application.Resources["AppSurfaceBrush"] = SystemColors.WindowBrush;
            application.Resources["AppForegroundBrush"] = SystemColors.WindowTextBrush;
            application.Resources["AppMutedForegroundBrush"] = SystemColors.GrayTextBrush;
            application.Resources["AppBorderBrush"] = SystemColors.WindowFrameBrush;
            application.Resources["AppAccentBrush"] = SystemColors.HighlightBrush;
            application.Resources["AppAccentForegroundBrush"] = SystemColors.HighlightTextBrush;
            application.Resources["AppErrorBrush"] = SystemColors.WindowTextBrush;
            return;
        }

        application.Resources["AppBackgroundBrush"] =
            CreateBrush(isDark ? 31 : 245, isDark ? 31 : 245, isDark ? 31 : 245);
        application.Resources["AppSurfaceBrush"] = CreateBrush(isDark ? 43 : 255, isDark ? 43 : 255, isDark ? 43 : 255);
        application.Resources["AppForegroundBrush"] =
            CreateBrush(isDark ? 245 : 26, isDark ? 245 : 26, isDark ? 245 : 26);
        application.Resources["AppMutedForegroundBrush"] =
            CreateBrush(isDark ? 214 : 82, isDark ? 214 : 82, isDark ? 214 : 82);
        application.Resources["AppBorderBrush"] =
            CreateBrush(isDark ? 163 : 118, isDark ? 163 : 118, isDark ? 163 : 118);
        application.Resources["AppAccentBrush"] = isDark
            ? CreateBrush(74, 162, 232)
            : CreateBrush(0, 90, 158);
        application.Resources["AppAccentForegroundBrush"] = CreateBrush(255, 255, 255);
        application.Resources["AppErrorBrush"] = isDark
            ? CreateBrush(255, 180, 171)
            : CreateBrush(180, 35, 24);
    }

    private static SolidColorBrush CreateBrush(int red, int green, int blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb((byte)red, (byte)green, (byte)blue));
        brush.Freeze();
        return brush;
    }
}