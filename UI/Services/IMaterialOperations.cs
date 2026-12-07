using Presupuestos.Domain.Entities;
using Presupuestos.Domain.Enums;

namespace UI.Services;

public interface IMaterialOperations
{
    IReadOnlyList<Material> ObtenerTodos();

    Material Crear(string nombre, UnidadMedida unidad, decimal rendimiento, decimal precioUnitario);
}