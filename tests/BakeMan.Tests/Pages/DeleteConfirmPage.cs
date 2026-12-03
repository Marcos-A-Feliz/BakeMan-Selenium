using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class DeleteConfirmPage : PageBase
{
    public DeleteConfirmPage(IWebDriver driver) : base(driver) { }

    public string IngredientName => WaitFor(By.Id("lblDeleteName")).Text.Trim();
    public void Confirm() => Click("btnConfirmDelete");
    public void Cancel() => Click("lnkCancelDelete");
}
