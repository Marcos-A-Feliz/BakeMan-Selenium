using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class ProvidersTests : BaseTest
{
    [Test, Description("PRV-01 | HU-01 | Aceptación")]
    public void TC_PRV_01_Aceptacion_CrearProveedorValido()
    {
        LoginAsAdmin();
        var list = new SupplierListPage(Driver).Open();
        var name = TestData.Unique("Panadería QA");
        list.ClickCreate();
        var form = new SupplierFormPage(Driver);
        form.Fill(name, "809-555-0199", "ventas@qa.com");
        form.Save();

        list.WaitLoaded();
        Assert.That(list.Message, Is.EqualTo("Proveedor creado"));
        Assert.That(list.Contains(name), Is.True, "El proveedor debe aparecer en el listado");
    }

    [Test, Description("PRV-02 | HU-01 | Rechazo")]
    public void TC_PRV_02_Rechazo_ProveedorSinNombre()
    {
        LoginAsAdmin();
        var list = new SupplierListPage(Driver).Open();
        var before = list.RowCount;
        list.ClickCreate();
        var form = new SupplierFormPage(Driver);
        form.Fill("", "809-555-0199", "ventas@qa.com");
        form.Save();

        Assert.That(form.NameError, Is.EqualTo("El nombre es obligatorio"));
        Assert.That(form.CurrentPath, Is.EqualTo("/Suppliers/Create"));
        Assert.That(list.Open().RowCount, Is.EqualTo(before), "No debe agregarse ningún proveedor");
    }
}
