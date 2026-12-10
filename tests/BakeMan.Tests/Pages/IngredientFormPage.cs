using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class IngredientFormPage : PageBase
{
    public IngredientFormPage(IWebDriver driver) : base(driver) { }

    public void Fill(string? name, string? description, string unit, string? stock, string? minimum, string? price, string? supplier)
    {
        Type("txtName", name);
        Type("txtDescription", description);
        Choose("ddlUnit", unit);
        Type("txtStock", stock);
        Type("txtMinimum", minimum);
        Type("txtPrice", price);
        if (!string.IsNullOrEmpty(supplier)) Choose("ddlSupplier", supplier);
    }

    public void Save() => Click("btnSave");
    public string NameError => WaitTextOrEmpty("err-Name");
}
