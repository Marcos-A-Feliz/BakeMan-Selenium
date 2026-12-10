using BakeMan.Tests.Pages;
using BakeMan.Tests.Support;
using NUnit.Framework;

namespace BakeMan.Tests.Tests;

[TestFixture]
public class ReportTests : BaseTest
{
    [Test, Description("REP-01 | HU-05 | Aceptación")]
    public void TC_REP_01_Aceptacion_TotalDelReporteEsCorrecto()
    {
        LoginAsAdmin();
        CreateIngredient(TestData.Unique("Reporte QA"), stock: "10", price: "5");
        var report = new ReportPage(Driver).Open();

        Assert.That(report.RowCount, Is.GreaterThan(0));
        Assert.That(report.ShowsGeneratedDate, Is.True, "Debe mostrar la fecha de generación");
        Assert.That((double)report.DisplayedTotal, Is.EqualTo((double)report.ComputedTotal()).Within(0.01));
    }

    [Test, Description("REP-02 | HU-05 | Rechazo")]
    public void TC_REP_02_Rechazo_ReporteSinSesion()
    {
        var page = LoginAsAdmin();
        page.Logout();
        Driver.Navigate().GoToUrl(TestConfig.BaseUrl + "/Reports/Inventory");

        Assert.That(page.CurrentPath, Is.EqualTo("/Account/Login"));
        Assert.That(page.Exists("tblReport"), Is.False, "No debe mostrar datos sin sesión");
    }
}
