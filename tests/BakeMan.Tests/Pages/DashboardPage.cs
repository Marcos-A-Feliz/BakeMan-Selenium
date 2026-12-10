using System.Globalization;
using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class DashboardPage : PageBase
{
    public DashboardPage(IWebDriver driver) : base(driver) { }

    public DashboardPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Dashboard"));
        return WaitLoaded();
    }

    public DashboardPage WaitLoaded()
    {
        WaitFor(By.Id("lblTotalIngredients"));
        return this;
    }

    public int TotalIngredients => int.Parse(TextOrEmpty("lblTotalIngredients"), CultureInfo.InvariantCulture);
    public int LowStockCount => int.Parse(TextOrEmpty("lblLowStockCount"), CultureInfo.InvariantCulture);
    public decimal InventoryValue => decimal.Parse(TextOrEmpty("lblInventoryValue"), CultureInfo.InvariantCulture);
    public int MovementsToday => int.Parse(TextOrEmpty("lblMovementsToday"), CultureInfo.InvariantCulture);
}
