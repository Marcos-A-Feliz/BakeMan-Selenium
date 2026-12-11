using AventStack.ExtentReports;
using BakeMan.Tests.Pages;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge;

namespace BakeMan.Tests.Support;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    private ExtentTest _test = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new EdgeOptions();
        if (TestConfig.Headless) options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1366,900");
        options.AddArgument("--disable-notifications");
        options.AddArgument("--disable-gpu");
        Driver = new EdgeDriver(options); // Selenium Manager descarga edgedriver solo
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);

        var name = TestContext.CurrentContext.Test.Name;
        _test = ReportManager.Extent.CreateTest(name);
        var parts = name.Split('_');
        if (parts.Length > 2) _test.AssignCategory(parts[2]); // Aceptacion / Rechazo
    }

    [TearDown]
    public void TearDown()
    {
        var name = TestContext.CurrentContext.Test.Name;
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        var rel = ScreenshotHelper.Take(Driver, name); // captura automatica, pase o falle
        var media = MediaEntityBuilder.CreateScreenCaptureFromPath(rel).Build();
        if (failed) _test.Fail(TestContext.CurrentContext.Result.Message ?? "Prueba fallida", media);
        else _test.Pass("Prueba exitosa", media);
        Driver.Quit();
        Driver.Dispose();
    }

    protected DashboardPage LoginAsAdmin()
    {
        new LoginPage(Driver).Open().LoginAs(TestConfig.User, TestConfig.Password);
        return new DashboardPage(Driver).WaitLoaded();
    }

    // Precondicion: crea un ingrediente propio de la prueba (nombre unico).
    protected string CreateIngredient(string name, string stock, string minimum = "0", string price = "5")
    {
        var list = new IngredientListPage(Driver).Open();
        list.ClickCreate();
        var form = new IngredientFormPage(Driver);
        form.Fill(name, "Creado por prueba automatizada", "Kilogram", stock, minimum, price, null);
        form.Save();
        list.WaitLoaded();
        return name;
    }
}
