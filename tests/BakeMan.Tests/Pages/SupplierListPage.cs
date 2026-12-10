using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class SupplierListPage : PageBase
{
    public SupplierListPage(IWebDriver driver) : base(driver) { }

    public SupplierListPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Suppliers"));
        return WaitLoaded();
    }

    public SupplierListPage WaitLoaded()
    {
        WaitFor(By.Id("tblSuppliers"));
        return this;
    }

    public void ClickCreate()
    {
        Click("lnkCreate");
        WaitFor(By.Id("btnSave"));
    }

    private IReadOnlyCollection<IWebElement> Rows => Driver.FindElements(By.CssSelector("#tblSuppliers tbody tr"));

    public int RowCount => Rows.Count;
    public bool Contains(string name) => Rows.Any(r => r.GetAttribute("data-name") == name);
}
