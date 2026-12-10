using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

// Sirve para las dos pantallas: entradas (/Movements/Entry) y salidas (/Movements/Exit).
public class MovementFormPage : PageBase
{
    public MovementFormPage(IWebDriver driver) : base(driver) { }

    public MovementFormPage OpenEntry()
    {
        Driver.Navigate().GoToUrl(Url("/Movements/Entry"));
        WaitFor(By.Id("btnSave"));
        return this;
    }

    public MovementFormPage OpenExit()
    {
        Driver.Navigate().GoToUrl(Url("/Movements/Exit"));
        WaitFor(By.Id("btnSave"));
        return this;
    }

    public void FillEntry(string ingredient, string quantity, string cost, string date)
    {
        Choose("ddlIngredient", ingredient);
        Type("txtQuantity", quantity);
        Type("txtCost", cost);
        Type("txtDate", date);
    }

    public void FillExit(string ingredient, string quantity, string reason)
    {
        Choose("ddlIngredient", ingredient);
        Type("txtQuantity", quantity);
        Choose("ddlReason", reason);
    }

    public void Save() => Click("btnSave");
    public string QuantityError => WaitTextOrEmpty("err-Quantity");
}
