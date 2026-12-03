using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class IngredientListPage : PageBase
{
    public IngredientListPage(IWebDriver driver) : base(driver) { }

    public IngredientListPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Ingredients"));
        WaitFor(By.Id("tblIngredients"));
        return this;
    }

    public IngredientListPage WaitLoaded()
    {
        WaitFor(By.Id("tblIngredients"));
        return this;
    }

    public void Search(string text)
    {
        Type("txtSearch", text);
        Click("btnSearch");
        WaitFor(By.Id("tblIngredients"));
    }

    public void ClickCreate()
    {
        Click("lnkCreate");
        WaitFor(By.Id("btnSave"));
    }

    private IReadOnlyCollection<IWebElement> Rows => Driver.FindElements(By.CssSelector("#tblIngredients tbody tr"));

    public int RowCount => Rows.Count;
    public List<string> RowNames => Rows.Select(r => r.GetAttribute("data-name") ?? "").ToList();
    public bool Contains(string name) => RowNames.Contains(name);
    public string NoResultsText => TextOrEmpty("lblNoResults");

    private IWebElement RowOf(string name) => Rows.First(r => r.GetAttribute("data-name") == name);
    public string StockOf(string name) => RowOf(name).FindElement(By.CssSelector("td.stock")).Text.Trim();

    public void ClickEdit(string name)
    {
        RowOf(name).FindElement(By.CssSelector("a[id^='lnkEdit-']")).Click();
        WaitFor(By.Id("btnSave"));
    }

    public void ClickDelete(string name)
    {
        RowOf(name).FindElement(By.CssSelector("a[id^='lnkDelete-']")).Click();
        WaitFor(By.Id("btnConfirmDelete"));
    }

    public void Logout() => Click("lnkLogout");
}
