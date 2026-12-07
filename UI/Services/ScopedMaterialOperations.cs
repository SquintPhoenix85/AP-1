using Microsoft.Extensions.DependencyInjection;
using Presupuestos.Application.Interfaces;
using Presupuestos.Domain.Entities;
using Presupuestos.Domain.Enums;

namespace UI.Services;

public sealed class ScopedMaterialOperations(IServiceScopeFactory scopeFactory) : IMaterialOperations
{
    public IReadOnlyList<Material> ObtenerTodos()
    {
        using var scope = scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMaterialService>();
        return service.ObtenerTodos().ToList();
    }

    public Material Crear(string nombre, UnidadMedida unidad, decimal rendimiento, decimal precioUnitario)
    {
        using var scope = scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<IMaterialService>();
        return service.Crear(nombre, unidad, rendimiento, precioUnitario);
    }
}