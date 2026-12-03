using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using NUnit.Framework;

namespace BakeMan.Tests;

[SetUpFixture]
public class ReportManager
{
    public static ExtentReports Extent { get; private set; } = null!;
    public static string ReportsDir { get; private set; } = "";

    [OneTimeSetUp]
    public void StartReport()
    {
        ReportsDir = FindReportsDir();
        Directory.CreateDirectory(ReportsDir);
        Extent = new ExtentReports();
        var spark = new ExtentSparkReporter(Path.Combine(ReportsDir, "ReporteSelenium.html"));
        spark.Config.DocumentTitle = "Reporte Selenium - BakeMan";
        spark.Config.ReportName = "Pruebas automatizadas BakeMan (Selenium + C#)";
        Extent.AttachReporter(spark);
    }

    [OneTimeTearDown]
    public void FinishReport() => Extent.Flush();

    // Sube desde bin/Debug hasta la raiz del repo (carpeta que contiene "src" y "tests").
    private static string FindReportsDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src")) && Directory.Exists(Path.Combine(dir.FullName, "tests")))
                return Path.Combine(dir.FullName, "reports");
            dir = dir.Parent;
        }
        return Path.Combine(AppContext.BaseDirectory, "reports");
    }
}
