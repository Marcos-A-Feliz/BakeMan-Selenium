using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class MovementListPage : PageBase
{
    public MovementListPage(IWebDriver driver) : base(driver) { }

    public MovementListPage WaitLoaded()
    {
        WaitFor(By.Id("tblMovements"));
        return this;
    }

    public bool Has(string ingredient, string type) =>
        Driver.FindElements(By.CssSelector("#tblMovements tbody tr")).Any(r =>
            r.GetAttribute("data-ingredient") == ingredient && r.GetAttribute("data-type") == type);
}
