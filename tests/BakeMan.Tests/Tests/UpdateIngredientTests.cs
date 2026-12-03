using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class UpdateIngredientTests : BaseTest
{
    [Test, Description("UPD-01 | HU-06 | Camino feliz")]
    public void TC_UPD_01_CaminoFeliz_EditarStockYPrecio()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = CreateIngredient(TestData.Unique("Edit QA"), "10", "5");
        list.WaitLoaded();
        list.ClickEdit(name);
        var form = new IngredientFormPage(Driver);
        form.Fill(name, "Editado", "Kilogram", "75", "50", "Proveedor QA");
        form.Save();

        list.WaitLoaded();
        Assert.That(list.Message, Is.EqualTo("Ingrediente actualizado"));
        Assert.That(list.StockOf(name), Is.EqualTo("75"));
    }

    [Test, Description("UPD-02 | HU-06 | Negativa")]
    public void TC_UPD_02_Negativa_StockNegativo()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = CreateIngredient(TestData.Unique("Edit QA"), "10", "5");
        list.WaitLoaded();
        list.ClickEdit(name);
        var form = new IngredientFormPage(Driver);
        form.SetStock("-5");
        form.Save();

        Assert.That(form.StockError, Is.EqualTo("El stock no puede ser negativo"));
        Assert.That(list.Open().StockOf(name), Is.EqualTo("10"), "El stock original no debe cambiar");
    }

    [Test, Description("UPD-03 | HU-06 | Limites")]
    public void TC_UPD_03_Limites_StockMinimoYMaximo()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = CreateIngredient(TestData.Unique("Edit QA"), "10", "5");
        list.WaitLoaded();

        list.ClickEdit(name);
        var form = new IngredientFormPage(Driver);
        form.SetStock("0");
        form.Save();
        Assert.That(list.WaitLoaded().StockOf(name), Is.EqualTo("0"));

        list.ClickEdit(name);
        form.SetStock("999999.99");
        form.Save();
        Assert.That(list.WaitLoaded().StockOf(name), Is.EqualTo("999999.99"));

        list.ClickEdit(name);
        form.SetStock("1000000");
        form.Save();
        Assert.That(form.StockError, Is.EqualTo("El stock debe estar entre 0 y 999999.99"));
    }
}
