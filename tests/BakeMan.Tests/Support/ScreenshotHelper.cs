using OpenQA.Selenium;

namespace BakeMan.Tests.Support;

public static class ScreenshotHelper
{
    // Guarda la captura en reports/screenshots y devuelve la ruta relativa al reporte HTML.
    public static string Take(IWebDriver driver, string testName)
    {
        var dir = Path.Combine(ReportManager.ReportsDir, "screenshots");
        Directory.CreateDirectory(dir);
        var file = $"{testName}.png";
        try
        {
            ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(Path.Combine(dir, file));
        }
        catch (Exception) { /* si el navegador ya no responde, el reporte sigue */ }
        return $"screenshots/{file}";
    }
}
