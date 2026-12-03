using AventStack.ExtentReports;
using BakeMan.Tests.Pages;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace BakeMan.Tests.Support;

public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    private ExtentTest _test = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        if (TestConfig.Headless) options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1366,900");
        options.AddArgument("--disable-notifications");
        Driver = new ChromeDriver(options); // Selenium Manager descarga chromedriver solo
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);

        var name = TestContext.CurrentContext.Test.Name;
        _test = ReportManager.Extent.CreateTest(name);
        var parts = name.Split('_');
        if (parts.Length > 2) _test.AssignCategory(parts[2]); // CaminoFeliz / Negativa / Limites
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

    protected IngredientListPage LoginAsAdmin()
    {
        new LoginPage(Driver).Open().LoginAs(TestConfig.User, TestConfig.Password);
        return new IngredientListPage(Driver);
    }

    // Precondicion para pruebas de editar/eliminar: crea un ingrediente propio de la prueba.
    protected string CreateIngredient(string name, string stock = "10", string price = "5")
    {
        var list = new IngredientListPage(Driver);
        list.Open();
        list.ClickCreate();
        var form = new IngredientFormPage(Driver);
        form.Fill(name, "Creado por prueba automatizada", "Kilogram", stock, price, "Proveedor QA");
        form.Save();
        return name;
    }
}
