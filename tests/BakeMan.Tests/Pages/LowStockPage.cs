using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class LowStockPage : PageBase
{
    public LowStockPage(IWebDriver driver) : base(driver) { }

    public LowStockPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Ingredients/LowStock"));
        WaitFor(By.Id("tblLowStock"));
        return this;
    }

    private IReadOnlyCollection<IWebElement> Rows => Driver.FindElements(By.CssSelector("#tblLowStock tbody tr"));

    public int RowCount => Rows.Count;
    public bool Contains(string name) => Rows.Any(r => r.GetAttribute("data-name") == name);
}
