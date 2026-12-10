using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class LowStockTests : BaseTest
{
    [Test, Description("ALR-01 | HU-04 | Aceptación")]
    public void TC_ALR_01_Aceptacion_IngredienteEnElMinimoSeMarca()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Alerta QA"), stock: "5", minimum: "5");
        var page = new LowStockPage(Driver).Open();
        Assert.That(page.Contains(name), Is.True, "Stock igual al mínimo debe aparecer como stock bajo");
    }

    [Test, Description("ALR-02 | HU-04 | Rechazo")]
    public void TC_ALR_02_Rechazo_IngredienteSobreElMinimoNoSeMarca()
    {
        LoginAsAdmin();
        var name = CreateIngredient(TestData.Unique("Alerta QA"), stock: "20", minimum: "5");
        var page = new LowStockPage(Driver).Open();
        Assert.That(page.Contains(name), Is.False, "Stock sobre el mínimo no debe aparecer");
    }
}
