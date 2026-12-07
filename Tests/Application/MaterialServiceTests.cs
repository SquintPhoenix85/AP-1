using Microsoft.VisualStudio.TestTools.UnitTesting;
using Presupuestos.Application.Services;
using Presupuestos.Domain.Enums;
using Presupuestos.Tests.Fakes;

namespace Presupuestos.Tests.Application;

[TestClass]
public class MaterialServiceTests
{
    [TestMethod]
    public void CrearMaterial_DeberiaGuardarlo()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        var material = service.Crear("Cemento", UnidadMedida.kg, 1, 800);

        Assert.AreEqual(1, repo.GetAll().Count());
        Assert.AreEqual("Cemento", material.Nombre);
        Assert.AreEqual(1, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoElNombreEstaVacio_LanzaYNoPersiste()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        Assert.ThrowsExactly<ArgumentException>(() => service.Crear("  ", UnidadMedida.kg, 1, 800));

        Assert.AreEqual(0, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoElNombreSupera100Caracteres_LanzaYNoPersiste()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        Assert.ThrowsExactly<ArgumentException>(() => service.Crear(new string('A', 101), UnidadMedida.kg, 1, 800));

        Assert.AreEqual(0, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoLaUnidadNoEsValida_LanzaYNoPersiste()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => service.Crear("Cemento", (UnidadMedida)999, 1, 800));

        Assert.AreEqual(0, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoElRendimientoNoEsPositivo_LanzaYNoPersiste()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => service.Crear("Cemento", UnidadMedida.kg, 0, 800));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => service.Crear("Cemento", UnidadMedida.kg, -1, 800));

        Assert.AreEqual(0, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoElPrecioEsNegativo_LanzaYNoPersiste()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => service.Crear("Cemento", UnidadMedida.kg, 1, -1));

        Assert.AreEqual(0, repo.AddCount);
    }

    [TestMethod]
    public void CrearMaterial_CuandoElPrecioEsCero_PermitePersistir()
    {
        var repo = new FakeMaterialRepository();
        var service = new MaterialService(repo);

        var material = service.Crear("Cemento", UnidadMedida.kg, 1, 0);

        Assert.AreEqual(0, material.PrecioUnitario);
        Assert.AreEqual(1, repo.AddCount);
    }
}
