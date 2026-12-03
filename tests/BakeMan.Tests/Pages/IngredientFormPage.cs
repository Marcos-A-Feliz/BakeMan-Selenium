using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class IngredientFormPage : PageBase
{
    public IngredientFormPage(IWebDriver driver) : base(driver) { }

    public void Fill(string? name, string? description, string unit, string? stock, string? price, string? supplier)
    {
        Type("txtName", name);
        Type("txtDescription", description);
        WaitFor(By.Id("ddlUnit")).SendKeys(unit); // escribir el texto selecciona la opcion
        Type("txtStock", stock);
        Type("txtPrice", price);
        Type("txtSupplier", supplier);
    }

    public void SetStock(string stock) => Type("txtStock", stock);
    public void Save() => Click("btnSave");

    public string NameError => TextOrEmpty("err-Name");
    public string StockError => TextOrEmpty("err-Stock");
    public string PriceError => TextOrEmpty("err-Price");
}
