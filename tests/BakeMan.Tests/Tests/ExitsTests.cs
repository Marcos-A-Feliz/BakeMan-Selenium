using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class ExitsTests : BaseTest
{
    [Test, Description("SAL-01 | HU-03 | Aceptación")]
    public void TC_SAL_01_Aceptacion_RegistrarSalidaPorProduccion()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Salida QA"), stock: "10");
        var form = new MovementFormPage(Driver).OpenExit();
        form.FillExit(name, "4", "Producción");
        form.Save();

        var history = new MovementListPage(Driver).WaitLoaded();
        Assert.That(history.Message, Is.EqualTo("Salida registrada"));
        Assert.That(history.Has(name, "Salida"), Is.True, "La salida debe estar en el historial");
        Assert.That(new IngredientListPage(Driver).Open().StockOf(name), Is.EqualTo("6"));
    }

    [Test, Description("SAL-02 | HU-03 | Rechazo")]
    public void TC_SAL_02_Rechazo_SalidaMayorAlStock()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Salida QA"), stock: "10");
        var form = new MovementFormPage(Driver).OpenExit();
        form.FillExit(name, "11", "Merma");
        form.Save();

        Assert.That(form.QuantityError, Is.EqualTo("La cantidad supera el stock disponible"));
        Assert.That(new IngredientListPage(Driver).Open().StockOf(name), Is.EqualTo("10"), "El stock no debe cambiar");
    }
}
