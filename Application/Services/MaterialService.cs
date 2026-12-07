using System;
using System.Collections.Generic;
using System.Text;

using Presupuestos.Application.Interfaces;
using Presupuestos.Domain.Entities;
using Presupuestos.Domain.Enums;
using Presupuestos.Domain.Interfaces;

namespace Presupuestos.Application.Services;

public class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _repository;

    public MaterialService(IMaterialRepository repository)
    {
        _repository = repository;
    }

    public Material Crear(
        string nombre,
        UnidadMedida unidad,
        decimal rendimiento,
        decimal precioUnitario)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre del material es obligatorio.", nameof(nombre));
        }

        var nombreNormalizado = nombre.Trim();
        if (nombreNormalizado.Length > 100)
        {
            throw new ArgumentException("El nombre del material no puede superar 100 caracteres.", nameof(nombre));
        }

        if (!Enum.IsDefined(unidad))
        {
            throw new ArgumentOutOfRangeException(nameof(unidad), unidad, "Seleccione una unidad de medida válida.");
        }

        if (rendimiento <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rendimiento), rendimiento, "El rendimiento debe ser mayor que cero.");
        }

        if (precioUnitario < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precioUnitario), precioUnitario, "El precio no puede ser negativo.");
        }

        var material = new Material(nombreNormalizado, unidad, rendimiento, precioUnitario);
        _repository.Add(material);
        return material;
    }

    public IEnumerable<Material> ObtenerTodos()
        => _repository.GetAll();
}
