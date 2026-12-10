using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using AventStack.ExtentReports.Reporter.Config;

namespace GestionProductosCRUD.Tests.Utils
{
    public static class ReportManager
    {
        private static ExtentReports? _extent;
        private static readonly object _lock = new();

        public static string SolutionRoot =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

        public static string ReportsFolder => Path.Combine(SolutionRoot, "reports");
        public static string ScreenshotsFolder => Path.Combine(SolutionRoot, "screenshots");

        public static void LimpiarEvidenciasPrevias()
        {
            lock (_lock)
            {
                if (Directory.Exists(ScreenshotsFolder))
                {
                    foreach (var file in Directory.GetFiles(ScreenshotsFolder, "*.png"))
                    {
                        File.Delete(file);
                    }
                }

                if (Directory.Exists(ReportsFolder))
                {
                    foreach (var file in Directory.GetFiles(ReportsFolder, "*.html"))
                    {
                        File.Delete(file);
                    }
                }
            }
        }

        public static ExtentReports GetExtent()
        {
            lock (_lock)
            {
                if (_extent == null)
                {
                    Directory.CreateDirectory(ReportsFolder);
                    Directory.CreateDirectory(ScreenshotsFolder);

                    var reportPath = Path.Combine(ReportsFolder, "reporte.html");
                    var spark = new ExtentSparkReporter(reportPath);
                    spark.Config.DocumentTitle = "Reporte de Pruebas Automatizadas - Selenium - GestionProductos Pro";
                    spark.Config.ReportName = "Proyecto Final - GestionProductos Pro (Release 1)";
                    spark.Config.Theme = Theme.Dark;

                    _extent = new ExtentReports();
                    _extent.AttachReporter(spark);
                    _extent.AddSystemInfo("Aplicación", "GestionProductos Pro (ASP.NET Core MVC)");
                    _extent.AddSystemInfo("Navegador", "Microsoft Edge / Google Chrome");
                    _extent.AddSystemInfo("Framework", "Selenium WebDriver 4 + NUnit");
                }

                return _extent;
            }
        }

        public static void Flush()
        {
            lock (_lock)
            {
                _extent?.Flush();
            }
        }
    }
}