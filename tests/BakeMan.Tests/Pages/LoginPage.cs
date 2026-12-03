using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class LoginPage : PageBase
{
    public LoginPage(IWebDriver driver) : base(driver) { }

    public LoginPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Account/Login"));
        WaitFor(By.Id("btnLogin"));
        return this;
    }

    public void LoginAs(string user, string password)
    {
        Type("txtUsername", user);
        Type("txtPassword", password);
        Click("btnLogin");
    }

    public string ErrorText => WaitTextOrEmpty("lblLoginError");
    public bool HasLogoutLink => Exists("lnkLogout");
}
