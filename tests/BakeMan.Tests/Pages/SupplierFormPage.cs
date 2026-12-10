using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class SupplierFormPage : PageBase
{
    public SupplierFormPage(IWebDriver driver) : base(driver) { }

    public void Fill(string? name, string? phone, string? email)
    {
        Type("txtName", name);
        Type("txtPhone", phone);
        Type("txtEmail", email);
    }

    public void Save() => Click("btnSave");
    public string NameError => WaitTextOrEmpty("err-Name");
}
