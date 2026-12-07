using System.Windows;
using UI.Services;

namespace UI.Tests.Services;

[TestClass]
public class ThemePreferenceStoreTests
{
    [TestMethod]
    public void Load_WhenSettingsAreMissing_UsesSystemPreference()
    {
        using var directory = new TemporaryDirectory();
        var store = new ThemePreferenceStore(directory.SettingsPath);

        Assert.AreEqual(ThemePreference.System, store.Load());
    }

    [TestMethod]
    public void Load_WhenSettingsAreMalformed_UsesSystemPreference()
    {
        using var directory = new TemporaryDirectory();
        File.WriteAllText(directory.SettingsPath, "unexpected-value");
        var store = new ThemePreferenceStore(directory.SettingsPath);

        Assert.AreEqual(ThemePreference.System, store.Load());
    }

    [TestMethod]
    public void SaveAndLoad_RoundTripsEveryPreference()
    {
        using var directory = new TemporaryDirectory();
        var store = new ThemePreferenceStore(directory.SettingsPath);

        foreach (var preference in Enum.GetValues<ThemePreference>())
        {
            Assert.IsTrue(store.TrySave(preference, out var errorMessage), errorMessage);
            Assert.AreEqual(preference, store.Load());
        }
    }

    [TestMethod]
    public void GetSettingsPath_UsesApplicationDataDirectory()
    {
        using var directory = new TemporaryDirectory();

        var settingsPath = ThemePreferenceStore.GetSettingsPath(directory.Path);

        Assert.AreEqual(
            Path.Combine(directory.Path, "PresupuestosConstructora", "theme.txt"),
            settingsPath);
    }

    [TestMethod]
    public void TrySave_WhenSettingsPathCannotBeWritten_ReturnsActionableError()
    {
        using var directory = new TemporaryDirectory();
        Directory.CreateDirectory(directory.SettingsPath);
        var store = new ThemePreferenceStore(directory.SettingsPath);

        var saved = store.TrySave(ThemePreference.Dark, out var errorMessage);

        Assert.IsFalse(saved);
        StringAssert.Contains(errorMessage, "No se pudo guardar");
    }

    [STATestMethod]
    public void SetPreference_LoadsBuiltInFluentDictionaryAndPersistsSelection()
    {
        using var directory = new TemporaryDirectory();
        var application = new Application();
        var store = new ThemePreferenceStore(directory.SettingsPath);
        var appearance = new FakeSystemAppearanceProvider();
        using var service = new ThemePreferenceService(store, appearance);

        service.SetPreference(ThemePreference.Dark);

        Assert.AreEqual(ThemePreference.Dark, service.CurrentPreference);
        Assert.AreEqual("Dark", File.ReadAllText(directory.SettingsPath));
        Assert.IsNotNull(application.Resources["AppBackgroundBrush"]);
        Assert.IsTrue(application.Resources.MergedDictionaries[0].Source.OriginalString.EndsWith(
            "Fluent.Dark.xaml",
            StringComparison.OrdinalIgnoreCase));

        service.SetPreference(ThemePreference.Light);

        Assert.IsTrue(application.Resources.MergedDictionaries[0].Source.OriginalString.EndsWith(
            "Fluent.Light.xaml",
            StringComparison.OrdinalIgnoreCase));

        service.SetPreference(ThemePreference.System);
        appearance.IsDark = true;
        appearance.NotifyAppearanceChanged();

        Assert.IsTrue(application.Resources.MergedDictionaries[0].Source.OriginalString.EndsWith(
            "Fluent.Dark.xaml",
            StringComparison.OrdinalIgnoreCase));

        appearance.IsHighContrast = true;
        appearance.NotifyAppearanceChanged();

        Assert.AreSame(SystemColors.WindowBrush, application.Resources["AppBackgroundBrush"]);

        appearance.IsHighContrast = false;
        appearance.IsDark = false;
        appearance.NotifyAppearanceChanged();

        Assert.IsTrue(application.Resources.MergedDictionaries[0].Source.OriginalString.EndsWith(
            "Fluent.Light.xaml",
            StringComparison.OrdinalIgnoreCase));

        var viewModel = new global::UI.ViewModels.ShellViewModel(service);
        var window = new global::UI.MainWindow(viewModel);
        Assert.AreSame(viewModel, window.DataContext);
        application.Shutdown();
    }

    private sealed class FakeSystemAppearanceProvider : ISystemAppearanceProvider
    {
        public bool IsDark { get; set; }
        public bool IsHighContrast { get; set; }

        public event EventHandler? AppearanceChanged;

        public void NotifyAppearanceChanged()
        {
            AppearanceChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        private readonly string _path =
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        public string Path => _path;
        public string SettingsPath => System.IO.Path.Combine(_path, "theme.txt");

        public TemporaryDirectory()
        {
            Directory.CreateDirectory(_path);
        }

        public void Dispose()
        {
            Directory.Delete(_path, recursive: true);
        }
    }
}