using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class EntriesTests : BaseTest
{
    [Test, Description("ENT-01 | HU-02 | Aceptación")]
    public void TC_ENT_01_Aceptacion_RegistrarEntradaValida()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Entrada QA"), stock: "10");
        var form = new MovementFormPage(Driver).OpenEntry();
        form.FillEntry(name, "5", "20", TestData.Today);
        form.Save();

        var history = new MovementListPage(Driver).WaitLoaded();
        Assert.That(history.Message, Is.EqualTo("Entrada registrada"));
        Assert.That(history.Has(name, "Entrada"), Is.True, "La entrada debe estar en el historial");
        Assert.That(new IngredientListPage(Driver).Open().StockOf(name), Is.EqualTo("15"));
    }

    [Test, Description("ENT-02 | HU-02 | Rechazo")]
    public void TC_ENT_02_Rechazo_EntradaConCantidadCero()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Entrada QA"), stock: "10");
        var form = new MovementFormPage(Driver).OpenEntry();
        form.FillEntry(name, "0", "20", TestData.Today);
        form.Save();

        Assert.That(form.QuantityError, Is.EqualTo("La cantidad debe ser mayor que 0"));
        Assert.That(new IngredientListPage(Driver).Open().StockOf(name), Is.EqualTo("10"), "El stock no debe cambiar");
    }
}
