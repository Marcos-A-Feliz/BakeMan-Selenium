using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class DashboardTests : BaseTest
{
    [Test, Description("DSH-01 | HU-06 | Aceptación")]
    public void TC_DSH_01_Aceptacion_IndicadoresCoincidenConListados()
    {
        var dashboard = LoginAsAdmin();
        Assert.That(dashboard.CurrentPath, Is.EqualTo("/Dashboard"), "Es la página al iniciar sesión");

        var totalIngredients = dashboard.TotalIngredients;
        var lowStock = dashboard.LowStockCount;
        var value = dashboard.InventoryValue;

        Assert.That(new IngredientListPage(Driver).Open().RowCount, Is.EqualTo(totalIngredients), "Total de ingredientes");
        Assert.That(new LowStockPage(Driver).Open().RowCount, Is.EqualTo(lowStock), "Ingredientes con stock bajo");
        Assert.That((double)new ReportPage(Driver).Open().DisplayedTotal, Is.EqualTo((double)value).Within(0.01), "Valor del inventario");
    }

    [Test, Description("DSH-02 | HU-06 | Rechazo")]
    public void TC_DSH_02_Rechazo_DashboardSinSesion()
    {
        var page = LoginAsAdmin();
        page.Logout();
        Driver.Navigate().GoToUrl(TestConfig.BaseUrl + "/Dashboard");

        Assert.That(page.CurrentPath, Is.EqualTo("/Account/Login"));
        Assert.That(page.Exists("lblTotalIngredients"), Is.False, "No debe mostrar indicadores sin sesión");
    }
}
