using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Presupuestos.Domain.Entities;
using Presupuestos.Domain.Enums;
using UI.Services;

namespace UI.ViewModels;

public sealed class MaterialsViewModel : INotifyPropertyChanged
{
    private readonly IMaterialOperations _materialOperations;
    private readonly RelayCommand _refreshCommand;
    private readonly RelayCommand _createCommand;
    private string _name = string.Empty;
    private UnidadMedida? _selectedUnit;
    private string _yieldText = string.Empty;
    private string _unitPriceText = string.Empty;
    private bool _isLoading;
    private string? _loadError;
    private string? _validationError;
    private string? _persistenceError;
    private string? _statusMessage;

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Material> Materials { get; } = new();
    public IReadOnlyList<UnidadMedida> UnitOptions { get; } = Enum.GetValues<UnidadMedida>();
    public ICommand RefreshCommand => _refreshCommand;
    public ICommand CreateCommand => _createCommand;

    public string Name
    {
        get => _name;
        set => SetField(ref _name, value);
    }

    public UnidadMedida? SelectedUnit
    {
        get => _selectedUnit;
        set => SetField(ref _selectedUnit, value);
    }

    public string YieldText
    {
        get => _yieldText;
        set => SetField(ref _yieldText, value);
    }

    public string UnitPriceText
    {
        get => _unitPriceText;
        set => SetField(ref _unitPriceText, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetField(ref _isLoading, value))
            {
                OnPropertyChanged(nameof(IsEmpty));
                _refreshCommand.NotifyCanExecuteChanged();
                _createCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool HasMaterials => Materials.Count > 0;
    public bool IsEmpty => !IsLoading && !HasMaterials && string.IsNullOrEmpty(LoadError);

    public string? LoadError
    {
        get => _loadError;
        private set
        {
            if (SetField(ref _loadError, value))
            {
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public string? ValidationError
    {
        get => _validationError;
        private set => SetField(ref _validationError, value);
    }

    public string? PersistenceError
    {
        get => _persistenceError;
        private set => SetField(ref _persistenceError, value);
    }

    public string? StatusMessage
    {
        get => _statusMessage;
        private set => SetField(ref _statusMessage, value);
    }

    public MaterialsViewModel(IMaterialOperations materialOperations)
    {
        _materialOperations = materialOperations;
        _refreshCommand = new RelayCommand(LoadMaterials, () => !IsLoading);
        _createCommand = new RelayCommand(CreateMaterial, () => !IsLoading);
        LoadMaterials();
    }

    public void LoadMaterials()
    {
        LoadError = null;
        PersistenceError = null;
        StatusMessage = null;
        IsLoading = true;

        try
        {
            ReplaceMaterials(_materialOperations.ObtenerTodos());
        }
        catch (Exception exception)
        {
            LoadError = $"No se pudieron cargar los materiales. {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void CreateMaterial()
    {
        ValidationError = null;
        PersistenceError = null;
        StatusMessage = null;

        if (!TryValidateForm(out var unit, out var yield, out var unitPrice))
        {
            return;
        }

        IsLoading = true;
        var created = false;
        try
        {
            _materialOperations.Crear(Name.Trim(), unit, yield, unitPrice);
            created = true;
            ResetForm();
            StatusMessage = "El material se creó correctamente.";
            ReplaceMaterials(_materialOperations.ObtenerTodos());
        }
        catch (Exception exception)
        {
            PersistenceError = created
                ? $"El material se guardó, pero no se pudo actualizar la lista. {exception.Message}"
                : $"No se pudo guardar el material. {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private bool TryValidateForm(out UnidadMedida unit, out decimal yield, out decimal unitPrice)
    {
        unit = default;
        yield = default;
        unitPrice = default;

        if (string.IsNullOrWhiteSpace(Name))
        {
            ValidationError = "Escribe el nombre del material.";
            return false;
        }

        if (Name.Trim().Length > 100)
        {
            ValidationError = "El nombre del material no puede superar 100 caracteres.";
            return false;
        }

        if (SelectedUnit is not { } selectedUnit || !Enum.IsDefined(selectedUnit))
        {
            ValidationError = "Selecciona una unidad de medida válida.";
            return false;
        }

        if (!decimal.TryParse(YieldText, NumberStyles.Number, CultureInfo.CurrentCulture, out yield))
        {
            ValidationError = "Escribe un rendimiento numérico con el formato decimal de tu región.";
            return false;
        }

        if (yield <= 0)
        {
            ValidationError = "El rendimiento debe ser mayor que cero.";
            return false;
        }

        if (!decimal.TryParse(UnitPriceText, NumberStyles.Number, CultureInfo.CurrentCulture, out unitPrice))
        {
            ValidationError = "Escribe un precio numérico con el formato decimal de tu región.";
            return false;
        }

        if (unitPrice < 0)
        {
            ValidationError = "El precio unitario no puede ser negativo.";
            return false;
        }

        unit = selectedUnit;
        return true;
    }

    private void ReplaceMaterials(IEnumerable<Material> materials)
    {
        Materials.Clear();
        foreach (var material in materials)
        {
            Materials.Add(material);
        }

        OnPropertyChanged(nameof(HasMaterials));
        OnPropertyChanged(nameof(IsEmpty));
    }

    private void ResetForm()
    {
        Name = string.Empty;
        SelectedUnit = null;
        YieldText = string.Empty;
        UnitPriceText = string.Empty;
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}