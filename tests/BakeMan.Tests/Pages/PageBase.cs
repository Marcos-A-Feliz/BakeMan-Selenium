using BakeMan.Tests.Support;
using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public abstract class PageBase
{
    protected readonly IWebDriver Driver;
    protected PageBase(IWebDriver driver) => Driver = driver;

    protected IWebElement WaitFor(By by, int seconds = 10)
    {
        var end = DateTime.UtcNow.AddSeconds(seconds);
        while (DateTime.UtcNow < end)
        {
            try
            {
                var el = Driver.FindElement(by);
                if (el.Displayed) return el;
            }
            catch (NoSuchElementException) { }
            catch (StaleElementReferenceException) { }
            Thread.Sleep(100);
        }
        throw new WebDriverTimeoutException($"No se encontro el elemento {by} en {seconds}s");
    }

    protected void Type(string id, string? text)
    {
        var el = WaitFor(By.Id(id));
        el.Clear();
        if (!string.IsNullOrEmpty(text)) el.SendKeys(text);
    }

    // En un <select>, escribir el texto de la opcion la selecciona.
    protected void Choose(string id, string text) => WaitFor(By.Id(id)).SendKeys(text);

    protected void Click(string id) => WaitFor(By.Id(id)).Click();

    public string TextOrEmpty(string id)
    {
        var els = Driver.FindElements(By.Id(id));
        return els.Count > 0 ? els[0].Text.Trim() : "";
    }

    // Espera el texto (para mensajes de error que aparecen al recargar la pagina).
    public string WaitTextOrEmpty(string id, int seconds = 5)
    {
        try { return WaitFor(By.Id(id), seconds).Text.Trim(); }
        catch (WebDriverTimeoutException) { return ""; }
    }

    public bool Exists(string id) => Driver.FindElements(By.Id(id)).Count > 0;

    public string CurrentPath => new Uri(Driver.Url).AbsolutePath;

    public string Message
    {
        get { WaitFor(By.Id("lblMessage")); return TextOrEmpty("lblMessage"); }
    }

    public void Logout() => Click("lnkLogout");

    protected static string Url(string path) => TestConfig.BaseUrl + path;
}
