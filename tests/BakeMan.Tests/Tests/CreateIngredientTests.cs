using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class CreateIngredientTests : BaseTest
{
    [Test, Description("CRE-01 | HU-04 | Camino feliz")]
    public void TC_CRE_01_CaminoFeliz_CrearIngredienteValido()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = TestData.Unique("Harina QA");
        list.ClickCreate();
        var form = new IngredientFormPage(Driver);
        form.Fill(name, "Harina de prueba", "Kilogram", "25", "45.50", "Proveedor QA");
        form.Save();

        list.WaitLoaded();
        Assert.That(list.Message, Is.EqualTo("Ingrediente creado"));
        Assert.That(list.Contains(name), Is.True, "El ingrediente debe aparecer en el listado");
    }

    [Test, Description("CRE-02 | HU-04 | Negativa")]
    public void TC_CRE_02_Negativa_NombreVacio()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var before = list.RowCount;
        list.ClickCreate();
        var form = new IngredientFormPage(Driver);
        form.Fill("", "Sin nombre", "Kilogram", "10", "5", "Proveedor QA");
        form.Save();

        Assert.That(form.NameError, Is.EqualTo("El nombre es obligatorio"));
        Assert.That(form.CurrentPath, Is.EqualTo("/Ingredients/Create"));
        Assert.That(list.Open().RowCount, Is.EqualTo(before), "No debe agregarse ningun ingrediente");
    }

    [Test, Description("CRE-03 | HU-04 | Limites")]
    public void TC_CRE_03_Limites_Nombre100y101()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name100 = TestData.OfLength("L100", 100);
        list.ClickCreate();
        var form = new IngredientFormPage(Driver);
        form.Fill(name100, "Limite 100", "Gram", "0", "1", "Proveedor QA");
        form.Save();
        list.WaitLoaded();
        Assert.That(list.Message, Is.EqualTo("Ingrediente creado"));
        Assert.That(list.Contains(name100), Is.True, "Nombre de 100 caracteres con stock 0");

        list.ClickCreate();
        form.Fill(new string('b', 101), "Limite 101", "Gram", "1", "1", "Proveedor QA");
        form.Save();
        Assert.That(form.NameError, Is.EqualTo("El nombre no puede superar 100 caracteres"));
    }
}
