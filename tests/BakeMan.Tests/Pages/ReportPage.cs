using System.Globalization;
using OpenQA.Selenium;

namespace BakeMan.Tests.Pages;

public class ReportPage : PageBase
{
    public ReportPage(IWebDriver driver) : base(driver) { }

    public ReportPage Open()
    {
        Driver.Navigate().GoToUrl(Url("/Reports/Inventory"));
        WaitFor(By.Id("tblReport"));
        return this;
    }

    private static decimal Parse(string text) => decimal.Parse(text.Trim(), CultureInfo.InvariantCulture);

    public decimal DisplayedTotal => Parse(TextOrEmpty("lblTotal"));
    public bool ShowsGeneratedDate => TextOrEmpty("lblGenerated").Length > 0;

    // Suma stock x precio de cada fila, calculado a partir de lo que muestra la tabla.
    public decimal ComputedTotal() =>
        Driver.FindElements(By.CssSelector("#tblReport tbody tr")).Sum(r =>
            Parse(r.FindElement(By.CssSelector("td.stock")).Text) * Parse(r.FindElement(By.CssSelector("td.price")).Text));

    public int RowCount => Driver.FindElements(By.CssSelector("#tblReport tbody tr")).Count;
}
