using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class DeleteIngredientTests : BaseTest
{
    [Test, Description("DEL-01 | HU-07 | Camino feliz")]
    public void TC_DEL_01_CaminoFeliz_EliminarConfirmando()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = CreateIngredient(TestData.Unique("Del QA"));
        list.WaitLoaded();
        list.ClickDelete(name);
        var confirm = new DeleteConfirmPage(Driver);
        Assert.That(confirm.IngredientName, Is.EqualTo(name));
        confirm.Confirm();

        list.WaitLoaded();
        Assert.That(list.Message, Is.EqualTo("Ingrediente eliminado"));
        Assert.That(list.Contains(name), Is.False);
    }

    [Test, Description("DEL-02 | HU-07 | Negativa")]
    public void TC_DEL_02_Negativa_CancelarEliminacion()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = CreateIngredient(TestData.Unique("Del QA"));
        list.WaitLoaded();
        list.ClickDelete(name);
        new DeleteConfirmPage(Driver).Cancel();

        list.WaitLoaded();
        Assert.That(list.Contains(name), Is.True, "Cancelar no debe eliminar el ingrediente");
    }

    [Test, Description("DEL-03 | HU-07 | Limites")]
    public void TC_DEL_03_Limites_NombreLargoConTildes()
    {
        var list = LoginAsAdmin().WaitLoaded();
        var name = TestData.OfLength("Añejo ñandú áéíóú", 100, 'ñ');
        CreateIngredient(name);
        list.WaitLoaded();
        Assert.That(list.Contains(name), Is.True, "Debe existir antes de eliminar");
        list.ClickDelete(name);
        new DeleteConfirmPage(Driver).Confirm();

        list.WaitLoaded();
        Assert.That(list.Contains(name), Is.False);
    }
}
