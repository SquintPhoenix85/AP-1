using System.ComponentModel;
using System.Runtime.CompilerServices;
using UI.Services;

namespace UI.ViewModels;

public sealed class ShellViewModel : INotifyPropertyChanged
{
    private readonly ThemePreferenceService _themePreferenceService;
    private ThemePreference _selectedTheme;

    public event PropertyChangedEventHandler? PropertyChanged;
    public MaterialsViewModel Materials { get; }

    public IReadOnlyList<ThemeChoice> ThemeOptions { get; } =
    [
        new(ThemePreference.System, "Sistema"),
        new(ThemePreference.Light, "Claro"),
        new(ThemePreference.Dark, "Oscuro")
    ];

    public ThemePreference SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (_selectedTheme == value)
            {
                return;
            }

            _selectedTheme = value;
            _themePreferenceService.SetPreference(value);
            OnPropertyChanged();
            OnPropertyChanged(nameof(PersistenceError));
        }
    }

    public string? PersistenceError => _themePreferenceService.PersistenceError;

    public ShellViewModel(
        ThemePreferenceService themePreferenceService,
        MaterialsViewModel materialsViewModel)
    {
        _themePreferenceService = themePreferenceService;
        Materials = materialsViewModel;
        _selectedTheme = _themePreferenceService.CurrentPreference;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public sealed record ThemeChoice(ThemePreference Value, string Label);