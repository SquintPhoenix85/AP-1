using Presupuestos.Domain.Entities;
using Presupuestos.Domain.Enums;
using UI.Services;

namespace UI.Tests.Fakes;

internal sealed class FakeMaterialOperations : IMaterialOperations
{
    public List<Material> Materials { get; } = new();
    public Exception? LoadException { get; set; }
    public Exception? CreateException { get; set; }
    public int LoadCalls { get; private set; }
    public int CreateCalls { get; private set; }

    public IReadOnlyList<Material> ObtenerTodos()
    {
        LoadCalls++;
        if (LoadException is not null)
        {
            throw LoadException;
        }

        return Materials.ToList();
    }

    public Material Crear(string nombre, UnidadMedida unidad, decimal rendimiento, decimal precioUnitario)
    {
        CreateCalls++;
        if (CreateException is not null)
        {
            throw CreateException;
        }

        var material = new Material(nombre, unidad, rendimiento, precioUnitario);
        Materials.Add(material);
        return material;
    }
}