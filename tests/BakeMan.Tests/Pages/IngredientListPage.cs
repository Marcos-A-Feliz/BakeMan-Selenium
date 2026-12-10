using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class IngredientListPage : PageBase
{
    public IngredientListPage(IWebDriver driver) : base(driver) { }

    public IngredientListPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Ingredients"));
        return WaitLoaded();
    }

    public IngredientListPage WaitLoaded()
    {
        WaitFor(By.Id("tblIngredients"));
        return this;
    }

    public void ClickCreate()
    {
        Click("lnkCreate");
        WaitFor(By.Id("btnSave"));
    }

    private IReadOnlyCollection<IWebElement> Rows => Driver.FindElements(By.CssSelector("#tblIngredients tbody tr"));

    public int RowCount => Rows.Count;
    public bool Contains(string name) => Rows.Any(r => r.GetAttribute("data-name") == name);

    public string StockOf(string name) =>
        Rows.First(r => r.GetAttribute("data-name") == name).FindElement(By.CssSelector("td.stock")).Text.Trim();
}
